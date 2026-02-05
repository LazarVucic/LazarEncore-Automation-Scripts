namespace Tests.Shared.Models.DTO;

/// <summary>
/// Abstract base class for all Matrix objects.
/// Provides common properties such as Type, Name, Attributes, and ConnectedObjects.
/// </summary>
public abstract class MatrixObject
{
    /// <summary>
    /// Gets the type of the Matrix object.
    /// </summary>
    public abstract string ObjectType { get; }

    /// <summary>
    /// Gets the name of the Matrix object.
    /// </summary>
    public required string ObjectName { get; init; }

    /// <summary>
    /// Gets the dictionary of attributes for the Matrix object.
    /// </summary>
    public IDictionary<string, string>? ObjectAttributes { get; init; }

    /// <summary>
    /// Gets the list of connected object names.
    /// </summary>
    public List<string>? ConnectedObjects { get; init; }
}