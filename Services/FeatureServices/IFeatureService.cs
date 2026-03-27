using AkademiQMongoDb.Dtos.FeatureDto;

namespace AkademiQMongoDb.Services.FeatureServices
{
    public interface IFeatureService
    {
        Task<List<ResultFeatureDto>> GetAllFeatureAsync();
        Task CreateFeatureAsync(CreateFeatureDto createfeatureDto);
        Task UpdateFeatureAsync(UpdateFeatureDto updatefeatureDto);
        Task DeleteFeatureAsync(string id);
        Task<GetFeatureByIdDto> GetFeatureByIdAsync(string id);
    }
}
