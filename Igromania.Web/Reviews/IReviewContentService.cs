using Igromania.Web.ViewModels.Review;
using Umbraco.Cms.Core.Models;

namespace Igromania.Web.Reviews;

public interface IReviewContentService
{
    IContent Create(ReviewInputModel input);

    bool Update(int id, ReviewInputModel input);

    bool Delete(int id);
}
