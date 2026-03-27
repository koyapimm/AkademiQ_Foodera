using AkademiQMongoDb.Dtos.AboutSection1Dto;
using AkademiQMongoDb.Services.AboutSection1Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.ViewComponents
{
    public class _DefaultAboutSection1ComponentPartial : ViewComponent
    {
        private readonly IAboutSection1Service _service;

        public _DefaultAboutSection1ComponentPartial(IAboutSection1Service service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _service.GetAllAsync();
            var first = values != null && values.Count > 0 ? values[0] : new ResultAboutSection1Dto();
            return View(first);
        }
    }
}
