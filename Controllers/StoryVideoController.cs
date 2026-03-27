using AkademiQMongoDb.Dtos.StoryVideoDto;
using AkademiQMongoDb.Services.StoryVideoServices;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.Controllers
{
    public class StoryVideoController : Controller
    {
        private readonly IStoryVideoService _service;

        public StoryVideoController(IStoryVideoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> StoryVideoList()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateStoryVideo()
        {
            return View(new CreateStoryVideoDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateStoryVideo(CreateStoryVideoDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(StoryVideoList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateStoryVideo(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStoryVideo(UpdateStoryVideoDto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(StoryVideoList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteStoryVideo(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(StoryVideoList));
        }
    }
}
