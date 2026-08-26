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
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using System;
using Newtonsoft.Json.Serialization;
using CREDIT.Integration.Core.Entities.Integeration;
using CREDIT.Integration.Core.Dto.Integeration.Providers;
using Newtonsoft.Json.Linq;
using System.Threading;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using CREDIT.Integration.Core.Inegration;

namespace CREDIT.Integration.Infrastructure.Integration.BlackList
{
    public class BlackListWebClient : IBlackListWebClient
    {

        //private readonly IHttpClient httpClient;
        private readonly IBlackListHttp _blackListHttp;
        private readonly AppSettingsConfiguration settings;
        public BlackListWebClient(
            //IHttpClient httpClient, 
            AppSettingsConfiguration appSettingsConfiguration, 
            IBlackListHttp blackListHttp)
        {
            //this.httpClient = httpClient;
            this.settings = appSettingsConfiguration;
            _blackListHttp = blackListHttp;
        }
        public async Task<string> SendRequest(BlackListRequestModel request, CancellationToken token)
        {
            //string url = settings.BlackListSettings.URL1;
            string appKey = settings.BlackListSettings.Apikey;
            //var headers = new Dictionary<string, string>()
            //    {
            //         {"authorization", "Bearer "+appKey}
            //    };
            //url = string.Format(url, request.ClientFullNameEn);//, request.BirthDate);
            //var response = await httpClient.GetAsync(token , url, null , null, headers);
            
            
        var response = await _blackListHttp.Search(request.ClientFullNameEn, "Bearer " + appKey, token);
          //  var response = await _blackListHttp.Search("Bearer " + appKey, token);

            //var stringresponse = await response.Content.ReadAsStringAsync();
            return response.Content;
        }
    }
}

