using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class VehicleColorProfile: Profile
    {
        #region Constructors

        public VehicleColorProfile()
        {
            CreateMap<Data.Entities.VehicleColor, Models.VehicleColor>().ReverseMap();
        }

        #endregion
    }
}
