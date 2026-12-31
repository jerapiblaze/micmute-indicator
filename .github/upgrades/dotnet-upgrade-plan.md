# .NET 9 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 9 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 9 upgrade.
3. Upgrade `micmute-indicator.csproj` to .NET 9.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

None.

### Project upgrade details

#### `micmute-indicator.csproj` modifications

Project properties changes:
- Target framework should be changed from `net8.0-windows10.0.26100.0` to `net9.0-windows`.
