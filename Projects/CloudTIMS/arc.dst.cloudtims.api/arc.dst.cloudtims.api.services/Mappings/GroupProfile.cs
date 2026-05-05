using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class GroupProfile: Profile
    {
        #region Constructors

        public GroupProfile()
        {
            CreateMap<Data.Entities.Group, Models.Group>().ReverseMap();
        }

        #endregion
    }
}
