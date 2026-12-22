using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.Reviews;
using Igromania.Web.ViewModels.Review;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Security;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

[Route("admin/reviews")]
public class AdminReviewsController : Controller
{
    private readonly IReviewContentService _reviewContentService;
    private readonly IMemberManager _memberManager;
    private readonly IMemberRoleService _memberRoleService;
    private readonly IPublishedContentQuery _contentQuery;
    private readonly ReviewViewModelFactory _reviewViewModelFactory;

    public AdminReviewsController(
        IReviewContentService reviewContentService,
        IMemberManager memberManager,
        IMemberRoleService memberRoleService,
        IPublishedContentQuery contentQuery,
        ReviewViewModelFactory reviewViewModelFactory)
    {
        _reviewContentService = reviewContentService;
        _memberManager = memberManager;
        _memberRoleService = memberRoleService;
        _contentQuery = contentQuery;
        _reviewViewModelFactory = reviewViewModelFactory;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        List<ReviewListItemViewModel> reviews = _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Where(content => content.ContentType.Alias == ReviewContentAliases.ContentType)
            .OrderByDescending(content => content.UpdateDate)
            .Select(content => new ReviewListItemViewModel
            {
                Id = content.Id,
                Title = content.Name,
                ReviewDate = content.Value<string>("reviewDate"),
                Author = content.Value<string>("author"),
                Url = ReviewUrlHelper.GetPath(content)
            })
            .ToList();

        return View("~/Views/Admin/Reviews/Index.cshtml", reviews);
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
        return View("~/Views/Admin/Reviews/Create.cshtml", new ReviewFormViewModel
        {
            ReviewDate = DateTime.Today.ToString("dd MMMM yyyy", new CultureInfo("ru-RU")),
            Author = member?.Name ?? member?.UserName,
            RatingColor = "#19b455",
            UserRating = "-",
            UserRatingColor = "#7E7E80"
        });
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel model)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (ModelState.IsValid is false)
        {
            return View("~/Views/Admin/Reviews/Create.cshtml", model);
        }

        try
        {
            var content = _reviewContentService.Create(model.ToInput());
            TempData["ReviewMessage"] = "Обзор создан.";
            return RedirectToAction(nameof(Edit), new { id = content.Id });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("~/Views/Admin/Reviews/Create.cshtml", model);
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
        if (content is null || content.ContentType.Alias != ReviewContentAliases.ContentType)
        {
            return NotFound();
        }

        ReviewViewModel review = _reviewViewModelFactory.Create(content);
        return View("~/Views/Admin/Reviews/Edit.cshtml", ReviewFormViewModel.FromReview(review));
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewFormViewModel model)
    {
        IActionResult error = await AuthorizeAsync();
        if (error is not null)
        {
            return error;
        }

        if (ModelState.IsValid is false)
        {
            model.Id = id;
            return View("~/Views/Admin/Reviews/Edit.cshtml", model);
        }

        try
        {
            if (_reviewContentService.Update(id, model.ToInput()) is false)
            {
                return NotFound();
            }

            TempData["ReviewMessage"] = "Обзор сохранён.";
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            model.Id = id;
            return View("~/Views/Admin/Reviews/Edit.cshtml", model);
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

        if (_reviewContentService.Delete(id) is false)
        {
            return NotFound();
        }

        TempData["ReviewMessage"] = "Обзор удалён.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> AuthorizeAsync()
    {
        MemberIdentityUser member = await _memberManager.GetCurrentMemberAsync();
        if (member is null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Request.Path + Request.QueryString });
        }

        return await _memberRoleService.CanWriteReviewsAsync() ? null : StatusCode(403);
    }
}
