//using System.Collections.Generic;
//using System.Net.Http;
//using System.Threading;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;

//namespace CREDIT.Integration.Core.Helpers
//{
//    public interface IHttpClient
//    {
//        Task<HttpResponseMessage> GetAsync( CancellationToken token ,string uri, string authorizationToken = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null);
//        Task<HttpResponseMessage> GetAsync(CancellationToken token, string uri, string authorizationToken = null, Dictionary<string, string> headers = null);


//        Task<string> GetStringAsync(CancellationToken token, string uri, bool returnResponseOnFailure = false, string authorizationToken = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null);

//        Task<HttpResponseMessage> PostAsync<T>(CancellationToken token, string uri, T item, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer", Dictionary<string, string> headers = null);

//        Task<HttpResponseMessage> DeleteAsync(CancellationToken token, string uri, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer");

//        Task<HttpResponseMessage> PutAsync<T>(CancellationToken token, string uri, T item, string authorizationToken = null, string requestId = null, string authorizationMethod = "Bearer");
//        string GetUser();
//        HttpContext GetCurrentContext();
//    }
//}
