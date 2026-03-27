using AkademiQMongoDb.Dtos.StoryVideoDto;
using AkademiQMongoDb.Entities;
using AkademiQMongoDb.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace AkademiQMongoDb.Services.StoryVideoServices
{
    public class StoryVideoService : IStoryVideoService
    {
        private readonly IMongoCollection<StoryVideo> _collection;
        private readonly IMapper _mapper;

        public StoryVideoService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _collection = database.GetCollection<StoryVideo>(databaseSettings.StoryVideoCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultStoryVideoDto>> GetAllAsync()
        {
            var values = await _collection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultStoryVideoDto>>(values);
        }

        public async Task CreateAsync(CreateStoryVideoDto dto)
        {
            var entity = _mapper.Map<StoryVideo>(dto);
            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(UpdateStoryVideoDto dto)
        {
            var entity = _mapper.Map<StoryVideo>(dto);
            await _collection.FindOneAndReplaceAsync(x => x.StoryVideoId == dto.StoryVideoId, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.StoryVideoId == id);
        }

        public async Task<GetStoryVideoByIdDto> GetByIdAsync(string id)
        {
            var value = await _collection.Find(x => x.StoryVideoId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetStoryVideoByIdDto>(value);
        }
    }
}
