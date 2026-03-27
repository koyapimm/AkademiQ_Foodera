using AkademiQMongoDb.Dtos.SubscribeDto;
using AkademiQMongoDb.Services.SubscribeServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AkademiQMongoDb.Controllers
{
    public class SubscribeController : Controller
    {
        private readonly ISubscribeService _service;

        public SubscribeController(ISubscribeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> SubscribeList()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateSubscribe()
        {
            return View(new CreateSubscribeDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubscribe(CreateSubscribeDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(SubscribeList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSubscribe(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSubscribe(UpdateSubscribeDto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(SubscribeList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSubscribe(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(SubscribeList));
        }

        // Public UI endpoint (template altindaki abone formu buraya POST eder).
        [HttpPost]
        public async Task<IActionResult> SubscribeNow(CreateSubscribeDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction("Index", "Default");
        }
    }
}
