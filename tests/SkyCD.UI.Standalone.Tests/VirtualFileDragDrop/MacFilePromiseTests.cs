using System;
using System.IO;
using System.Runtime.InteropServices;
using SkyCD.UI.Components.VirtualFileDragDrop.Platforms.MacOS;
using Xunit;
using static SkyCD.UI.Components.VirtualFileDragDrop.Platforms.MacOS.MacFilePromiseDrag;

namespace SkyCD.UI.Standalone.Tests.VirtualFileDragDrop;

public sealed class MacFilePromiseTests
{
    [Fact(SkipUnless = nameof(MacAvailable), Skip = "Requires Mac native drag and drop.")]
    public void FileCoordinatorSuppliesThePromiseDestination()
    {
        if (!OperatingSystem.IsMacOS())
        {
            return;
        }

        // The test runner doesn't start Avalonia, which normally loads Foundation.
        NativeLibrary.Load("/System/Library/Frameworks/Foundation.framework/Foundation");
        var directory = Directory.CreateTempSubdirectory("skycd-mac-promise-");
        var pool = Send(Class("NSAutoreleasePool"), Sel("new"));
        try
        {
            var destination = Path.Combine(directory.FullName, "promised.txt");
            var url = Send(Class("NSURL"), Sel("fileURLWithPath:"), MacFilePromiseDrag.Text(destination));
            var nativeError = MacFilePromiseCoordinator.Write(url, path => File.WriteAllText(path, "promised"), out var error);

            Assert.Null(error);
            Assert.Equal(IntPtr.Zero, nativeError);
            Assert.Equal("promised", File.ReadAllText(destination));
        }
        finally
        {
            Send(pool, Sel("drain"));
            directory.Delete(recursive: true);
        }
    }

    public static bool MacAvailable => OperatingSystem.IsMacOS();
}
