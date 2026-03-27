using AkademiQMongoDb.Dtos.SSSDto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace AkademiQMongoDb.Services.SSSServices
{
    public class SSSService : ISSSService
    {
        private readonly IMongoCollection<SSS> _sssCollection;
        private readonly IMapper _mapper;

        public SSSService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _sssCollection = database.GetCollection<SSS>(databaseSettings.SSSCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultSSSDto>> GetAllAsync()
        {
            var values = await _sssCollection.Find(x => true).SortBy(x => x.Order).ToListAsync();
            return _mapper.Map<List<ResultSSSDto>>(values);
        }

        public async Task<GetSSSByIdDto> GetByIdAsync(string id)
        {
            var value = await _sssCollection.Find(x => x.SSSId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetSSSByIdDto>(value);
        }

        public async Task CreateAsync(CreateSSSDto dto)
        {
            var value = _mapper.Map<SSS>(dto);
            await _sssCollection.InsertOneAsync(value);
        }

        public async Task UpdateAsync(UpdateSSSDto dto)
        {
            var value = _mapper.Map<SSS>(dto);
            await _sssCollection.FindOneAndReplaceAsync(x => x.SSSId == dto.SSSId, value);
        }

        public async Task DeleteAsync(string id)
        {
            await _sssCollection.DeleteOneAsync(x => x.SSSId == id);
        }
    }
}
