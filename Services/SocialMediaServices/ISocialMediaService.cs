using AkademiQMongoDb.Dtos.SocialMediaDto;

namespace AkademiQMongoDb.Services.SocialMediaServices
{
    public interface ISocialMediaService
    {
        Task<List<ResultSocialMediaDto>> GetAllAsync();
        Task<GetSocialMediaByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateSocialMediaDto dto);
        Task UpdateAsync(UpdateSocialMediaDto dto);
        Task DeleteAsync(string id);
    }
}
