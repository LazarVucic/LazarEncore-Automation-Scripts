namespace Tests.Utilities.UtpCommonStudio;

using IGT.Utp.Framework;
using System;
using System.Drawing;
using System.IO;
using System.Text.Json.Nodes;

/// <summary>
/// Extension methods for <see cref="AutomationCommand"/> to provide
/// convenient parsing and data extraction utilities for UTP commands.
/// </summary>
public static class AutomationCommandExtensions
{
    #region Methods

    /// <summary>
    /// Determines if the automation command response indicates an error.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>True if the response contains an error; otherwise, false.</returns>
    public static bool IsErrorResponse(this AutomationCommand response)
    {
        return response.Parameters.Any(p =>
            p.Name.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
            p.Name.Equals("ErrorMessage", StringComparison.OrdinalIgnoreCase) ||
            p.Name.Equals("Exception", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the first non-error parameter value from the response.
    /// Skips parameters that indicate errors.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>The value of the first non-error parameter.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the response contains an error or no valid parameters are found.
    /// </exception>
    public static string GetFirstParameterValue(this AutomationCommand response)
    {
        if (response.IsErrorResponse())
        {
            var errorParam = response.Parameters.FirstOrDefault(p =>
                p.Name.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("ErrorMessage", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Exception", StringComparison.OrdinalIgnoreCase));

            throw new InvalidOperationException(
                $"AutomationCommand '{response.Command}' returned an error: {errorParam?.Value ?? "Unknown error"}");
        }

        var parameter = response.Parameters.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Value));
        if (parameter is null)
        {
            throw new InvalidOperationException(
                $"No valid parameters found in the AutomationCommand '{response.Command}' response.");
        }

        return parameter.Value;
    }

    /// <summary>
    /// Gets all parameter values from the response, excluding error parameters.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>A dictionary of parameter names and their values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the response contains an error.</exception>
    public static Dictionary<string, string> GetAllParameterValues(this AutomationCommand response)
    {
        if (response.IsErrorResponse())
        {
            var errorParam = response.Parameters.FirstOrDefault(p =>
                p.Name.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("ErrorMessage", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Exception", StringComparison.OrdinalIgnoreCase));

            throw new InvalidOperationException(
                $"AutomationCommand '{response.Command}' returned an error: {errorParam?.Value ?? "Unknown error"}");
        }

        return response.Parameters
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .ToDictionary(p => p.Name, p => p.Value);
    }

    /// <summary>
    /// Extracts a boolean result from an <see cref="AutomationCommand"/> response.
    /// Uses the first available parameter value regardless of parameter name.
    /// <para>
    /// This is a workaround for an issue with <see cref="IGT.Utp.Framework.AutomationCommandExtensions.GetResult{T}()"/>
    /// where the standardized bool string has its first letter capitalized (e.g., "True", "False")
    /// and does not lend itself to be converted easily by the embedded JsonConverter in
    /// <see cref="IGT.Utp.Framework.AutomationCommandExtensions.ResolveResponseElement{T}(string)"/>.
    /// </para>
    /// </summary>
    /// <param name="response">
    /// The <see cref="AutomationCommand"/> response containing a boolean parameter.
    /// </param>
    /// <returns>
    /// The boolean value parsed from the first parameter. Returns true for "True" (case-insensitive)
    /// and false for "False" (case-insensitive).
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no valid parameter is found in the response, when the response contains an error,
    /// or when the parameter value cannot be parsed as a valid boolean string.
    /// </exception>
    public static bool GetBooleanResult(this AutomationCommand response)
    {
        var parameterValue = response.GetFirstParameterValue();

        if (!bool.TryParse(parameterValue, out var boolResult))
        {
            throw new InvalidOperationException(
                $"Parameter value '{parameterValue}' in the AutomationCommand '{response.Command}' response is not a valid boolean.");
        }

        return boolResult;
    }

    /// <summary>
    /// Parses the first parameter of the response as a JSON node.
    /// Uses the first available parameter value regardless of parameter name.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>The parsed JSON node.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no valid parameter is found, when the response contains an error,
    /// or when the parameter cannot be parsed as JSON.
    /// </exception>
    public static JsonNode GetJsonNodeResult(this AutomationCommand response)
    {
        var parameterValue = response.GetFirstParameterValue();

        var json = JsonNode.Parse(parameterValue);
        if (json is null)
        {
            throw new InvalidOperationException(
                $"Parameter value '{parameterValue}' in the AutomationCommand '{response.Command}' response is not valid JSON.");
        }

        return json;
    }

    /// <summary>
    /// Extracts a string result from an <see cref="AutomationCommand"/> response.
    /// Uses the first available parameter value regardless of parameter name.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>The value of the first non-error parameter.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the response contains an error or no valid parameters are found.
    /// </exception>
    public static string GetStringResult(this AutomationCommand response)
    {
        return response.GetFirstParameterValue();
    }

    /// <summary>
    /// Gets all non-empty parameter values from the response as a list of strings.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>A list of string values from all non-empty parameters.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the response contains an error or no valid string values are found.
    /// </exception>
    public static List<string> GetStringArrayResult(this AutomationCommand response)
    {
        if (response.IsErrorResponse())
        {
            var errorParam = response.Parameters.FirstOrDefault(p =>
                p.Name.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("ErrorMessage", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Exception", StringComparison.OrdinalIgnoreCase));

            throw new InvalidOperationException(
                $"AutomationCommand '{response.Command}' returned an error: {errorParam?.Value ?? "Unknown error"}");
        }

        var values = response.Parameters
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => p.Value)
            .ToList();

        if (values.Count == 0)
        {
            throw new InvalidOperationException(
                $"No valid string values found in the AutomationCommand '{response.Command}' response.");
        }

        return values;
    }

    /// <summary>
    /// Converts all parameters containing base64-encoded image data to an array of Image objects.
    /// Skips error parameters and invalid data.
    /// </summary>
    /// <param name="response">The automation command response.</param>
    /// <returns>An array of Image objects created from the base64 data.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the response contains an error or no valid images are found.
    /// </exception>
    public static Image[] GetImageArrayResult(this AutomationCommand response)
    {
        if (response.IsErrorResponse())
        {
            var errorParam = response.Parameters.FirstOrDefault(p =>
                p.Name.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("ErrorMessage", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Exception", StringComparison.OrdinalIgnoreCase));

            throw new InvalidOperationException(
                $"AutomationCommand '{response.Command}' returned an error: {errorParam?.Value ?? "Unknown error"}");
        }

        var images = new List<Image>();
        foreach (var param in response.Parameters)
        {
            if (string.IsNullOrWhiteSpace(param.Value) || param.Value.Length < 50)
            {
                continue;
            }

            try
            {
                var imageBytes = Convert.FromBase64String(param.Value);
                using var ms = new MemoryStream(imageBytes);
                var img = Image.FromStream(ms);
                images.Add(img);
            }
            catch
            {
                // Skip parameters that aren't valid base64 images
                continue;
            }
        }

        if (images.Count == 0)
        {
            throw new InvalidOperationException(
                $"No valid images found in the AutomationCommand '{response.Command}' response.");
        }

        return [.. images];
    }

    #endregion
}
