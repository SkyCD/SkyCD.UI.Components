namespace SkyCD.UI.Components.VirtualFileDragDrop;

/// <summary>Identifies a file whose contents can be generated when it is dropped.</summary>
public interface IVirtualFileDragItem
{
    string Id { get; }
    string FileName { get; }
}
