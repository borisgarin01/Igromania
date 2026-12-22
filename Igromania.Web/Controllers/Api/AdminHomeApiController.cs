using System;
using System.Linq;
using System.Threading.Tasks;
using Igromania.Web.Cms;
using Igromania.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Services;

namespace Igromania.Web.Controllers.Api;

[ApiController]
[Route("api/admin/home")]
public sealed class AdminHomeApiController : ControllerBase
{
    private readonly IContentService _contentService;
    private readonly IContentTypeService _contentTypeService;
    private readonly IJsonSerializer _jsonSerializer;
    private readonly IMemberRoleService _memberRoleService;

    public AdminHomeApiController(
        IContentService contentService,
        IContentTypeService contentTypeService,
        IJsonSerializer jsonSerializer,
        IMemberRoleService memberRoleService)
    {
        _contentService = contentService;
        _contentTypeService = contentTypeService;
        _jsonSerializer = jsonSerializer;
        _memberRoleService = memberRoleService;
    }

    [HttpPut]
    public async Task<IActionResult> Update(HomeViewModel model)
    {
        if (await _memberRoleService.IsCurrentMemberAdminAsync() is false)
        {
            return StatusCode(403);
        }

        if (model is null)
        {
            return BadRequest();
        }

        IContent home = _contentService.GetRootContent()
            .FirstOrDefault(content => content.ContentType.Alias == HomeContentAliases.HomePageContentType);
        if (home is null)
        {
            return NotFound();
        }

        try
        {
            HomeContentWriter.Apply(model, home, _contentTypeService, _jsonSerializer);
        }
        catch (Exception exception)
        {
            return BadRequest(new { message = exception.Message });
        }

        home.SetValue(HomeContentAliases.ComponentsInitialized, "1");
        _contentService.Save(home);

        var publishResult = _contentService.Publish(home, new[] { "*" });
        if (publishResult.Success is false)
        {
            return StatusCode(500, new { message = "Home сохранён, но публикация не удалась." });
        }

        return Ok(new
        {
            id = home.Id,
            key = home.Key,
            name = home.Name
        });
    }
}
