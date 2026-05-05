using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class PositionProfile: Profile
    {
        #region Constructors

        public PositionProfile()
        {
            CreateMap<Data.Entities.Position, Models.Position>().ReverseMap();
        }

        #endregion
    }
}
