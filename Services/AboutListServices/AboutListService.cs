using AkademiQMongoDb.Dtos.AboutListDto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace AkademiQMongoDb.Services.AboutListServices
{
    public class AboutListService : IAboutListService
    {
        private readonly IMongoCollection<AboutList> _collection;
        private readonly IMapper _mapper;

        public AboutListService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _collection = database.GetCollection<AboutList>(databaseSettings.AboutListCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultAboutListDto>> GetAllAsync()
        {
            var values = await _collection.Find(x => true).SortBy(x => x.AboutListId).ToListAsync();
            return _mapper.Map<List<ResultAboutListDto>>(values);
        }

        public async Task CreateAsync(CreateAboutListDto dto)
        {
            var entity = _mapper.Map<AboutList>(dto);
            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(UpdateAboutListDto dto)
        {
            var entity = _mapper.Map<AboutList>(dto);
            await _collection.FindOneAndReplaceAsync(x => x.AboutListId == dto.AboutListId, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.AboutListId == id);
        }

        public async Task<GetAboutListByIdDto> GetByIdAsync(string id)
        {
            var value = await _collection.Find(x => x.AboutListId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetAboutListByIdDto>(value);
        }
    }
}
