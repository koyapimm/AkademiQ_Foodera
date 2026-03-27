using AkademiQMongoDb.Dtos.AboutSection2Dto;
using AkademiQMongoDb.Services.AboutSection2Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.Controllers
{
    public class AboutSection2Controller : Controller
    {
        private readonly IAboutSection2Service _service;

        public AboutSection2Controller(IAboutSection2Service service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> AboutSection2List()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAboutSection2()
        {
            return View(new CreateAboutSection2Dto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateAboutSection2(CreateAboutSection2Dto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(AboutSection2List));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAboutSection2(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAboutSection2(UpdateAboutSection2Dto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(AboutSection2List));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAboutSection2(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(AboutSection2List));
        }
    }
}
