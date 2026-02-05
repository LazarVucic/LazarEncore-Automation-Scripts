namespace Tests.Shared.Interfaces;

/// <summary>
///     Marker interface for module facades that interact with UTP.
///     <para>
///         All facade classes that wrap UTP module commands should implement this
///         interface to provide a consistent abstraction layer for test automation.
///     </para>
/// </summary>
public interface IModuleFacade
{
    // Intentionally empty - serves as a marker interface for DI registration
    // and to identify all UTP module facades in the codebase.
}
