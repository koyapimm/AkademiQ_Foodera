using AkademiQMongoDb.Dtos.AboutListDto;
using AkademiQMongoDb.Services.AboutListServices;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.Controllers
{
    public class AboutListController : Controller
    {
        private readonly IAboutListService _service;

        public AboutListController(IAboutListService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> AboutListList()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAboutList()
        {
            return View(new CreateAboutListDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateAboutList(CreateAboutListDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(AboutListList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAboutList(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAboutList(UpdateAboutListDto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(AboutListList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAboutList(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(AboutListList));
        }
    }
}
