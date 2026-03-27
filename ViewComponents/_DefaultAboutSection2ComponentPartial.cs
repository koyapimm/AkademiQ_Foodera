using AkademiQMongoDb.Dtos.AboutListDto;
using AkademiQMongoDb.Dtos.AboutSection2Dto;
using AkademiQMongoDb.Models;
using AkademiQMongoDb.Services.AboutListServices;
using AkademiQMongoDb.Services.AboutSection2Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.ViewComponents
{
    public class _DefaultAboutSection2ComponentPartial : ViewComponent
    {
        private readonly IAboutSection2Service _aboutSection2Service;
        private readonly IAboutListService _aboutListService;

        public _DefaultAboutSection2ComponentPartial(IAboutSection2Service aboutSection2Service, IAboutListService aboutListService)
        {
            _aboutSection2Service = aboutSection2Service;
            _aboutListService = aboutListService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var aboutSection2Values = await _aboutSection2Service.GetAllAsync();
            var aboutListValues = await _aboutListService.GetAllAsync();

            var vm = new AboutSection2ViewModel
            {
                AboutSection2 = aboutSection2Values != null && aboutSection2Values.Count > 0 ? aboutSection2Values[0] : new ResultAboutSection2Dto(),
                AboutList = aboutListValues ?? new List<ResultAboutListDto>()
            };

            return View(vm);
        }
    }
}
