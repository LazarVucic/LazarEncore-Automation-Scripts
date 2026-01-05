namespace Tests.Utilities.UtpCommonStudio;

using IGT.Utp.Framework;
using IGT.Utp.Framework.Client;
using System;
using System.Drawing;
using System.IO;
using System.Text.Json.Nodes;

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

    /// <summary>
    /// Parses the first parameter of the response as a JSON node.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>The parsed JSON node.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the parameter cannot be parsed as JSON.</exception>
    public static JsonNode GetJsonNodeResult(this AutomationCommand response)
    {
        var parameterValue = CommandHelper.GetParameterValue(response, "Result") ?? throw new InvalidOperationException(
                $"Parameter 'Result' not found in the AutomationCommand '{response.Command}' response.");

        var json = JsonNode.Parse(parameterValue)!;
        if (json == null)
        {
            throw new InvalidOperationException(
                $"Parameter 'Result' with value '{parameterValue}' in the AutomationCommand '{response.Command}' response is not a valid json node.");
        }
        
        return json;
    }

    /// <summary>
    /// Converts a list of AutomationParameter objects containing base64-encoded image data to an array of Image objects.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>An array of Image objects created from the base64 data.</returns>
    public static Image[] GetImageArrayResult(this AutomationCommand response) 
    {
        var images = new List<Image>();
        foreach (var param in response.Parameters)
        {
            if (string.IsNullOrWhiteSpace(param.Value) || param.Value.Length < 50)
            {
                throw new InvalidOperationException(
                    $"No valid images found in the AutomationCommand '{response.Command}' response.");
            }

            var imageBytes = Convert.FromBase64String(param.Value);
            var ms = new MemoryStream(imageBytes);
            var img = Image.FromStream(ms);
            images.Add(img);
        }
        return [.. images];
    }

    #endregion
}
