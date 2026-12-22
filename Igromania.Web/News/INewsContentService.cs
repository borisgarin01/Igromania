using Igromania.Web.ViewModels.News;
using Umbraco.Cms.Core.Models;

namespace Igromania.Web.News;

public interface INewsContentService
{
    IContent Create(NewsInputModel input);

    bool Update(int id, NewsInputModel input);

    bool Delete(int id);
}
