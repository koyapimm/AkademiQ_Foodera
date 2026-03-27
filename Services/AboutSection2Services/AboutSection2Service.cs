using AkademiQMongoDb.Dtos.AboutSection2Dto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace AkademiQMongoDb.Services.AboutSection2Services
{
    public class AboutSection2Service : IAboutSection2Service
    {
        private readonly IMongoCollection<AboutSection2> _collection;
        private readonly IMapper _mapper;

        public AboutSection2Service(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _collection = database.GetCollection<AboutSection2>(databaseSettings.AboutSection2CollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultAboutSection2Dto>> GetAllAsync()
        {
            var values = await _collection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAboutSection2Dto>>(values);
        }

        public async Task<CreateAboutSection2Dto> CreateAsync(CreateAboutSection2Dto dto)
        {
            var entity = _mapper.Map<AboutSection2>(dto);
            await _collection.InsertOneAsync(entity);
            return dto;
        }

        public async Task UpdateAsync(UpdateAboutSection2Dto dto)
        {
            var entity = _mapper.Map<AboutSection2>(dto);
            await _collection.FindOneAndReplaceAsync(x => x.AboutSection2Id == dto.AboutSection2Id, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.AboutSection2Id == id);
        }

        public async Task<GetAboutSection2ByIdDto> GetByIdAsync(string id)
        {
            var value = await _collection.Find(x => x.AboutSection2Id == id).FirstOrDefaultAsync();
            return _mapper.Map<GetAboutSection2ByIdDto>(value);
        }
    }
}
