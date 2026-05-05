using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class VehicleModelProfile: Profile
    {
        #region Constructors

        public VehicleModelProfile()
        {
            CreateMap<Data.Entities.VehicleModel, Models.VehicleModel>().ReverseMap();
        }

        #endregion
    }
}
