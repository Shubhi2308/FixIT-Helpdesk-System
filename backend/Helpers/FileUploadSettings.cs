namespace FixIt.Api.Helpers;

public class FileUploadSettings
{
    public const string SectionName = "FileUpload";

    public long MaxFileSizeBytes { get; set; } = 10_485_760;
    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".pdf", ".txt", ".zip"];
    public string UploadPath { get; set; } = "wwwroot/uploads";
}
