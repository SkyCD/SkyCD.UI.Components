using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.UI.Components.VirtualFileDragDrop;
using Xunit;
using DragComponent = SkyCD.UI.Components.VirtualFileDragDrop.VirtualFileDragDrop;

namespace SkyCD.UI.Standalone.Tests.VirtualFileDragDrop;

public sealed class VirtualFileDragDropTests
{
    [Fact]
    public async Task DispatchStopsAtFirstSubscriberThatAccepts()
    {
        var component = new DragComponent();
        var item = new DragItem();
        using var stream = new MemoryStream();
        component.WriteRequested += _ => null;
        component.WriteRequested += request =>
        {
            Assert.Same(item, request.Item);
            return request.Stream.WriteAsync(new byte[] { 42 }).AsTask();
        };
        component.WriteRequested += _ => throw new InvalidOperationException("The write was already accepted.");

        await component.DispatchWriteAsync(new(item, stream, CancellationToken.None));

        Assert.Equal(new byte[] { 42 }, stream.ToArray());
    }

    [Fact]
    public async Task FailedWriterDoesNotFallThrough()
    {
        var component = new DragComponent();
        using var stream = new MemoryStream();
        var failure = new IOException("Write failed.");
        component.WriteRequested += _ => Task.FromException(failure);
        component.WriteRequested += _ => Task.CompletedTask;

        var actual = await Assert.ThrowsAsync<IOException>(() =>
            component.DispatchWriteAsync(new(new DragItem(), stream, CancellationToken.None)));

        Assert.Same(failure, actual);
    }

    private sealed class DragItem : IVirtualFileDragItem
    {
        public string Id => "item";
        public string FileName => "item.txt";
    }
}
