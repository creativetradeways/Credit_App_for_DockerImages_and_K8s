//using Microsoft.AspNetCore.Http;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Http.Headers;
//using System.Net.Http;
//using System.Net;
//using System.Text;
//using System.Threading.Tasks;
//using CREDIT.Integration.Core.Helpers;
//using System.Threading;
//using System.Text.Json;

//namespace CREDIT.Integration.Infrastructure.Helpers
//{
//    public class HttpClient : IHttpClient
//    {

//        //private System.Net.Http.HttpClient client;
//        private readonly HttpContextAccessor httpContextAccessor;
//        private readonly IHttpClientFactory _httpClientFactory;
//        private readonly JsonSerializerOptions _options;

//        public HttpClient(IHttpClientFactory httpClientFactory)
//        {
//            //client = new System.Net.Http.HttpClient();
//            httpContextAccessor = new HttpContextAccessor();
//            _httpClientFactory = httpClientFactory;
//            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
//        }


//        public string GetUser()
//        {
//            return httpContextAccessor.HttpContext.User?.Claims?.FirstOrDefault(x => x.Type == "UserId")?.Value;
//        }

//        public async Task<string> GetStringAsync(CancellationToken token, string uri, bool returnResponseOnFailure = false, string authorizationToken = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null)
//        {
//            var requestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

//            SetAuthorizationHeader(token, requestMessage);

//            if (authorizationToken != null)
//            {
//                requestMessage.Headers.Authorization = new AuthenticationHeaderValue(authorizationMethod, authorizationToken);
//            }

//            if (headers != null)
//            {
//                AddHeadersToRequest(token, requestMessage, headers);
//            }

//            var client = _httpClientFactory.CreateClient();
//            var response = await client.SendAsync(requestMessage, token).ConfigureAwait(false);

//            if (!response.IsSuccessStatusCode)
//            {
//                var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
//                if (returnResponseOnFailure)
//                {
//                    throw new HttpRequestException(responseString);
//                }
//                return null;
//            }

//            return await response.Content.ReadAsStringAsync();
//        }

//        public Task<HttpResponseMessage> GetAsync(CancellationToken token, string uri, string authorizationToken = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null)
//        {
//            var requestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
//            SetAuthorizationHeader(token, requestMessage);
//            if (authorizationToken != null)
//            {
//                requestMessage.Headers.Authorization = new AuthenticationHeaderValue(authorizationMethod, authorizationToken);
//            }
//            if (headers != null)
//            {
//                AddHeadersToRequest(token, requestMessage, headers);
//            }

//            var client = _httpClientFactory.CreateClient();
//            return client.SendAsync(requestMessage, token);
//        }

//        public async Task<HttpResponseMessage> GetAsync(CancellationToken token, string uri, string authorizationToken = null, Dictionary<string, string> headers = null)
//        {
//            var requestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
//            //SetAuthorizationHeader(requestMessage);
//            //if (authorizationToken != null)
//            //{
//            //    requestMessage.Headers.Authorization = new AuthenticationHeaderValue( authorizationToken);
//            //}
//            if (headers != null)
//            {
//                AddHeadersToRequest(token, requestMessage, headers);
//            }

//            var client = _httpClientFactory.CreateClient();
//            return await client.SendAsync(requestMessage, token);
//        }

//        private async Task<HttpResponseMessage> DoPostPutAsync<T>(CancellationToken token, HttpMethod method, string uri, T item, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null)
//        {
//            if (method != HttpMethod.Post && method != HttpMethod.Put)
//            {
//                throw new ArgumentException("Value must be either post or put.", nameof(method));
//            }

//            // a new StringContent must be created for each retry
//            // as it is disposed after each call

//            var requestMessage = new HttpRequestMessage(method, uri);

//            SetAuthorizationHeader(token, requestMessage);
//            if (item is HttpContent)
//            {
//                requestMessage.Content = item as HttpContent;
//            }
//            else
//            {
//                requestMessage.Content = new StringContent(JsonConvert.SerializeObject(item), Encoding.UTF8, "application/json");
//            }



//            if (authorizationToken != null)
//            {
//                requestMessage.Headers.Authorization = new AuthenticationHeaderValue(authorizationMethod, authorizationToken);
//            }

//            if (headers != null)
//            {
//                AddHeadersToRequest(token, requestMessage, headers);
//            }

//            if (requestId != null)
//            {
//                requestMessage.Headers.Add("x-requestid", requestId);
//            }

//            var client = _httpClientFactory.CreateClient();
//            var response = await client.SendAsync(requestMessage, token).ConfigureAwait(false);

//            // raise exception if HttpResponseCode 500
//            // needed for circuit breaker to track fails

//            if (response.StatusCode == HttpStatusCode.InternalServerError)
//            {
//                throw new HttpRequestException(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
//            }

//            return response;
//        }


//        public async Task<HttpResponseMessage> PostAsync<T>(CancellationToken token, string uri, T item, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null)
//        {
//            return await DoPostPutAsync(token, HttpMethod.Post, uri, item, authorizationToken, requestId, authorizationMethod, headers).ConfigureAwait(false);
//        }

//        public async Task<HttpResponseMessage> PutAsync<T>(CancellationToken token, string uri, T item, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer")
//        {
//            return await DoPostPutAsync(token, HttpMethod.Put, uri, item, authorizationToken, requestId, authorizationMethod);
//        }
//        public async Task<HttpResponseMessage> DeleteAsync(CancellationToken token, string uri, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer")
//        {
//            var requestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

//            SetAuthorizationHeader(token, requestMessage);

//            if (authorizationToken != null)
//            {
//                requestMessage.Headers.Authorization = new AuthenticationHeaderValue(authorizationMethod, authorizationToken);
//            }

//            if (requestId != null)
//            {
//                requestMessage.Headers.Add("x-requestid", requestId);
//            }

//            var client = _httpClientFactory.CreateClient();
//            return await client.SendAsync(requestMessage, token).ConfigureAwait(false);
//        }

//        private void SetAuthorizationHeader(CancellationToken token, HttpRequestMessage requestMessage)
//        {
//            var authorizationHeader = httpContextAccessor.HttpContext?.Request?.Headers["Authorization"];
//            if (!string.IsNullOrEmpty(authorizationHeader))
//            {
//                requestMessage.Headers.Add("Authorization", new List<string>() { authorizationHeader });
//            }
//        }

//        private void AddHeadersToRequest(CancellationToken token, HttpRequestMessage requestMessage, Dictionary<string, string> headers)
//        {
//            if (headers != null && headers.Count > 0)
//            {
//                foreach (var item in headers)
//                {
//                    if (requestMessage.Headers.Contains(item.Key))
//                        requestMessage.Headers.Remove(item.Key);

//                    requestMessage.Headers.Add(item.Key, item.Value);
//                }
//            }
//        }

//        public HttpContext GetCurrentContext()
//        {
//            return httpContextAccessor.HttpContext;
//        }
//    }
//}
