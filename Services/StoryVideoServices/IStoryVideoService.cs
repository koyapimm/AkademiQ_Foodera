using AkademiQMongoDb.Dtos.StoryVideoDto;

namespace AkademiQMongoDb.Services.StoryVideoServices
{
    public interface IStoryVideoService
    {
        Task<List<ResultStoryVideoDto>> GetAllAsync();
        Task CreateAsync(CreateStoryVideoDto dto);
        Task UpdateAsync(UpdateStoryVideoDto dto);
        Task DeleteAsync(string id);
        Task<GetStoryVideoByIdDto> GetByIdAsync(string id);
    }
}
