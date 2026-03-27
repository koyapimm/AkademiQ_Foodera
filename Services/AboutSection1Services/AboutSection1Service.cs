using AkademiQMongoDb.Dtos.AboutSection1Dto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace AkademiQMongoDb.Services.AboutSection1Services
{
    public class AboutSection1Service : IAboutSection1Service
    {
        private readonly IMongoCollection<AboutSection1> _collection;
        private readonly IMapper _mapper;

        public AboutSection1Service(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _collection = database.GetCollection<AboutSection1>(databaseSettings.AboutSection1CollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultAboutSection1Dto>> GetAllAsync()
        {
            var values = await _collection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAboutSection1Dto>>(values);
        }

        public async Task<CreateAboutSection1Dto> CreateAsync(CreateAboutSection1Dto dto)
        {
            var entity = _mapper.Map<AboutSection1>(dto);
            await _collection.InsertOneAsync(entity);
            return dto;
        }

        public async Task UpdateAsync(UpdateAboutSection1Dto dto)
        {
            var entity = _mapper.Map<AboutSection1>(dto);
            await _collection.FindOneAndReplaceAsync(x => x.AboutSection1Id == dto.AboutSection1Id, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.AboutSection1Id == id);
        }

        public async Task<GetAboutSection1ByIdDto> GetByIdAsync(string id)
        {
            var value = await _collection.Find(x => x.AboutSection1Id == id).FirstOrDefaultAsync();
            return _mapper.Map<GetAboutSection1ByIdDto>(value);
        }
    }
}
