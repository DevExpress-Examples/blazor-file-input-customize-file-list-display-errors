<!-- default badges list -->
![](https://img.shields.io/endpoint?url=https://codecentral.devexpress.com/api/v1/VersionRange/1161595219/26.2.2%2B)
[![](https://img.shields.io/badge/Open_in_DevExpress_Support_Center-FF7200?style=flat-square&logo=DevExpress&logoColor=white)](https://supportcenter.devexpress.com/ticket/details/T1329493)
[![](https://img.shields.io/badge/📖_How_to_use_DevExpress_Examples-e9f6fc?style=flat-square)](https://docs.devexpress.com/GeneralInformation/403183)
[![](https://img.shields.io/badge/💬_Leave_Feedback-feecdd?style=flat-square)](#does-this-example-address-your-development-requirementsobjectives)
<!-- default badges end -->

# Blazor File Input — Customize File List and Display Custom Error Messages

This example customizes the [DevExpress Blazor File Input](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput) component as follows:

* Implements a custom file list UI to replace the built-in file list.
* Adds custom file processing: displays upload state and corresponding buttons, and upload errors with custom messages.

![Custom file list](file-input-list.png)

> [!WARNING]
> This example demonstrates UI customization only. It is not production-ready and does not implement all the security measures a file upload requires. Before you use this code in your application, review it and secure it for your own requirements. In particular:
>
> * **Validate on the server.** The browser checks `MaxFileSize`, `MaxFileCount`, and file types, but a user can bypass those checks. The file size the browser reports can also be faked. Repeat every check on the server.
> * **Limit server memory.** This example reads each file into a memory buffer sized from the size the browser reports. In your application, stream file content in small chunks to storage instead of buffering whole files. Limit how many files are processed at the same time, and do not keep file content in component state.
> * **Do not show raw exception messages.** This example displays `Exception.Message` so you can see the custom error. In your application, log exception details on the server and show users a generic message.
> * **Validate file content.** Check file names, extensions, and content before you store or process files. Store uploaded files outside the web root and require authentication for uploads.
>
> For more information, see [File uploads in ASP.NET Core Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/file-uploads) and the [OWASP File Upload Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html).

## Configure a File Input Component

See [Index.razor](./CS/DxFileInput.CustomErrorMessage/Components/Pages/Index.razor).

The main application page displays two components:

* A **Simulate Error** button used to toggle simulation of a custom upload error.
* A [DxFileInput](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput) component:
   * The [ShowFileList](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.ShowFileList) property is set to `false` to hide the built-in file list.
   * The [SelectedFilesChanged](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.SelectedFilesChanged) event is handled to display a custom file list.
   * The [MaxFileSize](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.MaxFileSize) and [MaxFileCount](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.MaxFileCount) properties limit file size and the number of files. The component checks these limits in the browser only, so the code checks them on the server as well.
   * The [FilesUploading](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.FilesUploading) event is handled. The handler calls the **ProcessFile** method to simulate file upload, catch custom exceptions, and display exception messages.

```Razor
<DxButton Click="() => SimulateError = !SimulateError">
    Simulate Error: @SimulateError
</DxButton>

<DxFileInput @ref="FileInput"
             AllowMultiFileUpload="true"
             UploadMode="UploadMode.OnButtonClick"
             ShowFileList="false"
             SelectedFilesChanged="OnSelectedFilesChanged"
             FilesUploading="OnFilesUploading"
             SelectButtonText="Choose files"
             CssClass="flex-column"
             MaxFileSize="@MaxFileSize"
             MaxFileCount="@MaxFileCount">
    <CascadingValue Value="FileInput" Name="FileInput">
        <FileInputList Entries="entries" />
    </CascadingValue>
</DxFileInput>

@code {
    const int MaxFileSize = 10_000_000;
    const int MaxFileCount = 10;

    async Task OnFilesUploading(FilesUploadingEventArgs args) {
        // MaxFileCount is validated in the browser only, so enforce it on the server too.
        if (args.Files.Count > MaxFileCount)
            throw new InvalidOperationException("Too many files.");
        // ...
    }

    async Task ProcessFile(FileInputListEntry entry) {
        try {
            var file = entry.SelectedFile;
            if(file.Size > MaxFileSize) {
                throw new Exception("Error: File is too big");
            }
            // ...
        }
        // ...
    }
}
```

## Create a Custom File List Component

See [FileInputList.razor](./CS/DxFileInput.CustomErrorMessage/Components/Shared/FileInputList.razor).

The **FileInputList** component replaces the built-in file list. It displays file names, upload states, state-specific buttons (Upload, Reload, Cancel, Remove), and custom exception messages.

```Razor
<div class="custom-upload-container">
    <div class="custom-upload-file-list-view" aria-live="polite">
        @foreach (var entry in Entries) {
            // Your markup to display files in a file list
        }
    </div>
</div>

@code {
    [Parameter]
    public IEnumerable<FileInputListEntry> Entries { get; set; } = Enumerable.Empty<FileInputListEntry>();
    // ...
}
```

The component uses [FileInputListEntry.cs](./CS/DxFileInput.CustomErrorMessage/Components/Shared/FileInputListEntry.cs) to store information about each file, including its upload state and error message.

```cs
public class FileInputListEntry {
    public required UploadFileInfo UploadInfo { get; init; }
    public IFileInputSelectedFile? SelectedFile { get; set; }

    public string Name => UploadInfo.Name;
    public string Guid => UploadInfo.Guid;
    public int Size => (int)UploadInfo.Size;

    public int BytesRead { get; set; }
    public string? ErrorMessage { get; set; }

    public UploadState State() => (
        SelectedFile is null ? UploadState.NotStarted :
        !String.IsNullOrEmpty(ErrorMessage) ? UploadState.Error :
        BytesRead < Size ? UploadState.InProgress :
        UploadState.Success
    );
}
```

## Documentation

- [Blazor File Input](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput)

<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=blazor-file-input-customize-file-list-display-errors&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=blazor-file-input-customize-file-list-display-errors&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
