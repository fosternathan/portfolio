using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class StaffProfile: Profile
    {
        #region Constructors

        public StaffProfile()
        {
            CreateMap<Data.Entities.Staff, Models.Staff>().ReverseMap();
            CreateMap<Models.Staff, Authentication.Models.User>()
                .ForMember(d => d.Id, options => options.MapFrom(s => s.Id))
                .ForMember(d => d.DisasterReponseId, options => options.MapFrom(s => s.ActiveDeployment!.DisasterResponseId))
                .ForMember(d => d.EmailAddress, options => options.MapFrom(s => s.EmailAddress ?? s.ActiveDeployment!.DrEmailAddress))
                .ForMember(d => d.FirstName, options => options.MapFrom(s => s.FirstName))
                .ForMember(d => d.LastName, options => options.MapFrom(s => s.LastName))
                .ForMember(d => d.Role, options => options.MapFrom(s => s.RoleId ?? s.ActiveDeployment!.RoleId));
        }

        #endregion
    }
}
