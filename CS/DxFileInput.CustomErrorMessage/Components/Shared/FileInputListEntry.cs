using DevExpress.Blazor;

namespace DxFileInput.CustomErrorMessage.Components.Shared;

public class FileInputListEntry(UploadFileInfo uploadInfo) {
    public UploadFileInfo UploadInfo { get; } = uploadInfo;

    public UploadState State { get; set; }
    public int Progress { get; set; }
    public string? ErrorMessage { get; set; }

    public void SetState(UploadState state, string? message) {
        State = state;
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
