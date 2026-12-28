using DevExpress.Blazor;

namespace DxFileInput.CustomErrorMessage.Components.Shared;

public class FileInputListEntry {
    public required UploadFileInfo UploadInfo { get; init; }
    public IFileInputSelectedFile? SelectedFile { get; set; }

    public string Name => UploadInfo.Name;
    public string Guid => UploadInfo.Guid;
    public long Size => (long)UploadInfo.Size;

    public int BytesRead { get; set; }
    public string? ErrorMessage { get; set; }
    public byte[]? Data { get; set; }

    public UploadState State { get; set; }

    public void SetInvalid(string message) {
        State = UploadState.Invalid;
        ErrorMessage = message;
    }

    public void SetError(string message) {
        State = UploadState.Error;
        ErrorMessage = message;
    }
}

public enum UploadState {
    NotStarted,
    Invalid,
    InProgress,
    Success,
    Error
}

public class UserVisibleException(string message) : Exception(message);
