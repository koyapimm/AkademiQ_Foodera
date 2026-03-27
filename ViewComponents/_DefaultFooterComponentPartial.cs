using AkademiQMongoDb.Dtos.SocialMediaDto;
using AkademiQMongoDb.Services.SocialMediaServices;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AkademiQMongoDb.ViewComponents
{
    public class _DefaultFooterComponentPartial : ViewComponent
    {
        private readonly ISocialMediaService _service;

        public _DefaultFooterComponentPartial(ISocialMediaService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _service.GetAllAsync();
            var list = values?
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order)
                .ToList() ?? new System.Collections.Generic.List<ResultSocialMediaDto>();

            return View(list);
        }
    }
}
