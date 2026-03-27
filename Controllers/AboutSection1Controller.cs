using AkademiQMongoDb.Dtos.AboutSection1Dto;
using AkademiQMongoDb.Services.AboutSection1Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.Controllers
{
    public class AboutSection1Controller : Controller
    {
        private readonly IAboutSection1Service _service;

        public AboutSection1Controller(IAboutSection1Service service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> AboutSection1List()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAboutSection1()
        {
            return View(new CreateAboutSection1Dto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateAboutSection1(CreateAboutSection1Dto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(AboutSection1List));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAboutSection1(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAboutSection1(UpdateAboutSection1Dto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(AboutSection1List));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAboutSection1(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(AboutSection1List));
        }
    }
}
