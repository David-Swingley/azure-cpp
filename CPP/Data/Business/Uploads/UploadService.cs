using Microsoft.Extensions.Options;

namespace CPP.Data.Business.Uploads
{
    public class UploadServiceOptions
    {
        public static readonly string SectionKey = "Uploads";

        public string Path { get; set; }
    }

    public interface IUploadService
    {
        UploadServiceOptions UploadConfig { get; }
    }

    public class UploadService : IUploadService
    {
        public UploadServiceOptions UploadConfig { get; }

        public UploadService(IOptions<UploadServiceOptions> options)
        {
            UploadConfig = options.Value;
        }
    }
}
