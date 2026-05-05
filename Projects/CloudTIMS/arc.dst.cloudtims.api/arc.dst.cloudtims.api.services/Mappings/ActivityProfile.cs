using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class ActivityProfile: Profile
    {
        #region Constructors

        public ActivityProfile()
        {
            CreateMap<Data.Entities.Activity, Models.Activity>().ReverseMap();
        }

        #endregion
    }
}
