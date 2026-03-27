using AkademiQMongoDb.Dtos.AboutSection1Dto;

namespace AkademiQMongoDb.Services.AboutSection1Services
{
    public interface IAboutSection1Service
    {
        Task<List<ResultAboutSection1Dto>> GetAllAsync();
        Task<CreateAboutSection1Dto> CreateAsync(CreateAboutSection1Dto dto);
        Task UpdateAsync(UpdateAboutSection1Dto dto);
        Task DeleteAsync(string id);
        Task<GetAboutSection1ByIdDto> GetByIdAsync(string id);
    }
}
