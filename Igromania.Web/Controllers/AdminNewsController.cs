using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.News;
using Igromania.Web.ViewModels.News;
using Igromania.Web.ViewModels.Review;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Security;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

[Route("admin/news")]
public class AdminNewsController : Controller
{
    private readonly INewsContentService _newsContentService;
    private readonly IMemberManager _memberManager;
    private readonly IMemberRoleService _memberRoleService;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly NewsViewModelFactory _newsViewModelFactory;

    public AdminNewsController(
        INewsContentService newsContentService,
        IMemberManager memberManager,
        IMemberRoleService memberRoleService,
        IPublishedContentQuery contentQuery,
        NewsViewModelFactory newsViewModelFactory)
    {
        _newsContentService = newsContentService;
        _memberManager = memberManager;
        _memberRoleService = memberRoleService;
        _contentQuery = contentQuery;
        _newsViewModelFactory = newsViewModelFactory;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        List<ReviewListItemViewModel> news = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(content => content.ContentType.Alias == NewsContentAliases.ContentType)
            .OrderByDescending(content => content.UpdateDate)
            .Select(content => new ReviewListItemViewModel
            {
                Id = content.Id,
                Title = content.Name,
                ReviewDate = content.Value<string>("newsDate"),
                Author = content.Value<string>("author"),
                Url = NewsUrlHelper.GetPath(content)
            })
            .ToList();

        return View("~/Views/Admin/News/Index.cshtml", news);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        return View("~/Views/Admin/News/Create.cshtml", new NewsFormViewModel
        {
            NewsDate = DateTime.Today.ToString("dd MMMM yyyy", new CultureInfo("ru-RU")),
            Author = member?.Name ?? member?.UserName,
            Category = "Игровые новости",
            CategoryUrl = "/igrovyie-novosti/"
        });
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NewsFormViewModel model)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (ModelState.IsValid is false)
        {
            return View("~/Views/Admin/News/Create.cshtml", model);
        }

        try
        {
            var content = _newsContentService.Create(model.ToInput());
            TempData["ReviewMessage"] = "Новость создана.";
            return RedirectToAction(nameof(Edit), new { id = content.Id });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("~/Views/Admin/News/Create.cshtml", model);
        }
    }

    [HttpGet("edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        IPublishedContent content = _contentQuery.Content(id);
        if (content is null || content.ContentType.Alias != NewsContentAliases.ContentType)
        {
            return NotFound();
        }

        NewsViewModel news = _newsViewModelFactory.Create(content);
        return View("~/Views/Admin/News/Edit.cshtml", NewsFormViewModel.FromNews(news));
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NewsFormViewModel model)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (ModelState.IsValid is false)
        {
            model.Id = id;
            return View("~/Views/Admin/News/Edit.cshtml", model);
        }

        try
        {
            if (_newsContentService.Update(id, model.ToInput()) is false)
            {
                return NotFound();
            }

            TempData["ReviewMessage"] = "Новость сохранена.";
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            model.Id = id;
            return View("~/Views/Admin/News/Edit.cshtml", model);
        }
    }

    [HttpPost("delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (_newsContentService.Delete(id) is false)
        {
            return NotFound();
        }

        TempData["ReviewMessage"] = "Новость удалена.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> AuthorizeAsync()
    {
        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });
        }

        return await _memberRoleService.CanWriteNewsAsync() ? null : StatusCode(403);
    }
}
