using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Igromania.Web.Cms;
using Igromania.Web.Games;
using Igromania.Web.Headless;
using Igromania.Web.Info;
using Igromania.Web.ViewModels.Info;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace Igromania.Web.Controllers;

internal sealed record SitemapEntry(string Path, DateTime? LastModified);
