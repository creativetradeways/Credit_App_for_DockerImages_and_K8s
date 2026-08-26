using CREDIT.Integration.Core.UnitOfWork;
using Newtonsoft.Json;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using System.Net.Http;
using System.Text;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using System.Collections.Generic;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using System;
using Newtonsoft.Json.Serialization;
using System.Threading;
using MediatR;
using CREDIT.Integration.Core.Inegration;

namespace CREDIT.Integration.Infrastructure.Integration.Nafath
{
    public class NafathWebClient : INafathWebClient
    {
        public readonly IMediator _mediator;
        //private readonly IHttpClient httpClient;
        private readonly AppSettingsConfiguration settings;
        private readonly INafathHttp _nafathHttp;
        public NafathWebClient(
            IMediator mediator, 
            //IHttpClient httpClient,
            AppSettingsConfiguration appSettingsConfiguration,
            INafathHttp nafathHttp)
        {
            this._mediator = mediator;
            //this.httpClient = httpClient;
            this.settings = appSettingsConfiguration;
            _nafathHttp = nafathHttp;
        }
        public async Task<string> SendRequest(SendNafathRequestModel request, string requestId, CancellationToken token)
        {
            if (settings.NafathSettings.EnableIntegeration)
            {
                //string url = settings.NafathSettings.SendRequestUrl + requestId;
                string appId = settings.NafathSettings.APPID;
                string appKey = settings.NafathSettings.APPKEY;
            //    request.nationalId = "1000038552";//todo: remove this line before production

                //var headers = new Dictionary<string, string>()
                //{
                //    {"App-Id", appId} ,
                //    { "App-Key", appKey }
                //};
                var stringresponse = await _nafathHttp.SendRequest(request, requestId, appId, appKey);
                //var jsondmodel = JsonConvert.SerializeObject(request);
                //var data = new StringContent(jsondmodel, Encoding.UTF8, "application/json");
                //var response = await httpClient.PostAsync(token , url, data, null, null, null, headers);
                //var stringresponse = await response.Content.ReadAsStringAsync(token);
                return stringresponse.Content??"";
            }
            else
            {
                Random random = new Random();
                return JsonConvert.SerializeObject( new SendNafathResponseModel { Random = random.Next(100, 999).ToString(), TransId = "123456789" });

            }

        }
        public async Task<string> RetriveRequestStatus(RetriveRequestStatusRequestModel request, CancellationToken token)
        {
            if (settings.NafathSettings.EnableIntegeration)
            {
               // request.nationalId = "1000038552";// remove this before production
                string appId = settings.NafathSettings.APPID;
                string appKey = settings.NafathSettings.APPKEY;
                //var headers = new Dictionary<string, string>()
                //{
                //    {"App-Id", appId} ,
                //    { "App-Key", appKey }
                //};

                //var serializerSettings = new JsonSerializerSettings();
                //serializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                //var jsondmodel = JsonConvert.SerializeObject(request, serializerSettings);
                 
                //var data = new StringContent(jsondmodel, Encoding.UTF8, "application/json");
                //string url = settings.NafathSettings.RetriveRequestStatusUrl;
                var response = await _nafathHttp.RequestStatus(request, appId, appKey);
                //var response = await httpClient.PostAsync(token, url, data, null, null, null, headers);
                //var stringresponse = await response.Content.ReadAsStringAsync(token);
                return response.Content?? "";
            }
            else
            {
                return JsonConvert.SerializeObject( new RetriveRequestStatusResponseModel { Status = Core.Dto.Integeration.Nafath.Status.COMPLETED.ToString() });
            }
        }
    }
}

