using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut
{
    public class YakeenLoginResponseDTO
    {
        public string access_token { get; set; }
        public string issue_date { get; set; }
        public string issue_time { get; set; }
        public string duration { get; set; }
        public string expires_on { get; set; }
        public string token_type { get; set; }

    }

    public class YakeenBaseResponse<T> where T : class
    {
        public T Result { get; set; }
        public List<YakeenError> Errors;
    }
    public enum YakeenErrorCodeEnum
    {
        AUTH_001 = 1,
        AUTH_002 = 2,
        AUTH_003 = 3,
        AUTH_004 = 4,
        AUTH_005 = 5,
        AUTH_006 = 6,
        AUTH_007 = 7,
        AUTH_008 = 8,
        AUTH_009 = 9,
        AUTH_010 = 10,
        AUTH_011 = 11,
        PERM_001 = 12,
        PERM_002 = 13,
        PERM_00 = 14,
        PERM_004 = 15,
        PERM_005 = 16,
        PERM_006 = 17,
        RQST_011 = 18,
        RQST_014 = 19,
        RQST_015 = 20,
        RQST_016 = 21,
        RQST_101 = 22,
        RQST_102 = 23,
        RQST_103 = 24,
        SERV_001 = 25,
        SERV_002 = 26,
        SERV_003 = 27,
        SERV_004 = 28
    }

    public class YakeenError
    {
        public string Code { get; set; }
        public string Message { get; set; }

    }
}
