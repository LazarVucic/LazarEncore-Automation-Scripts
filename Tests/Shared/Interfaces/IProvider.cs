namespace Tests.Shared.Interfaces;

/// <summary>
/// Marker interface for provider classes that retrieve and expose game state and configuration data.
/// <para>
/// All provider classes that abstract data retrieval from the game should implement this
/// interface to provide a consistent abstraction layer for test automation.
/// </para>
/// </summary>
public interface IProvider
{
    // Intentionally empty - serves as a marker interface for DI registration
    // and to identify all provider classes in the codebase.
}
