# StatusBar

A window footer that shows status text, secondary text, a progress bar, an MCP connection indicator and a network
indicator on one line.

Namespace: `SkyCD.UI.Controls.StatusBar`

![StatusBar](images/status-bar.png)

## API

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `StatusText` | `string?` | Primary status message, for example the current operation. |
| `SecondaryStatusText` | `string?` | Secondary message such as an item counter. |
| `ProgressText` | `string?` | Label shown beside the progress bar, such as `24%`. |
| `IsProgressVisible` | `bool` | Shows or hides the progress section. |
| `ProgressValue` | `double` | Current progress value. |
| `ProgressMin` | `double` | Minimum progress value. |
| `ProgressMax` | `double` | Maximum progress value. |
| `IsMcpStatusVisible` | `bool` | Shows or hides the MCP status dot. Default is `true`. |
| `McpStatusColor` | `string?` | Color of the MCP status dot. Default is `#9CA3AF`. |
| `McpStatusTooltip` | `string?` | Tooltip for the MCP status dot. |
| `IsNetworkOnline` | `bool` | Selects the online or offline network indicator. |
| `NetworkStatusDescription` | `string?` | Text or accessible description for the network state. |

## Usage

```xml
<status:StatusBar
    Grid.Row="1"
    StatusText="{Binding StatusMessage}"
    SecondaryStatusText="{Binding ItemCounter}"
    IsProgressVisible="{Binding IsBusy}"
    ProgressValue="{Binding ProgressValue}"
    ProgressText="{Binding ProgressLabel}"
    IsMcpStatusVisible="True"
    McpStatusColor="#9CA3AF"
    McpStatusTooltip="MCP server connected"
    IsNetworkOnline="True"
    NetworkStatusDescription="Online" />
```

```csharp
using SkyCD.UI.Controls.StatusBar;

var statusBar = new StatusBar
{
    StatusText = "Importing catalog...",
    SecondaryStatusText = "3 of 5",
    ProgressText = "24%",
    ProgressValue = 24,
    IsProgressVisible = true,
    IsMcpStatusVisible = true,
    McpStatusColor = "#16A34A",
    McpStatusTooltip = "MCP server connected",
    IsNetworkOnline = true,
    NetworkStatusDescription = "Online"
};
```

## Progress

Turn on `IsProgressVisible` while work is running and update `ProgressValue` and `ProgressText` together. `ProgressMin`
and `ProgressMax` define the range. Hide the section again when the operation finishes and move the outcome into
`StatusText`.

## Connection indicators

The MCP dot uses `McpStatusColor` and `McpStatusTooltip`, so a host can move it from grey to green or amber as a server
connects. The network indicator follows `IsNetworkOnline`; supply a matching `NetworkStatusDescription` for
localization and assistive technology.
