using System.IO;
using System.Windows;

namespace Password_Manager.core;

public class ClipboardUtility
{
    private readonly int _durationInSeconds = 15;
    public ClipboardUtility()
    {}

    public ClipboardUtility(int durationInSeconds)
    {
        _durationInSeconds = durationInSeconds;
    }
    /**
     * For copying record data other than passwords
     */
    public async Task CopyStandard(string data)
    {
        Clipboard.SetData(DataFormats.Text, data);
        await Task.Delay(TimeSpan.FromSeconds(_durationInSeconds * 2));
        Clipboard.Clear();
    }

    /**
     * For copying passwords
     */
    public async Task CopySecure(byte[] password)
    {
        string passwordStr = Utils.ByteArrayToString(password);
        if (string.IsNullOrEmpty(passwordStr))
            return;

        const string excludeMonitorFormat = "ExcludeClipboardContentFromMonitorProcessing";
        const string canIncludeHistoryFormat = "CanIncludeInClipboardHistory";
        const string canUploadCloudFormat = "CanUploadToCloudClipboard";

        // 1. Register the custom Windows clipboard formats
        DataFormats.GetDataFormat(excludeMonitorFormat);
        DataFormats.GetDataFormat(canIncludeHistoryFormat);
        DataFormats.GetDataFormat(canUploadCloudFormat);

        // 2. Create the WPF DataObject with your actual payload
        var dataObject = new DataObject();
        dataObject.SetData(DataFormats.UnicodeText, passwordStr);

        // 3. Attach the privacy flags using raw MemoryStreams (avoids .NET serialization wrappers)
        // Presence of this format (0-byte stream) blocks clipboard listeners/monitors
        dataObject.SetData(excludeMonitorFormat, new MemoryStream([]), autoConvert: false);

        // Optional but recommended for WPF: explicitly block Win+V History & Cloud Sync (DWORD = 0)
        byte[] dwordZero = BitConverter.GetBytes(0);
        dataObject.SetData(canIncludeHistoryFormat, new MemoryStream(dwordZero), autoConvert: false);
        dataObject.SetData(canUploadCloudFormat, new MemoryStream(dwordZero), autoConvert: false);

        // 4. Set the clipboard (copy: false prevents persistence after app shutdown)
        Clipboard.SetDataObject(dataObject, copy: false);
        
        await Task.Delay(TimeSpan.FromSeconds(_durationInSeconds));
        Clipboard.Clear();
    }
}