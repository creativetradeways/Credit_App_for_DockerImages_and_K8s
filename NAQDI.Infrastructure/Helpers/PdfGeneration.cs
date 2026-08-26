using CREDIT.Core;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Threading;

namespace CREDIT.Infrastructure.Helpers
{
    public class PdfGeneration : IPdfGeneration
    {
        private readonly AppSettingsConfiguration _settings;
        private readonly IHttpClient _httpClient;

        public PdfGeneration(AppSettingsConfiguration settings, IHttpClient httpClient)
        {
            _settings = settings;
            _httpClient = httpClient;
        }
        public byte[] GenerateFileFromPolicyData(object data, string ReportType, CancellationToken token, out string ex)
        {
            ex = string.Empty;
            try
            {
                string dataJsonString = JsonConvert.SerializeObject(data);
                ReportGenerationModelDto reportGenerationModel = new ReportGenerationModelDto();
                reportGenerationModel.ReportType = ReportType;// "NQDIInvoice";
                reportGenerationModel.ReportDataAsJsonString = dataJsonString;

                string reportGenerationModelAsJson = JsonConvert.SerializeObject(reportGenerationModel);
                var httpContent = new StringContent(reportGenerationModelAsJson, Encoding.UTF8, "application/json");
                string url = _settings.AttachmentSettings.PdfGenerateUrl;// "https://localhost:7276/api/PolicyPdfGenerator/Post";
                HttpResponseMessage response = _httpClient.PostAsync(token, url, httpContent).GetAwaiter().GetResult();
                var pdfGeneratorResult = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<byte[]>(pdfGeneratorResult);
                }
                return null;
            }
            catch (Exception exp)
            {
                Serilog.Log.Error(exp.ToString());
                return null;
            }
        }

        public byte[] GenerateInvoiceFileFromPolicyData(object invoiceData, CancellationToken token, out string ex)
        {
            ex = string.Empty;
            try
            {
                string invoiceDataJsonString = JsonConvert.SerializeObject(invoiceData);
                ReportGenerationModelDto reportGenerationModel = new ReportGenerationModelDto();
                reportGenerationModel.ReportType = "NQDIInvoice";
                reportGenerationModel.ReportDataAsJsonString = invoiceDataJsonString;
                string reportGenerationModelAsJson = JsonConvert.SerializeObject(reportGenerationModel);
                var httpContent = new StringContent(reportGenerationModelAsJson, Encoding.UTF8, "application/json");
                string url = "https://localhost:7180/api/PolicyPdfGenerator/Post";
                HttpResponseMessage response = _httpClient.PostAsync(token, url, httpContent).GetAwaiter().GetResult();
                var pdfGeneratorResult = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<byte[]>(pdfGeneratorResult);
                }
                return null;
            }
            catch (Exception exp)
            {
                ex = exp.ToString();
                return null;
            }
        }
    }
}
