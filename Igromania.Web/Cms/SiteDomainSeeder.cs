using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.ContentEditing;
using Umbraco.Cms.Core.Services;

namespace Igromania.Web.Cms;

/// <summary>
/// Ensures that the public hostnames from configuration are bound to the home page.
/// </summary>
public static class SiteDomainSeeder
{
    public static async Task EnsureAsync(IServiceProvider services, IContent home, ILogger logger)
    {
        IConfiguration configuration = services.GetRequiredService<IConfiguration>();
        IDomainService domainService = services.GetRequiredService<IDomainService>();
        ILanguageService languageService = services.GetRequiredService<ILanguageService>();

        string[] configuredDomains = configuration.GetSection("Site:Domains")
            .GetChildren()
            .Select(section => section.Value)
            .Where(domain => string.IsNullOrWhiteSpace(domain) is false)
            .Select(domain => domain.Trim().ToLowerInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (configuredDomains.Length == 0)
        {
            return;
        }

        IDomain[] existingDomains = (await domainService.GetAssignedDomainsAsync(home.Key, includeWildcards: false)).ToArray();
        if (configuredDomains.All(domain => existingDomains.Any(item =>
                string.Equals(item.DomainName, domain, StringComparison.OrdinalIgnoreCase))))
        {
            return;
        }

        ILanguage defaultLanguage = await languageService.GetDefaultLanguageAsync();
        string isoCode = defaultLanguage?.IsoCode ?? "en-US";

        var domains = existingDomains
            .Select(domain => new DomainModel
            {
                DomainName = domain.DomainName,
                IsoCode = domain.LanguageIsoCode ?? isoCode
            })
            .ToList();
        foreach (string domain in configuredDomains)
        {
            if (domains.Any(item => string.Equals(item.DomainName, domain, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            domains.Add(new DomainModel { DomainName = domain, IsoCode = isoCode });
        }

        var result = await domainService.UpdateDomainsAsync(home.Key, new DomainsUpdateModel
        {
            DefaultIsoCode = isoCode,
            Domains = domains
        });
        if (result.Success is false)
        {
            logger.LogError(
                "Could not bind site domains ({Domains}) to the home page: {Status}.",
                string.Join(", ", configuredDomains),
                result.Result);
        }
    }
}
