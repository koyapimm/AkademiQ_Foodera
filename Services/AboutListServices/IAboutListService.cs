using AkademiQMongoDb.Dtos.AboutListDto;

namespace AkademiQMongoDb.Services.AboutListServices
{
    public interface IAboutListService
    {
        Task<List<ResultAboutListDto>> GetAllAsync();
        Task CreateAsync(CreateAboutListDto dto);
        Task UpdateAsync(UpdateAboutListDto dto);
        Task DeleteAsync(string id);
        Task<GetAboutListByIdDto> GetByIdAsync(string id);
    }
}
