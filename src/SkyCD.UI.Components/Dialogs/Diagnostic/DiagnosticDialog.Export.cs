using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace SkyCD.UI.Dialogs;

public sealed partial class DiagnosticDialog
{
    private static async Task<ReadOnlyMemory<byte>> CreateDetailsArchiveAsync(KeyValuePair<string, string>[] fields)
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            await using var entry = archive.CreateEntry("report.json").Open();
            await JsonSerializer.SerializeAsync(entry, fields.Select(field => new { Label = field.Key, field.Value }));
        }

        return buffer.ToArray();
    }

    private async Task SaveReportAsync(FilePickerSaveOptions pickerOptions,
        string savedText, string failedText)
    {
        SaveButton.IsEnabled = false;
        try
        {
            using (var file = await ModalStoragePicker.SaveFileAsync(this, pickerOptions))
            {
                if (file is null)
                {
                    return;
                }

                var report = await CreateDetailsArchiveAsync(reportFields.ToArray());
                await using var stream = await file.OpenWriteAsync();
                stream.SetLength(0);
                await stream.WriteAsync(report);
            }

            ShowFeedback(savedText);
        }
        catch (Exception)
        {
            ShowFeedback(failedText);
        }
        finally
        {
            SaveButton.IsEnabled = true;
        }
    }
}
