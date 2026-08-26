using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Integration.BlackList
{
    public interface IBlackListHttp
    {
        //[Get("/search/?min_score=0.9&data_source=SDN&name={fullName}&entity_type=Individual&country_residence=")]        
        // [Get("/?min_score=0.9&data_source=SDN&name={fullName}&entity_type=Individual&country_residence=SA")]        

        [Headers("Accept: application/json; version=2.2")]

        [Get("/?min_score=0.9&data_source=SDN&name={fullName}&entity_type=Individual&country=SA")]        
     //  [Get("/?min_score=0.88&data_source=FSL&name={fullName}&entity_type=Individual&country=US")]        
    
       Task<ApiResponse<string>> Search(string fullName, [Header("authorization")] string authorization, CancellationToken token);        
       // Task<ApiResponse<string>> Search([Header("authorization")] string authorization, CancellationToken token);        
    }
}
