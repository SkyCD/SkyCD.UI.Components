using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.UI.Components.VirtualFileDragDrop.Events;

public sealed record VirtualFileWriteRequest(
    IVirtualFileDragItem Item, Stream Stream, CancellationToken CancellationToken);

/// <summary>Return null to decline or return the task that writes the requested file.</summary>
public delegate Task? VirtualFileWriteRequestedHandler(VirtualFileWriteRequest request);
