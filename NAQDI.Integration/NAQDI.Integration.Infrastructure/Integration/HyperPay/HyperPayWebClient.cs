using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;

using Org.BouncyCastle.Asn1.Ocsp;
using System.Globalization;
using System.Text.Json;



namespace CREDIT.Integration.Infrastructure.Integration.HyperPay
{

    public class HyperPayWebClient : IHyperPayWebClient
    {
        public readonly IMediator _mediator;
        private readonly IUnitOfWork unitOfWork;
        private readonly AppSettingsConfiguration settings;
        private readonly IUtilities _utilities;
        private readonly IHyperPayHttp _hyperPayHttp;
        private readonly GlobalInfo _globalInfo;

        public HyperPayWebClient(IMediator mediator,
            AppSettingsConfiguration settings,
            IUnitOfWork unitOfWork,
            IUtilities utilities,
            IHyperPayHttp hyperPayHttp,
            GlobalInfo globalInfo)
        {
            this._mediator = mediator;
            this.settings = settings;
            this.unitOfWork = unitOfWork;
            _utilities = utilities;
            _hyperPayHttp = hyperPayHttp;
            _globalInfo = globalInfo;
        }
        private HyperPayIntegration CreateHyperPayLog(string MethodName)
        {
            var log = new HyperPayIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                CreateDate = DateTime.Now,
                Method = MethodName,
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = _globalInfo.UserId,
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }
        public async Task<HyperPayCheckoutResponse> CreateCheckout(HyperPayCheckoutInPut hyperPayRequest, CancellationToken token)
        {
            HyperPayIntegration log = CreateHyperPayLog("CreateCheckout");

            log.Request = JsonSerializer.Serialize(hyperPayRequest);

            var requestData = new Dictionary<string, string>
        {
            { "entityId",hyperPayRequest.EntityId },
          //  { "entityId","8ac7a4c79c9f5bf3019ca83d8fe9031a" },
            { "amount", decimal.Parse(hyperPayRequest.Amount, System.Globalization.CultureInfo.InvariantCulture)
                               .ToString("F2", System.Globalization.CultureInfo.InvariantCulture)},
            { "currency", "SAR" },
            { "paymentType", "DB" },
            //commented As per hyperpay request//
           // { "customParameters[payout]", hyperPayRequest.PayOutJSON },
          
             //Commented for Production Environment//   
         //  { "testMode", "EXTERNAL" },

           { "customParameters[3DS2_enrolled]", "true" },
           { "customParameters[3DS2_flow]", "challenge" },

           { "customer.email", hyperPayRequest.Email},
           { "billing.street1", hyperPayRequest.BillingStreet1 },
           { "billing.city", hyperPayRequest.BillingCity },
           { "billing.state", hyperPayRequest.BillingState },
           { "billing.country", hyperPayRequest.BillingCountry },
           { "billing.postcode", hyperPayRequest.BillingPostCode },
           
           //Making Test for Apple Pay as per hyperpay request//
           { "customer.givenName", hyperPayRequest.CustomerGivenName },
           { "customer.surname", hyperPayRequest.CustomerSurName },

           //{ "customer.givenName", "Shehata"},
           //{ "customer.surname", "Gamal" },
           //{ "customer.givenName", "Nouf"},
        //   { "customer.surname", "Alhindi" },


           { "merchantTransactionId", hyperPayRequest.MerchantTransactionId }



        };

            string formattedString = string.Join("&", requestData.Select(kvp => $"{kvp.Key}={kvp.Value}"));

            var response = await _hyperPayHttp.CreateHyperPayCheckoutAsync(requestData, hyperPayRequest.AccessToken);

         //   Serilog.Log.Information("HyperPay Request: " + formattedString);


            var formattedResponse = JsonSerializer.Serialize(response.Content, new JsonSerializerOptions { WriteIndented = true });
           // Serilog.Log.Information("HyperPay Response: " + formattedResponse);

            log.Response = formattedResponse;
            await _mediator.Publish(new IntegrationLogEvent(log), token);

            if (response.IsSuccessStatusCode)

            {
                HyperPayCheckoutResponse? hyperPayResponse = response?.Content;
                hyperPayResponse.MerchantTransactionId = requestData["merchantTransactionId"];
                return hyperPayResponse;
            }

            else
            {
                Serilog.Log.Information("HyperPay Issue " + response.Error.Content);

                throw new AppException(Core.Enum.ExceptionEnum.HyperPayCheckOutIDNotFound, $"HyperPay API error: {response.StatusCode} ");
            }
        }


        public async Task<PaymentResponseOutput> PaymentStatus(HyperPayPaymentStatusInput hyperPayStatusRequest, CancellationToken token)
        {
            HyperPayIntegration log = CreateHyperPayLog("PaymentStatus");
            log.Request = JsonSerializer.Serialize(hyperPayStatusRequest);
          //  Serilog.Log.Information("HyperPay Payment Status Request: " + JsonSerializer.Serialize(hyperPayStatusRequest));

            var response = await _hyperPayHttp.GetPaymentStatusAsync(hyperPayStatusRequest.AccessToken, hyperPayStatusRequest.CheckoutId, hyperPayStatusRequest.EntityId);
         //   var response = await _hyperPayHttp.GetPaymentStatusAsync(hyperPayStatusRequest.AccessToken, hyperPayStatusRequest.CheckoutId, "8ac7a4c79c9f5bf3019ca83d8fe9031a");
          //  Serilog.Log.Information("HyperPay Payment Status Response: " + JsonSerializer.Serialize(response.Content));

            var formattedResponse = JsonSerializer.Serialize(response.Content, new JsonSerializerOptions { WriteIndented = true });
            log.Response = JsonSerializer.Serialize(formattedResponse);
            await _mediator.Publish(new IntegrationLogEvent(log), token);

            if (response.IsSuccessStatusCode)
            {
                PaymentResponseOutput? hyperPayPaymentStatusResponse = response?.Content;
                return hyperPayPaymentStatusResponse;
            }
            else
            {
                Serilog.Log.Information("HyperPay Issue " + response.Error.Content);
                throw new AppException(Core.Enum.ExceptionEnum.HyperPayPaymentNotFound, $"HyperPay Payment Status API error: {response.StatusCode} ");
            }

        }

    }
}
