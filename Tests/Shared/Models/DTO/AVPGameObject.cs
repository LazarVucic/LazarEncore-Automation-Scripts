namespace Tests.Shared.Models.DTO;

/// <summary>
/// Represents an AVP Game object in Matrix.
/// </summary>
public class AVPGameObject : MatrixObject
{
    /// <summary>
    /// The Matrix object type name for AVPGAME objects.
    /// </summary>
    public const string Type = "AVPGAME";

    /// <summary>
    /// Gets the type of the Matrix object. Always returns "AVPGAME".
    /// </summary>
    public override string ObjectType => Type;
}
