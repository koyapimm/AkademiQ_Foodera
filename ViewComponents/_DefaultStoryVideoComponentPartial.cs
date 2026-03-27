using AkademiQMongoDb.Dtos.StoryVideoDto;
using AkademiQMongoDb.Services.StoryVideoServices;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQMongoDb.ViewComponents
{
    public class _DefaultStoryVideoComponentPartial : ViewComponent
    {
        private readonly IStoryVideoService _service;

        public _DefaultStoryVideoComponentPartial(IStoryVideoService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _service.GetAllAsync();
            var first = values != null && values.Count > 0 ? values[0] : new ResultStoryVideoDto();
            return View(first);
        }
    }
}
