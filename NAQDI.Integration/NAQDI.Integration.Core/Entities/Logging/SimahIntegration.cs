using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(SimahIntegration), Schema = "Intg")]
    public class SimahIntegration : Log
    {
        public SimahIntegration() : base()
        {

        }
        public SimahIntegration(string Method
            , string QueryString
            , string Input
            , DateTime CreateDate
            , string CreateUser
            , string ServerIP
            , string Channel
            , string UserIP
            , string ServiceResponseTimeInSeconds
            , string ErrorCode
            , string ErrorDescription
            , string InnerException
            , string userAgent
            ) : base(Method
                , QueryString
                , Input
                , CreateDate
                , CreateUser
                , ServerIP
                , Channel
                , UserIP
                , ServiceResponseTimeInSeconds
                , ErrorCode
                , ErrorDescription
                , InnerException
                , userAgent)
        {
            //
        }
    }
    }
