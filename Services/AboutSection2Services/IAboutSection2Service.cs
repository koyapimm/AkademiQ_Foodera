using AkademiQMongoDb.Dtos.AboutSection2Dto;

namespace AkademiQMongoDb.Services.AboutSection2Services
{
    public interface IAboutSection2Service
    {
        Task<List<ResultAboutSection2Dto>> GetAllAsync();
        Task<CreateAboutSection2Dto> CreateAsync(CreateAboutSection2Dto dto);
        Task UpdateAsync(UpdateAboutSection2Dto dto);
        Task DeleteAsync(string id);
        Task<GetAboutSection2ByIdDto> GetByIdAsync(string id);
    }
}
