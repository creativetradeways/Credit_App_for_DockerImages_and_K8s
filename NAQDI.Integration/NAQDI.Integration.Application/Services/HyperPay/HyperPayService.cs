using CREDIT.Core.Enum;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using MediatR;
using System.Globalization;
using System.Text.Json;

namespace CREDIT.Integration.Application.Services.HyperPay
{
    public class HyperPayService : IHyperPayService
    {
        private readonly AppSettingsConfiguration _setting;
        private readonly IHyperPayWebClient _hyperPayWebClient;
        public readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        public HyperPayService(AppSettingsConfiguration setting,
                               IHyperPayWebClient hyperPayWebClient,
                               IUtilities utilities,
                               GlobalInfo globalInfo,
                               IMediator mediator,
                               IUnitOfWork unitOfWork)
        {
            _setting = setting;
            _hyperPayWebClient = hyperPayWebClient;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseOutput<HyperPayCheckoutResponse>> CreateCheckout(HyperPayCheckoutInPutDTO hyperPayRequestInput, CancellationToken token)
        {
            try
            {

                var client = await _unitOfWork.YakeenClient.GetLatestYakeenClient(_globalInfo.ClientId, token);
                var address = await _unitOfWork.YakeenAddress.GetLatestYakeenAddress(_globalInfo.ClientId, token);





                var hyperPayAmount = _unitOfWork.HyperPayAmount.GetAllAsync(token);

                HyperPayAmount selectedProdyctAmount = hyperPayAmount.Result.Where(x => x.ProductTypeId == hyperPayRequestInput.ProductTypeId).FirstOrDefault();



                //Reduced Fees to one SAR for Business Team//
                if (_globalInfo.ClientId == "1109668937" || _globalInfo.ClientId == "1103051247")
                {
                    selectedProdyctAmount.Amount = 1.00m; // Set the amount to 1 SAR for the specified client IDs
                }
                //Reduced Fees to one SAR for Business Team//

                var retreivedCompanyBeneficiaryfromDb = await _unitOfWork.CompanyBeneficiary.GetAllAsync(token);
                var beneficiaries = new List<Beneficiary>();

                CompanyBeneficiary companyBeneficiary = retreivedCompanyBeneficiaryfromDb.ToList().FirstOrDefault();

                if (companyBeneficiary == null)
                {
                    Serilog.Log.Information("HyperPay Service Issue: No Company Beneficiary found in the database.");
                    throw new InvalidOperationException("No Company Beneficiary found in the database.");
                }

                var beneficiaryCredit = new Beneficiary()
                {
                    name = companyBeneficiary.BeneficiaryName,
                    accountId = companyBeneficiary.IBAN,
                    address1 = companyBeneficiary.Address1,
                    address2 = companyBeneficiary.Address2,
                    address3 = companyBeneficiary.Address3,
                    bankIdBIC = companyBeneficiary.SWIFTCODE,
                    debitCurrency = "SAR",
                    transferAmount = hyperPayRequestInput.Amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                    transferCurrency = "SAR"
                };

                beneficiaries.Add(beneficiaryCredit);

                var payOut = new PayoutModel()
                {
                    transferOption = _setting.HyperPaySettings.TransferOption, // ‘0’ --> real time; 7 batch
                    period = DateTime.Now.AddDays(1).Date.ToString("yyyy-MM-dd", new CultureInfo("en-US")),
                    // Todo - Check this ConfigId for Hyper Pay
                    configId = _setting.HyperPaySettings.ConfigId,
                    beneficiary = beneficiaries
                };
                string payOutJSON = JsonSerializer.Serialize(payOut);


                HyperPayCheckoutInPut hyperPayRequest = new HyperPayCheckoutInPut();

                if (client == null)
                {
                    Serilog.Log.Information(
                        "HyperPay Service Issue: Yakeen Client not found for ClientId: " + _globalInfo.ClientId
                    );
                }

                hyperPayRequest.CustomerGivenName = client?.FirstNameT ?? "Credit";
                hyperPayRequest.CustomerSurName = client?.GrandFatherNameT ?? "Customer";



                if (address == null)
                {
                    Serilog.Log.Information(
                        "HyperPay Service Issue: Yakeen  Address not found for ClientId: " + _globalInfo.ClientId
                    );
                }


                hyperPayRequest.BillingStreet1 = address?.Street ?? "NAQDI Head Office";
                hyperPayRequest.BillingCity = address?.City ?? "Riyadh";
                hyperPayRequest.BillingPostCode = address?.PostCode ?? "11564";
                hyperPayRequest.BillingCountry = "SA";
                hyperPayRequest.BillingState = address?.City ?? "Riyadh";


                hyperPayRequest.EntityId = hyperPayRequestInput.IsApplePay ? _setting.HyperPaySettings.ApplePayEntityId : _setting.HyperPaySettings.EntityId; //_setting.HyperPaySettings.EntityId;
                hyperPayRequest.Amount = selectedProdyctAmount.Amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);//hyperPayRequestInput.Amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
                hyperPayRequest.Currency = _setting.HyperPaySettings.Currency;
                hyperPayRequest.PaymentType = _setting.HyperPaySettings.PaymentType;
                hyperPayRequest.Integrity = _setting.HyperPaySettings.Integrity;
                hyperPayRequest.MerchantTransactionId = Guid.NewGuid().ToString();//hyperPayRequestInput.MerchantTransactionId;
                hyperPayRequest.ConfigId = _setting.HyperPaySettings.ConfigId;
                hyperPayRequest.AccessToken = _setting.HyperPaySettings.AccessToken;
                hyperPayRequest.PayOutJSON = payOutJSON;
                hyperPayRequest.BillingCity = "Riyadh";
                hyperPayRequest.BillingCountry = "SA";
                hyperPayRequest.BillingPostCode = "11564";
                hyperPayRequest.BillingState = "Riyadh";
                hyperPayRequest.BillingStreet1 = "Credit Head Office";
                // hyperPayRequest.CustomerGivenName="NAQDI";
                //  hyperPayRequest.CustomerSurName="Customer";
                hyperPayRequest.Email = _globalInfo.EmailAddress;

                var output = new BaseOutput<HyperPayCheckoutResponse>();

                output.Result = await _hyperPayWebClient.CreateCheckout(hyperPayRequest, token);

                if (output.Result != null)
                {
                    output.ErrorCode = BaseOutput<HyperPayCheckoutResponse>.ErrorCodes.Success;
                }


                else
                {
                    Serilog.Log.Information("HyperPay Service Issue: Getting Null Response ");
                    output.ErrorCode = BaseOutput<HyperPayCheckoutResponse>.ErrorCodes.Failed;
                }

                return output;

            }
            catch (Exception ex)
            {
                Serilog.Log.Information("HyperPay Service Issue: " + ex.Message);
                throw;
            }
        }



        public async Task<BaseOutput<HyperPayPaymentStatusOutputDTO>> GetHyperPayPaymentStatus(HyperPayPaymentStatusInputDTO request, CancellationToken token)
        {
            try
            {
                var finalOutput = new BaseOutput<HyperPayPaymentStatusOutputDTO>
                {
                    Result = new HyperPayPaymentStatusOutputDTO()
                };

                var hyperPayAmountList = await _unitOfWork.HyperPayAmount.GetAllAsync(token);
                var amountRow = hyperPayAmountList.FirstOrDefault();

                if (amountRow == null)
                    throw new Exception("HyperPay amount not configured.");

                var paymentStatusRequest = new HyperPayPaymentStatusInput
                {
                    EntityId = request.IsApplePay ? _setting.HyperPaySettings.ApplePayEntityId : _setting.HyperPaySettings.EntityId,
                    MerchantTransactionId = request.MerchantTransactionId,
                    AccessToken = _setting.HyperPaySettings.AccessToken,
                    CheckoutId = request.CheckoutId
                };

                var paymentResponse = await _hyperPayWebClient.PaymentStatus(paymentStatusRequest, token);

                var code = paymentResponse?.result?.Code?.Trim();

                if (code == "000.000.000" || code?.StartsWith("000.100", StringComparison.Ordinal) == true)
                {

                    var existingInvoice = await _unitOfWork.CustomerInvoice
                        .GetByCheckOutIdAsync(request.CheckoutId, token);

                    if (existingInvoice == null)
                    {
                        decimal amount = amountRow.Amount;
                        decimal vatValue = Math.Round(amount * 0.15m, 2, MidpointRounding.AwayFromZero);

                        var newInvoice = new CustomerInvoice
                        {
                            CheckOutId = request.CheckoutId,
                            ClientId = _globalInfo.ClientId,
                            VatRatio = 15,
                            TotalAmount = amount,
                            VatValue = vatValue,
                            Currency = "SAR",
                            SupplyDate = DateTime.UtcNow,
                            ProductTypeId = (long)request.ProductType,
                            ServiceDescription 
                            = request.ProductType ==  ProductTypeEnum.PersonalLoan ? "Digital Brokerage Fee – PersonalLoan" 
                            : request.ProductType == ProductTypeEnum.AutoLeasing? "Digital Brokerage Fee – VehicleLoan"
                            : "Digital Brokerage Fee – RentalLoan",
                            ExternalId = request.ExternalId,
                            ReferenceId = request.ReferenceId
                        };

                        await _unitOfWork.CustomerInvoice.AddAsync(newInvoice, token);
                        await _unitOfWork.CompleteAsync(token);
                        newInvoice.SerialNo = $"C{newInvoice.Id:D8}";
                        await _unitOfWork.CompleteAsync(token);
                    }

                    finalOutput.Result.Code = code;
                    finalOutput.Result.Description = paymentResponse?.result?.Description;
                    finalOutput.Result.IsSuccess = true;
                }
                else
                {
                    finalOutput.Result.Code = code;
                    finalOutput.Result.Description = paymentResponse?.result?.Description;
                    finalOutput.Result.IsSuccess = false;
                }

                return finalOutput;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "HyperPay Payment Status Service Issue");
                throw;
            }
        }

    }
}
