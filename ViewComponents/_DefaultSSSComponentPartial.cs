using AkademiQMongoDb.Dtos.SSSDto;
using AkademiQMongoDb.Services.SSSServices;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AkademiQMongoDb.ViewComponents
{
    public class _DefaultSSSComponentPartial : ViewComponent
    {
        private readonly ISSSService _service;

        public _DefaultSSSComponentPartial(ISSSService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _service.GetAllAsync();
            var list = values?
                .Where(x => x.IsActive)
                .OrderBy(x => x.Order)
                .Take(4)
                .ToList() ?? new List<ResultSSSDto>();

            return View(list);
        }
    }
}

