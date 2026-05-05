using System.Diagnostics.CodeAnalysis;
using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data
{
    [ExcludeFromCodeCoverage]
    public class CloudTimsUnitOfWork(ILogger<CloudTimsUnitOfWork> logger, IDataContext dataContext, IServiceProvider serviceProvider) 
        : UnitOfWork(dataContext, logger, serviceProvider), ICloudTimsUnitOfWork
    {
    }
}
