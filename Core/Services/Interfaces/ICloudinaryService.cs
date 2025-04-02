namespace TrazoApi.Core.Services.Interfaces
{
  public interface ICloudinaryService
  {
    string? UploadFile(IFormFile  setFile, string route, string folder);
    string PublicByFile(string pathFile, string name, string folder);
  }
}