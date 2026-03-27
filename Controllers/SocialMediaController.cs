using AkademiQMongoDb.Dtos.SocialMediaDto;
using AkademiQMongoDb.Services.SocialMediaServices;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.Controllers
{
    public class SocialMediaController : Controller
    {
        private readonly ISocialMediaService _service;

        public SocialMediaController(ISocialMediaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> SocialMediaList()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSocialMedia()
        {
            return View(new CreateSocialMediaDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateSocialMedia(CreateSocialMediaDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(SocialMediaList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSocialMedia(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSocialMedia(UpdateSocialMediaDto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(SocialMediaList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSocialMedia(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(SocialMediaList));
        }
    }
}
