using AkademiQMongoDb.Dtos.OrderDto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;
using System;

namespace AkademiQMongoDb.Services.OrderServices
{
    public class OrderService : IOrderService
    {
        private readonly IMongoCollection<Order> _orderCollection;
        private readonly IMapper _mapper;

        public OrderService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _orderCollection = database.GetCollection<Order>(databaseSettings.OrderCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultOrderDto>> GetAllAsync()
        {
            var values = await _orderCollection.Find(x => true).SortByDescending(x => x.OrderDate).ToListAsync();
            return _mapper.Map<List<ResultOrderDto>>(values);
        }

        public async Task<GetOrderByIdDto> GetByIdAsync(string id)
        {
            var value = await _orderCollection.Find(x => x.OrderId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetOrderByIdDto>(value);
        }

        public async Task CreateAsync(CreateOrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            entity.OrderDate = DateTime.UtcNow;
            entity.TotalPrice = dto.UnitPrice * dto.Quantity;
            entity.Status = "Pending";
            await _orderCollection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(UpdateOrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            await _orderCollection.FindOneAndReplaceAsync(x => x.OrderId == dto.OrderId, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _orderCollection.DeleteOneAsync(x => x.OrderId == id);
        }
    }
}
