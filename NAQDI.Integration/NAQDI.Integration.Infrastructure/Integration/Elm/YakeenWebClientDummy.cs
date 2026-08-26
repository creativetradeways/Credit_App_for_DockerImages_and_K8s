using MediatR;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public class YakeenWebClientDummy : IYakeenWebClient
    {
        public readonly IMediator _mediator;
        public YakeenWebClientDummy(IMediator mediator)
        {
            this._mediator = mediator;
        }

        public YakeenAddressResponseModel GetYakeenAddress(CancellationToken token, YakeenInfoRequestModel request, ref YakeenIntegration log)
        {
            log.Request = JsonConvert.SerializeObject(request);
            var response = new YakeenAddressResponseModel
            {
                ClientAdditionalNumber = 1,
                ClientBuildingNo = 0,
                ClientCity = "ryad",
                ClientCityCode = "02",
                ClientDistrict = "test",
                ClientStreet = "test",
                ClientUnitNo = 2,
                ClientZipCode = 1234
            };
            log.Response = JsonConvert.SerializeObject(response);
            //unitOfWorkLog.YakeenIntegration.AddAsync(log,token);
            //unitOfWorkLog.CompleteAsync(token);             
            _mediator.Publish(new IntegrationLogEvent
            {
                Log = log
            }, token);
            return response;
        }

        public YakeenClientInfoResponseModel GetYakeenClientData(CancellationToken token, YakeenInfoRequestModel request, ref YakeenIntegration log)
        {
            log.Request = JsonConvert.SerializeObject(request);
            var response = new YakeenClientInfoResponseModel
            {
                ClientIdExpiryDate = "11/11/2030",
                ClientIdIssuePlace = "test",
                ClientIdIssuePlaceCode = "1",
                FirstNameAr = "test",
                LastNameAr = "test",
                FirstNameEn = "test",
                LastNameEn = "test",
                MiddelNameAr = "test",
                MiddelNameEn = "test",
                NationalityCode = "101",
                SocialStatusCode = "1",
                ClientIDTypeCode = 1,
                ClientDateOfBirth = request.BirthDate,
                ClientId = request.ClientId
            };
            log.Response = JsonConvert.SerializeObject(response);
            //unitOfWorkLog.YakeenIntegration.AddAsync(log,token);
            //unitOfWorkLog.CompleteAsync(token);
            _mediator.Publish(new IntegrationLogEvent(log), token);
            return response;
        }

        public async Task<PersonNationalAddressInfoOutPutDTO> NonSaudiAddressByNin(CancellationToken token, NonSaudiByNinRequestDTO model)
        {
            PersonNationalAddressInfoOutPutDTO response = new PersonNationalAddressInfoOutPutDTO();
            response.personNationalAddressInfo = new PersonNationalAddressInfo();
            response.personNationalAddressInfo.Addresses = new List<Address>();
            response.personNationalAddressInfo.Addresses.Add(new Address()
            {
                Longitude = "11.2023.9806",
                AdditionalNumber = "test",
                BuildingNumber = "1",
                City = "test",
                City_L2 = "test",
                District = "test",
                District_L2 = "test",
                Latitude = "test",
                PostCode = "test",
                Street = "1",
                Street_L2 = "101",
                UnitNumber = "1"
            });
            return response;
        }

        public async Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> NonSaudiByIqama(CancellationToken token, NonSaudiByNinRequestDTO model)
        {
            var response = new YakeenSaudiOrNonSauidiByNinOutPutDTO();
            response.personBasicInfo = new personBasicInfo()
            {
                firstNameT = "test",
                familyNameT = "test",
                fatherNameT = "test",
                grandFatherNameT = "test",
                sexDescAr = "test",
                sexDescEn = "test",
                maritalStatusDescAr = "101",
                maritalStatusDescEn = "1",
                maritalStatusCode = "1",
                sexCode= "1"
            };
            response.personIdInfo = new PersonIdInfo()
            {
                idExpirationDate = "11/11/2030",
                idIssuePlaceDescAR = "test",
                idIssuePlaceDescEN = "1",
            };
            return response;
        }

        public async Task<PersonNationalAddressInfoOutPutDTO> SaudiByAddressNin(CancellationToken token, SaudiByNinRequestDTO model)
        {
            PersonNationalAddressInfoOutPutDTO response = new PersonNationalAddressInfoOutPutDTO();
            response.personNationalAddressInfo =  new PersonNationalAddressInfo();
            response.personNationalAddressInfo. Addresses = new List<Address>();
            response.personNationalAddressInfo.Addresses.Add(new Address()
            {
                Longitude = "11.2023.9806",
                AdditionalNumber = "test",
                BuildingNumber = "1",
                City = "test",
                City_L2 = "test",
                District = "test",
                District_L2 = "test",
                Latitude = "test",
                PostCode = "test",
                Street = "1",
                Street_L2 = "101",
                UnitNumber = "1"
            });
            return response;
        }

        public async Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> SaudiByNin(CancellationToken token, SaudiByNinRequestDTO model)
        {
            var response = new YakeenSaudiOrNonSauidiByNinOutPutDTO();
            response.personBasicInfo = new personBasicInfo()
            {
                firstNameT = "test",
                familyNameT = "test",
                fatherNameT = "test",
                grandFatherNameT = "test",
                sexDescAr = "test",
                sexDescEn = "test",
                maritalStatusDescAr = "101",
                maritalStatusDescEn = "1",
                maritalStatusCode = "1",
                sexCode = "1"
            };
            response.personIdInfo = new PersonIdInfo()
            {
                idExpirationDate = "11/11/2030",
                idIssuePlaceDescAR = "test",
                idIssuePlaceDescEN = "1",
            };
            return response;
        }

  
    }
}
