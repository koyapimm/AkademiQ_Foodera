using AkademiQMongoDb.Dtos.SSSDto;
using AkademiQMongoDb.Services.SSSServices;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.Controllers
{
    public class SSSController : Controller
    {
        private readonly ISSSService _service;

        public SSSController(ISSSService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> SSSList()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSSS()
        {
            return View(new CreateSSSDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateSSS(CreateSSSDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(SSSList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSSS(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSSS(UpdateSSSDto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(SSSList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSSS(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(SSSList));
        }
    }
}
