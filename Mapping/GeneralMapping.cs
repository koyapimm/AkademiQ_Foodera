using AkademiQMongoDb.Dtos.ProductDto;
using AkademiQMongoDb.Dtos.TestimonialDto;
using AkademiQMongoDb.Dtos.FeatureDto;
using AkademiQMongoDb.Dtos.AboutListDto;
using AkademiQMongoDb.Dtos.AboutSection1Dto;
using AkademiQMongoDb.Dtos.AboutSection2Dto;
using AkademiQMongoDb.Dtos.StoryVideoDto;
using AkademiQMongoDb.Dtos.SSSDto;
using AkademiQMongoDb.Dtos.SocialMediaDto;
using AkademiQMongoDb.Dtos.OrderDto;
using AkademiQMongoDb.Dtos.SubscribeDto;
using AkademiQMongoDb.Entities;
using AutoMapper;

namespace AkademiQMongoDb.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {
            CreateMap<Feature, ResultFeatureDto>().ReverseMap();
            CreateMap<Feature, CreateFeatureDto>().ReverseMap();
            CreateMap<Feature, UpdateFeatureDto>().ReverseMap();
            CreateMap<Feature, GetFeatureByIdDto>().ReverseMap();

            CreateMap<Product, ResultProductDto>().ReverseMap();
            CreateMap<Product, CreateProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
            CreateMap<Product, GetProductByIdDto>().ReverseMap();

            CreateMap<Testimonial, ResultTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, CreateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, UpdateTestimonialDto>().ReverseMap();
            CreateMap<Testimonial, GetTestimonialByIdDto>().ReverseMap();

            CreateMap<AboutList, ResultAboutListDto>().ReverseMap();
            CreateMap<AboutList, CreateAboutListDto>().ReverseMap();
            CreateMap<AboutList, UpdateAboutListDto>().ReverseMap();
            CreateMap<AboutList, GetAboutListByIdDto>().ReverseMap();

            CreateMap<AboutSection1, ResultAboutSection1Dto>().ReverseMap();
            CreateMap<AboutSection1, CreateAboutSection1Dto>().ReverseMap();
            CreateMap<AboutSection1, UpdateAboutSection1Dto>().ReverseMap();
            CreateMap<AboutSection1, GetAboutSection1ByIdDto>().ReverseMap();

            CreateMap<AboutSection2, ResultAboutSection2Dto>().ReverseMap();
            CreateMap<AboutSection2, CreateAboutSection2Dto>().ReverseMap();
            CreateMap<AboutSection2, UpdateAboutSection2Dto>().ReverseMap();
            CreateMap<AboutSection2, GetAboutSection2ByIdDto>().ReverseMap();

            CreateMap<StoryVideo, ResultStoryVideoDto>().ReverseMap();
            CreateMap<StoryVideo, CreateStoryVideoDto>().ReverseMap();
            CreateMap<StoryVideo, UpdateStoryVideoDto>().ReverseMap();
            CreateMap<StoryVideo, GetStoryVideoByIdDto>().ReverseMap();

            CreateMap<SSS, ResultSSSDto>().ReverseMap();
            CreateMap<SSS, CreateSSSDto>().ReverseMap();
            CreateMap<SSS, UpdateSSSDto>().ReverseMap();
            CreateMap<SSS, GetSSSByIdDto>().ReverseMap();

            CreateMap<SocialMedia, ResultSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, CreateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, UpdateSocialMediaDto>().ReverseMap();
            CreateMap<SocialMedia, GetSocialMediaByIdDto>().ReverseMap();

            CreateMap<Order, ResultOrderDto>().ReverseMap();
            CreateMap<Order, CreateOrderDto>().ReverseMap();
            CreateMap<Order, UpdateOrderDto>().ReverseMap();
            CreateMap<Order, GetOrderByIdDto>().ReverseMap();

            CreateMap<Subscribe, ResultSubscribeDto>().ReverseMap();
            CreateMap<Subscribe, CreateSubscribeDto>().ReverseMap();
            CreateMap<Subscribe, UpdateSubscribeDto>().ReverseMap();
            CreateMap<Subscribe, GetSubscribeByIdDto>().ReverseMap();
        }
    }
}
