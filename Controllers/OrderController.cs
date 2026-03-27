using AkademiQMongoDb.Dtos.OrderDto;
using AkademiQMongoDb.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AkademiQMongoDb.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> OrderList()
        {
            var values = await _service.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateOrder()
        {
            return View(new CreateOrderDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(OrderList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateOrder(string id)
        {
            var value = await _service.GetByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrder(UpdateOrderDto dto)
        {
            await _service.UpdateAsync(dto);
            return RedirectToAction(nameof(OrderList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteOrder(string id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(OrderList));
        }

        // Public UI endpoint (template altindaki order formundan POST gelir).
        [HttpPost]
        public async Task<IActionResult> OrderNow(CreateOrderDto dto)
        {
            await _service.CreateAsync(dto);
            return RedirectToAction("Index", "Default");
        }
    }
}
