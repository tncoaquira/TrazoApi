using Microsoft.Extensions.Options;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using TrazoApi.Core.Services.Interfaces;
using TrazoApi.Core.Settings;

namespace TrazoApi.Core.Services
{
  public class CloudinaryService : ICloudinaryService
  {
    private readonly IOptions<CloudinarySetting> _cloudinaryConfig;
    private Cloudinary _cloudinary;

    public CloudinaryService(IOptions<CloudinarySetting> cloudinaryConfig)
    {
      _cloudinaryConfig = cloudinaryConfig;
      Account acc = new Account(
        _cloudinaryConfig.Value.CloudName,
        _cloudinaryConfig.Value.ApiKey,
        _cloudinaryConfig.Value.ApiSecret
      );

      _cloudinary = new Cloudinary(acc);
    }

    public string? UploadFile(IFormFile setFile, string route, string folder)
    {
      var uploadResult = new RawUploadResult();

      var file = setFile;

      if (file.Length > 8000000)
      {
        return null;
      }

      using (var stream = file.OpenReadStream())
      {
        var uploadParams = new RawUploadParams()
        {
          File = new FileDescription((file.FileName), stream),
          Folder = folder,
          PublicId = route,
        };
        uploadResult = _cloudinary.Upload(uploadParams);
      }

      var Url = uploadResult.SecureUrl.ToString();

      return Url;
    }

    public string PublicByFile(string pathFile, string name, string folder)
    {
      string uploadFile = "";

      using (var stream = File.OpenRead(pathFile))
      {
        var file = new FormFile(stream, 0, stream.Length, "defaultName", pathFile);
        var route = $"Report_" + name;
        uploadFile = UploadFile(file, route, folder) ?? string.Empty;
      }

      return uploadFile;
    }
  }
}