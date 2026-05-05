using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class VehicleMakeProfile: Profile
    {
        #region Constructors

        public VehicleMakeProfile()
        {
            CreateMap<Data.Entities.VehicleMake, Models.VehicleMake>().ReverseMap();
        }

        #endregion
    }
}
