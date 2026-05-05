using Microsoft.Extensions.Logging;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests
{
    public class TestBase
    {
        #region Protected Methods

        protected Mock<ILogger<T>> CreateLogger<T>()
        {
            return new Mock<ILogger<T>>();
        }

        #endregion
    }
}
