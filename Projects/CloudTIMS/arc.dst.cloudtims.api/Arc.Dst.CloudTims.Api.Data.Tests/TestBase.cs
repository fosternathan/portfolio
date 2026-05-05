using Arc.Dst.CloudTims.Api.Services.Mappings;
using AutoMapper;
using Microsoft.Data.Sqlite;

namespace Arc.Dst.CloudTims.Api.Data.Tests
{
    public class TestBase: Common.Data.EntityFramework.Test.TestBase
    {
        #region Protected Methods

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

                foreach(Type type in types)
                {
                    config.AddProfile(type);
                }
            }));
        }

        #endregion
    }
}
