using AutoMapper;

namespace Arc.Dst.CloudTims.Api.Services.Mappings
{
    public class DocumentTypeProfile: Profile
    {
        #region Constructors

        public DocumentTypeProfile()
        {
            CreateMap<Data.Entities.DocumentType, Models.DocumentType>().ReverseMap();
        }

        #endregion
    }
}
