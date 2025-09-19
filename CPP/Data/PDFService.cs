using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mail;

using Microsoft.Extensions.Options;
using System.IO;
using jsreport.Client;
using System.Net;

namespace CPP.Data {
    public interface IPDFService {
        Task<byte[]> GenerateInvoice(string pathToTemplate, string data);
        PDFServiceOptions PDFConfig { get; }
    }
    public class PDFServiceOptions {
        public string TempFolder { get; set; }
        public string ServiceURL { get; set; }

    }

    internal class PDFService : IPDFService {
        private PDFServiceOptions _pdfConfig;
        public PDFServiceOptions PDFConfig {
            get { return _pdfConfig; }
        }

        public PDFService(IOptions<PDFServiceOptions> options) {
            _pdfConfig = options.Value;
        }

        public async Task<byte[]> GenerateInvoice(string pathToTemplate, string data) {
            var rs = new ReportingService(_pdfConfig.ServiceURL) {
                HttpClientTimeout = TimeSpan.FromMinutes(5)
            };

            var report = await rs.RenderByNameAsync(pathToTemplate, data);

            using var memoryStream = new MemoryStream();
            report.Content.CopyTo(memoryStream);

            return memoryStream.ToArray();
        }
    }
}
