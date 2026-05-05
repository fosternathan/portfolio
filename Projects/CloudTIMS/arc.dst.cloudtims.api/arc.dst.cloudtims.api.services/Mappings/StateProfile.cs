using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class StateProfile: Profile
    {
        #region Constructors

        public StateProfile()
        {
            CreateMap<Data.Entities.State, Models.State>().ReverseMap();
        }

        #endregion
    }
}
