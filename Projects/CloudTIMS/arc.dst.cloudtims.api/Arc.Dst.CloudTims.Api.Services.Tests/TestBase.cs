using System.Security.Claims;
using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Mappings;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests
{
    public abstract class TestBase
    {
        #region Protected Methods

        /// <summary>
        /// Creates a new fake http context accessor with the specified username.
        /// </summary>
        /// <param name="userName">Username to be returned as the authenticated user.</param>
        /// <returns>Instance that was created.</returns>
        protected static IHttpContextAccessor CreateHttpContextAccessor(string userName)
        {
            Mock<IHttpContextAccessor> httpContextAccessor = new();
            Mock<HttpContext> context = new();
            Mock<ClaimsPrincipal> claimsPrincipal = new();

            httpContextAccessor.Setup(s => s.HttpContext).Returns(context.Object);
            context.Setup(s => s.User).Returns(claimsPrincipal.Object);
            claimsPrincipal.Setup(s => s.Claims).Returns(new List<Claim>
            {
                new Claim("preferred_username", userName)
            });

            return httpContextAccessor.Object;
        }

        /// <summary>
        /// Creates a new fake logger.
        /// </summary>
        /// <typeparam name="LoggerType">Type of class that is being logged.</typeparam>
        /// <returns>Fake logger that was created.</returns>
        protected static Mock<ILogger<LoggerType>> CreateLogger<LoggerType>()
        {
            return new();
        }

        /// <summary>
        /// Creates a new instance of the mapper.
        /// </summary>
        /// <returns>Mapper that was created.</returns>
        protected static IMapper CreateMapper()
        {
            return new Mapper(new MapperConfiguration(config =>
            {
                IEnumerable<Type> types = typeof(ApiKeyProfile).Assembly.GetTypes()
                    .Where(w => typeof(Profile).IsAssignableFrom(w));

                foreach (Type type in types)
                {
                    config.AddProfile(type);
                }
            }));
        }

        protected static (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<RepositoryType> repository) CreateRepository<RepositoryType>() where RepositoryType : class
        {
            Mock<ICloudTimsUnitOfWork> unitOfWork = new();
            Mock<RepositoryType> repository = new();

            unitOfWork.Setup(s => s.GetRepository<RepositoryType>()).Returns(repository.Object);

            return (unitOfWork, repository);
        }

        #endregion
    }
}
