using System.Diagnostics.CodeAnalysis;

namespace Arc.Dst.CloudTims.Api.Services.Exceptions
{
    public class ExistsAlreadyException(string modelName, Dictionary<string, string> properties) 
        : Exception($"{modelName} already has a {string.Join(',',properties.Keys) } with value(s) '{string.Join(',', properties.Values)}'.")

    {
        #region Public Methods

        /// <summary>
        /// Throws an exception of <see cref="ExistsAlreadyException"/> if the passed method returns true for the value already existing.
        /// </summary>
        /// <param name="checkForValue">Method to be executed to check if the property value(s) already</param>
        /// <param name="modelName">Name of the model that the check if verifying if exists already or not.</param>
        /// <param name="properties">Property name and values being checked.</param>
        public static void ThrowIfExists(Func<Task<bool>> checkForValue, string modelName, Dictionary<string, string> properties)
        {
            bool checkStatus = checkForValue.Invoke().Result;

            if(checkStatus)
            {
                Throw(modelName, properties);
            }
        }

        #endregion

        #region Internal Methods

        [DoesNotReturn]
        internal static void Throw(string modelName, Dictionary<string, string> properties) =>
            throw new ExistsAlreadyException(modelName, properties);

        #endregion
    }
}
