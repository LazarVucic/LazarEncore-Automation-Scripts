# Maintaining StatusDatabasePaths.cs

This guide explains how testers can maintain and update the constant paths in `StatusDatabasePaths.cs` to ensure they match the actual status items available in your game's StatusDatabase.

## Steps to Retrieve and Update StatusDatabase Paths

1. **Connect to the Game's UTP**
   - Go to: [https://acloud.myigt.com/utp/#](https://acloud.myigt.com/utp/#)

2. **Enter the Game's IP Address and Port**
   - Input the IP address and port number for your game instance.

3. **Press 'Connect'**
   - Wait for the connection to be established.

4. **Locate the StatusDatabase Module**
   - In the left panel, find and expand the `StatusDatabase` module.

5. **Select the `GetAvailableStatusItems` Command**

6. **Click 'Send Command'**
   - This will query the game for all available status item paths.

7. **Copy the Returned JSON String**
   - The response will be a JSON string containing all available status item paths for your game.

8. **Use AI to Generate the Update Plan**

   Reference both the JSON and the C# file and instruct the AI to:
   - Compare the JSON and the C# file.
   - Identify any missing, extra, or outdated paths in the C# file.
   - Generate a code update so that the C# file exactly matches the JSON structure and values.

9. **Apply Changes**
   - Review the AI’s proposed changes for accuracy and completeness.
   - Apply the updates to the C# file.

10. **Validate Changes**
      - Build your project to ensure there are no syntax errors.
      - Optionally, write or run unit tests to confirm that the updated paths are correct and used as expected.

## Example

If the JSON contains a new path like `.GameStatus.NewFeatureFlag`, add a new constant:

```csharp
public const string NewFeatureFlag = $"{Base}.NewFeatureFlag";
```

in the appropriate section of `StatusDatabasePaths.cs`.

---

**Tip:**
- Always keep `StatusDatabasePaths.cs` in sync with the game's actual status items to avoid runtime errors and ensure test reliability.
- If unsure about a path's purpose, consult with a developer or reference the game's documentation.
