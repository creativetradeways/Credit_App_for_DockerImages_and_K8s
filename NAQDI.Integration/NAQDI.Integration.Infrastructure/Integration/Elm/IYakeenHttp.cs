using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using Elasticsearch.Net;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Refit;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public interface IYakeenHttp
    {
        //[Get("/login?username=NAQDI_FIN_TRIAL_YAK&password=yM9y5F437BBXBj2zAMi4")]
        //    [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67")]        
        [Get("/login")]
            [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67","username:NAQDI_FIN_TRIAL_YAK", "password:OL2G3fp8BmqT688ZMADx")]        
        Task<ApiResponse<YakeenLoginResponseDTO>> YakeenLogin(CancellationToken token);


        //      [Get("/data?iqama={iqama}&birthDateG={birthDateG}")]        
        //          [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: fef00dd2-c6d0-421c-a75f-d89de4ffa62b")]
        //      Task<ApiResponse<YakeenSaudiOrNonSauidiByNinOutPutDTO>> NonSaudiByIqama(string iqama, string birthDateG, 
        //          [Header("Authorization")] string authorization, [Header("operator-id")] string operatorId);

        //      [Get("/data?nin={nin}&dateString={dateString}")]
        //      [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: b3806238-834b-4906-8d45-6e132dc6b15e")]
        //      Task<ApiResponse<YakeenSaudiOrNonSauidiByNinOutPutDTO>> SaudiByNin(string nin, string dateString,
        //          [Header("Authorization")] string authorization, [Header("operator-id")] string operatorId);

        //      [Get("/data?nin={nin}&dateString={dateString}")]
        //      [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: 3b0ce334-cd94-4e74-a224-9ae3fd56ad0f")]
        //      Task<ApiResponse<PersonNationalAddressInfoOutPutDTO>> SaudiAddressByNin(string nin, string dateString,
        //          [Header("Authorization")] string authorization, [Header("operator-id")] string operatorId);

        //      [Get("/data?iqama={nin}&birthDateG={dateString}")]
        //[Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: 83ee3d50-9c45-4caf-952a-bbf999eef10a")]
        //      Task<ApiResponse<PersonNationalAddressInfoOutPutDTO>> NonSaudiAddressByNin(string nin, string dateString,
        //          [Header("Authorization")] string authorization, [Header("operator-id")] string operatorId);


        [Get("/data?iqama={iqama}&birthDateG={birthDateG}")]
       // [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: fef00dd2-c6d0-421c-a75f-d89de4ffa62b")]
        Task<ApiResponse<YakeenSaudiOrNonSauidiByNinOutPutDTO>> NonSaudiByIqama(string iqama, string birthDateG,
          [Header("app-id")] string appid, [Header("app-key")] string appkey,
            [Header("usage-code")] string usagecode,
            [Header("service-identifier")] string serviceidentifier,
            [Header("Authorization")] string authorization,
            [Header("operator-id")] string operatorId
            );

        [Get("/data?nin={nin}&dateString={dateString}")]
      //  [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: b3806238-834b-4906-8d45-6e132dc6b15e")]
        Task<ApiResponse<YakeenSaudiOrNonSauidiByNinOutPutDTO>> SaudiByNin(string nin, string dateString,
            [Header("app-id")] string appid, [Header("app-key")] string appkey,
            [Header("usage-code")] string usagecode,
            [Header("service-identifier")] string serviceidentifier,
            [Header("Authorization")] string authorization,
            [Header("operator-id")] string operatorId);

        [Get("/data?nin={nin}&dateString={dateString}")]
     //   [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: 3b0ce334-cd94-4e74-a224-9ae3fd56ad0f")]
        Task<ApiResponse<PersonNationalAddressInfoOutPutDTO>> SaudiAddressByNin(string nin, string dateString,
           [Header("app-id")] string appid, [Header("app-key")] string appkey,
            [Header("usage-code")] string usagecode,
            [Header("service-identifier")] string serviceidentifier,
            [Header("Authorization")] string authorization,
            [Header("operator-id")] string operatorId);

        [Get("/data?iqama={nin}&birthDateG={dateString}")]
       // [Headers("app-id: 6a8020cb", "app-key: 4a5cf5aa0d113fbbe560ec714a043e67", "usage-code: USC60004", "service-identifier: 83ee3d50-9c45-4caf-952a-bbf999eef10a")]
        Task<ApiResponse<PersonNationalAddressInfoOutPutDTO>> NonSaudiAddressByNin(string nin, string dateString,
            [Header("app-id")] string appid, 
            [Header("app-key")] string appkey,
            [Header("service-identifier")] string serviceidentifier,
            [Header("usage-code")] string usagecode,
            [Header("operator-id")] string operatorId,
            [Header("Authorization")] string authorization 
         

 );
    }
}
