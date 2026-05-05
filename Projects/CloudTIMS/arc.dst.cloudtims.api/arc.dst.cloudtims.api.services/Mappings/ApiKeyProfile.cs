using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class ApiKeyProfile: Profile
    {
        #region Constructors

        public ApiKeyProfile()
        {
            CreateMap<Data.Entities.ApiKey, Models.ApiKey>().ReverseMap();
            CreateMap<Data.Entities.ApiKey, Authentication.Models.ApiKey>();
        }

        #endregion
    }
}
