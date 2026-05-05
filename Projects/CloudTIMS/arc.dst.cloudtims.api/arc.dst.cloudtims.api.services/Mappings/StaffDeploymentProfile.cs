using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class StaffDeploymentProfile: Profile
    {
        #region Constructors

        public StaffDeploymentProfile()
        {
            CreateMap<Data.Entities.StaffDeployment, Models.StaffDeployment>().ReverseMap();
        }

        #endregion
    }
}
