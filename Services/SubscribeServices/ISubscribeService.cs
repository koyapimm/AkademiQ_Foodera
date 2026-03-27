using AkademiQMongoDb.Dtos.SubscribeDto;

namespace AkademiQMongoDb.Services.SubscribeServices
{
    public interface ISubscribeService
    {
        Task<List<ResultSubscribeDto>> GetAllAsync();
        Task<GetSubscribeByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateSubscribeDto dto);
        Task UpdateAsync(UpdateSubscribeDto dto);
        Task DeleteAsync(string id);
        Task<bool> ExistsByEmailAsync(string email);
    }
}
