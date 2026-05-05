using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class GapProfile: Profile
    {
        #region Constructors

        public GapProfile()
        {
            CreateMap<Data.Entities.Gap, Models.Gap>().ReverseMap();
        }

        #endregion
    }
}
