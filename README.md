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

## Configure a File Input Component

See [Index.razor](./CS/DxFileInput.CustomErrorMessage/Components/Pages/Index.razor).

The main application page displays three components:

* A **Simulate Error** button used to toggle simulation of a custom upload error.
* A [DxFileInput](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput) component:
   * The [ShowFileList](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.ShowFileList) property is set to `false` to hide the built-in file list.
   * The [SelectedFilesChanged](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.SelectedFilesChanged) event is handled to display a custom file list.
   * The [FilesUploading](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.FilesUploading) event is handled. The handler calls the **ProcessFile** method to simulate file upload, catch custom exceptions, and display exception messages.
* A custom **FileInputList** component that displays selected files.

```Razor
<DxButton Click="() => SimulateError = !SimulateError"
          CssClass="w-100"
          Text="@($"Simulate Error: {SimulateError}")"/>

<DxFileInput @ref="FileInput"
             AllowMultiFileUpload="true"
             FilesUploading="OnFilesUploading"
             MaxFileCount="MaxFileCount"
             MaxFileSize="MaxFileSize"
             SelectButtonText="Choose files"
             SelectedFilesChanged="OnSelectedFilesChanged"
             ShowFileList="false"
             UploadMode="UploadMode.OnButtonClick"/>

<FileInputList Entries="Entries" FileInput="FileInput"/>
```

> [!IMPORTANT]
> File Input built-in validation is designed to improve usability and only runs in the browser. A threat actor can bypass validation and send malicious data to the server. To minimize security related threats or risks, you must validate file data on the server within a [FilesUploading](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput.FilesUploading) event handler. Refer to the following section for additional information: [Validate files](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput#validate-files).

## Create a Custom File List Component

See [FileInputList.razor](./CS/DxFileInput.CustomErrorMessage/Components/Shared/FileInputList.razor).

The **FileInputList** component replaces the built-in file list. It displays file names, upload states, state-specific buttons (Upload, Reload, Cancel, Remove), and custom exception messages.

```cs
<div class="custom-upload-container" aria-live="polite">
    @foreach (FileInputListEntry entry in Entries) {
        // Your markup to display files in a file list
    }
</div>

@code {
    [Parameter]
    public IEnumerable<FileInputListEntry> Entries { get; set; } = Enumerable.Empty<FileInputListEntry>();
    // ...
}
```

The component uses [FileInputListEntry.cs](./CS/DxFileInput.CustomErrorMessage/Components/Shared/FileInputListEntry.cs) to store information about each file, including its upload state and error message.

```cs
public class FileInputListEntry(UploadFileInfo uploadInfo) {
    public UploadFileInfo UploadInfo { get; } = uploadInfo;

    public UploadState State { get; set; }
    public int Progress { get; set; }
    public string? ErrorMessage { get; set; }
    // ...
}
```

## Documentation

- [Blazor File Input](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxFileInput)

<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=blazor-file-input-customize-file-list-display-errors&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=blazor-file-input-customize-file-list-display-errors&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
