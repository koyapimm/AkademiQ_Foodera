using AkademiQMongoDb.Dtos.SocialMediaDto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace AkademiQMongoDb.Services.SocialMediaServices
{
    public class SocialMediaService : ISocialMediaService
    {
        private readonly IMongoCollection<SocialMedia> _socialMediaCollection;
        private readonly IMapper _mapper;

        public SocialMediaService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _socialMediaCollection = database.GetCollection<SocialMedia>(databaseSettings.SocialMediaCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultSocialMediaDto>> GetAllAsync()
        {
            var values = await _socialMediaCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultSocialMediaDto>>(values);
        }

        public async Task<GetSocialMediaByIdDto> GetByIdAsync(string id)
        {
            var value = await _socialMediaCollection.Find(x => x.SocialMediaId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetSocialMediaByIdDto>(value);
        }

        public async Task CreateAsync(CreateSocialMediaDto dto)
        {
            var value = _mapper.Map<SocialMedia>(dto);
            await _socialMediaCollection.InsertOneAsync(value);
        }

        public async Task UpdateAsync(UpdateSocialMediaDto dto)
        {
            var value = _mapper.Map<SocialMedia>(dto);
            await _socialMediaCollection.FindOneAndReplaceAsync(x => x.SocialMediaId == dto.SocialMediaId, value);
        }

        public async Task DeleteAsync(string id)
        {
            await _socialMediaCollection.DeleteOneAsync(x => x.SocialMediaId == id);
        }
    }
}
