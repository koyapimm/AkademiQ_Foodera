using AkademiQMongoDb.Dtos.OrderDto;

namespace AkademiQMongoDb.Services.OrderServices
{
    public interface IOrderService
    {
        Task<List<ResultOrderDto>> GetAllAsync();
        Task<GetOrderByIdDto> GetByIdAsync(string id);
        Task CreateAsync(CreateOrderDto dto);
        Task UpdateAsync(UpdateOrderDto dto);
        Task DeleteAsync(string id);
    }
}
