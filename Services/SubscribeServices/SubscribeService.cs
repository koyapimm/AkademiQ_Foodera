using AkademiQMongoDb.Dtos.SubscribeDto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace AkademiQMongoDb.Services.SubscribeServices
{
    public class SubscribeService : ISubscribeService
    {
        private readonly IMongoCollection<Subscribe> _subscribeCollection;
        private readonly IMapper _mapper;

        public SubscribeService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _subscribeCollection = database.GetCollection<Subscribe>(databaseSettings.SubscribeCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultSubscribeDto>> GetAllAsync()
        {
            var values = await _subscribeCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultSubscribeDto>>(values);
        }

        public async Task<GetSubscribeByIdDto> GetByIdAsync(string id)
        {
            var value = await _subscribeCollection.Find(x => x.SubscribeId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetSubscribeByIdDto>(value);
        }

        public async Task CreateAsync(CreateSubscribeDto dto)
        {
            var exists = await ExistsByEmailAsync(dto.Email);
            if (exists)
            {
                return;
            }

            var entity = _mapper.Map<Subscribe>(dto);
            entity.CreatedDate = DateTime.UtcNow;
            await _subscribeCollection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(UpdateSubscribeDto dto)
        {
            var entity = _mapper.Map<Subscribe>(dto);
            await _subscribeCollection.FindOneAndReplaceAsync(x => x.SubscribeId == dto.SubscribeId, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _subscribeCollection.DeleteOneAsync(x => x.SubscribeId == id);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            var count = await _subscribeCollection.CountDocumentsAsync(x => x.Email == email);
            return count > 0;
        }
    }
}
