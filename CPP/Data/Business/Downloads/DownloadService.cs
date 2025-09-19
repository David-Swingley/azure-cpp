using Microsoft.Extensions.Options;

namespace CPP.Data.Business.Downloads
{
    public class DownloadServiceOptions
    {
        public static readonly string SectionKey = "Downloads";

        public string Path { get; set; }
    }

    public interface IDownloadService
    {
        DownloadServiceOptions DownloadConfig { get; }
    }

    public class DownloadService : IDownloadService
    {
        public DownloadServiceOptions DownloadConfig { get; }

        public DownloadService(IOptions<DownloadServiceOptions> options)
        {
            DownloadConfig = options.Value;
        }
    }
}
