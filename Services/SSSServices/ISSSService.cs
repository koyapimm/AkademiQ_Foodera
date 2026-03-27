using AkademiQMongoDb.Dtos.SSSDto;

namespace AkademiQMongoDb.Services.SSSServices
{
    public interface ISSSService
    {
        Task<List<ResultSSSDto>> GetAllAsync();
        Task<GetSSSByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateSSSDto dto);
        Task UpdateAsync(UpdateSSSDto dto);
        Task DeleteAsync(string id);
    }
}
