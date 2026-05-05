using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.GenericRepository.Abstractions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GapRepository
{
    public abstract class GapRepositoryTestBase: TestBase
    {
        #region Protected Methods

        protected IGapRepository CreateRepository(IDataContext dataContext)
        {
            return new Data.Repositories.GapRepository(dataContext,
                CreateLogger<Data.Repositories.GapRepository>().Object, CreateMapper());
        }

        #endregion
    }
}
