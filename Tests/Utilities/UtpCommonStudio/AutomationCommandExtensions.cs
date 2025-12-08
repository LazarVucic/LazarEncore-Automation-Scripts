namespace Tests.Utilities.UtpCommonStudio;

using IGT.Utp.Framework;
using IGT.Utp.Framework.Client;

/// <summary>
///     Extension methods for <see cref="AutomationCommand"/> to provide
///     convenient parsing and data extraction utilities for UTP commands.
/// </summary>
public static class AutomationCommandExtensions
{
    #region Methods

    /// <summary>
    ///     Extracts a boolean result from an <see cref="AutomationCommand"/> response.
    ///     <para>
    ///         This is a workaround for an issue with <see cref="IGT.Utp.Framework.AutomationCommandExtensions.GetResult{T}()"/>
    ///         where the standardized bool string has its first letter capitalized (e.g., "True", "False")
    ///         and does not lend itself to be converted easily by the embedded JsonConverter in
    ///         <see cref="IGT.Utp.Framework.AutomationCommandExtensions.ResolveResponseElement{T}(string)"/>.
    ///     </para>
    /// </summary>
    /// <param name="response">
    ///     The <see cref="AutomationCommand"/> response containing the 'Result' parameter.
    /// </param>
    /// <returns>
    ///     The boolean value parsed from the 'Result' parameter. Returns true for "True" (case-insensitive)
    ///     and false for "False" (case-insensitive).
    /// </returns>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the 'Result' parameter is not found in the response, or when the
    ///     parameter value cannot be parsed as a valid boolean string.
    /// </exception>
    public static bool GetBooleanResult(this AutomationCommand response)
    {
        var parameterValue = CommandHelper.GetParameterValue(response, "Result") ?? throw new InvalidOperationException(
                $"Parameter 'Result' not found in the AutomationCommand '{response.Command}' response.");

        var success = bool.TryParse(parameterValue, out var boolResult);
        if (!success)
        {
            throw new InvalidOperationException(
                $"Parameter 'Result' with value '{parameterValue}' in the AutomationCommand '{response.Command}' response is not a valid boolean.");
        }

        return boolResult;
    }

    #endregion
}
