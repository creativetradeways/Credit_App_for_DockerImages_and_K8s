using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Repositories.Integration.Yakeen;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;
using Newtonsoft.Json;
using System.Globalization;

namespace CREDIT.Integration.Application.Services.Yakeen
{
    public class YakeenService : IYakeenService
    {
        private readonly IYakeenClientRepository _yakeenClientRepository;
        private readonly IYakeenWebClient _yakeenWebClient;
        private readonly IUtilities _utilities;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        //private string SaudiNin = "1174202257";
        //private string SaudiDOB = "1379-07";
        //private string NonSaudiNin = "2054312802";
        //private string NonSaudiDOB = "1984-08";
        public readonly IMediator _mediator;
        public YakeenService(
             IYakeenClientRepository yakeenClientRepository,
             IYakeenWebClient yakeenWebClient,
             IUnitOfWork unitOfWork,
             IUtilities utilities,
             GlobalInfo _globalInfo,
             AppSettingsConfiguration settings,
              IMediator mediator)
        {
            _yakeenClientRepository = yakeenClientRepository;
            _yakeenWebClient = yakeenWebClient;
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            this._globalInfo = _globalInfo;
            _settings = settings;
            _mediator = mediator;
        }

        public async Task<YakeenClientDTO> GetYakeenClient(string Nin, CancellationToken token)
        {
            var output = new YakeenClientDTO();
            var yakeenClient = await _yakeenClientRepository.GetLatestYakeenClient(Nin, token);
            output = Mapper.MapperObject.Mapper.Map<YakeenClientDTO>(yakeenClient);
            return output;
        }
        public async Task<BaseOutput<PersonNationalAddressInfoOutPutDTO>> SaudiOrNonSaudiAddressByNin(string Nin, string DOB, CancellationToken token)
        {
            DOB = DateFormatterforYakeenAPIs(Nin, DOB);

            if (_settings.Environment.ToLower() == "testing" || Nin == "2130635150" || Nin == "2592431460")
            {

                //if (Nin.StartsWith('2'))
                //{
                //    Nin = "2054312802";
                //    DOB = "1984-08";
                //}
                //else
                //{
                //    Nin = "1174202257";
                //    DOB = "1379-07";
                //}
                if (Nin.StartsWith('2'))
                {
                    if(Nin != "2130635150" && Nin != "2592431460")
                    Nin = "2685603777";
                    DOB = "1985-01";
                }
                else
                {
                    Nin = "1434420640";
                    DOB = "1405-04";
                }

            }
            var output = new BaseOutput<PersonNationalAddressInfoOutPutDTO>();
            if (_globalInfo.IsSaudi(Nin))
            {
                var data = await SaudiByAddressNin(new SaudiByNinRequestDTO() { dateString = DOB, nin = Nin }, token);
                if (data.Result != null || data.ErrorCode == BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
                {
                    output.ErrorCode = BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success;
                    output.Result = data.Result;
                    return output;
                }
            }
            else
            {
                var data = await NonSaudiAddressByNin(new NonSaudiByNinRequestDTO() { birthDateG = DOB, iqama = Nin }, token);
                if (data.Result != null || data.ErrorCode == BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
                {
                    output.ErrorCode = BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success;
                    output.Result = data.Result;
                    return output;
                }
            }
            return output;
        }

        private static string DateFormatterforYakeenAPIs(string Nin, string DOB)
        {
            try
            {

                bool success = DateTime.TryParseExact(DOB, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);
                DOB = success ? date.ToString("yyyy-MM") : null;

                if (!Nin.StartsWith('2'))
                {
                    DateTime gregorianDate = date;//DateTime.Now;
                    var hijriCalendar = new HijriCalendar();
                    int year = hijriCalendar.GetYear(gregorianDate);
                    int month = hijriCalendar.GetMonth(gregorianDate);
                    DOB = $"{year:D4}-{month:D2}";
                }
                return DOB;
            }
            catch (Exception)
            {
                Serilog.Log.Error("DateFormatterforYakeenAPIs Error in Date Conversion for Yakeen API with Nin: {Nin} and DOB: {DOB}", Nin, DOB);
                return DOB;
            }
        }

        public async Task<BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>> SaudiOrNonSaudiByNin(string Nin, string DOB, CancellationToken token)
        {
            //string tempNin = Nin;
            //if (_settings.Environment.ToLower() == "testing")
            //{

            //    if (Nin.StartsWith('2'))
            //    {
            //        Nin = "2054312802";
            //    }
            //    else
            //    {
            //        Nin = "1174202257";
            //    }

            //}


            var output = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>();
            if (_globalInfo.IsSaudi(Nin))
            {
                var data = await SaudiByNin(new SaudiByNinRequestDTO() { dateString = DOB, nin = Nin }, token);
                if (data.Result != null || data.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                {
                    output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success;
                    output.Result = data.Result;
                    return output;
                }
            }
            else
            {
                var data = await NonSaudiByIqama(new NonSaudiByNinRequestDTO() { birthDateG = DOB, iqama = Nin }, token);
                if (data.Result != null || data.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                {
                    output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success;
                    output.Result = data.Result;
                    return output;
                }
            }
            return output;
        }

        #region private

        private async Task<BaseOutput<PersonNationalAddressInfoOutPutDTO>> NonSaudiAddressByNin(NonSaudiByNinRequestDTO model, CancellationToken token)
        {
            YakeenAddress yakeenAddr = await _unitOfWork.YakeenAddress.GetLatestYakeenAddress(model.iqama, token);
            var output = new BaseOutput<PersonNationalAddressInfoOutPutDTO>();

            if (model.iqama == "2130635150" || model.iqama == "2592431460")
            {
                var info = Mapper.MapperObject.Mapper.Map<Address>(yakeenAddr);
                output.Result = new PersonNationalAddressInfoOutPutDTO()
                {
                    personNationalAddressInfo = new PersonNationalAddressInfo()
                    {
                        Addresses = new List<Address> { info }
                    }
                };
                return output;
            }

            if (yakeenAddr is null || YakeenAddressIsExpired(yakeenAddr))
            {
                var log = CreateYakeenLog(model.iqama, model.birthDateG.ToString(), "NonSaudiAddressByNin");
                var jsondmodel = JsonConvert.SerializeObject(model);
                log.Request = jsondmodel;
                output.Result = await _yakeenWebClient.NonSaudiAddressByNin(token, new NonSaudiByNinRequestDTO() { iqama = model.iqama, birthDateG = model.birthDateG });
                log.Response = JsonConvert.SerializeObject(output);
                if (output.Result != null)//(output.ErrorCode == BaseOutput<SaudiOrNonSaudiAddressByNinOutPutDTO>.ErrorCodes.Success)
                {
                    foreach (var item in output.Result.personNationalAddressInfo.Addresses)
                    {
                        var yakeenAddress = Mapper.MapperObject.Mapper.Map<YakeenAddress>(item);
                        yakeenAddress.ClientId = model.iqama;
                        yakeenAddress.CreateDate = DateTime.Now;
                        await _unitOfWork.YakeenAddress.AddAsync(yakeenAddress, token);
                        await _unitOfWork.CompleteAsync(token);

                        output.Result = new PersonNationalAddressInfoOutPutDTO()
                        {
                            personNationalAddressInfo = new PersonNationalAddressInfo()
                            {
                                Addresses = new List<Address>()
                            }
                        };
                        output.Result.personNationalAddressInfo.Addresses.Add(item);
                        output.Result.personNationalAddressInfo.Addresses[0].Id = (int)yakeenAddress.Id;
                    }
                    log.ErrorCode = "Success";
                    output.ErrorCode = BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success;
                }
                else
                {
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    output.ErrorCode = BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Failed;
                }
                var logEvent = new IntegrationLogEvent
                {
                    Log = log
                };
                Serilog.Log.Information("publish IntegrationLogEvent");
                _mediator.Publish(logEvent, token);

                //await _unitOfWorkLog.YakeenIntegration.AddAsync(log, token);
                //await _unitOfWorkLog.CompleteAsync(token);
            }
            else
            {
                var info = Mapper.MapperObject.Mapper.Map<Address>(yakeenAddr);
                output.Result = new PersonNationalAddressInfoOutPutDTO()
                {
                    personNationalAddressInfo = new PersonNationalAddressInfo()
                    {
                        Addresses = new List<Address> { info }
                    }
                };

            }
            return output;
        }
        private async Task<BaseOutput<PersonNationalAddressInfoOutPutDTO>> SaudiByAddressNin(SaudiByNinRequestDTO model, CancellationToken token)
        {
            YakeenAddress yakeenAddr = await _unitOfWork.YakeenAddress.GetLatestYakeenAddress(model.nin, token);
            var output = new BaseOutput<PersonNationalAddressInfoOutPutDTO>();

            if (yakeenAddr is null || YakeenAddressIsExpired(yakeenAddr))
            {
                var log = CreateYakeenLog(model.nin, model.dateString.ToString(), "SaudiByAddressNin");
                var jsondmodel = JsonConvert.SerializeObject(model);
                log.Request = jsondmodel;
                output.Result = await _yakeenWebClient.SaudiByAddressNin(token, new SaudiByNinRequestDTO() { dateString = model.dateString, nin = model.nin });
                log.Response = JsonConvert.SerializeObject(output);
                if (output.Result != null)//(output.ErrorCode == BaseOutput<SaudiOrNonSaudiAddressByNinOutPutDTO>.ErrorCodes.Success)
                {
                    foreach (var item in output.Result.personNationalAddressInfo.Addresses)
                    {
                        var yakeenAddress = Mapper.MapperObject.Mapper.Map<YakeenAddress>(item);
                        yakeenAddress.ClientId = model.nin;
                        yakeenAddress.CreateDate = DateTime.Now;
                        await _unitOfWork.YakeenAddress.AddAsync(yakeenAddress, token);
                        await _unitOfWork.CompleteAsync(token);

                        output.Result = new PersonNationalAddressInfoOutPutDTO()
                        {
                            personNationalAddressInfo = new PersonNationalAddressInfo()
                            {
                                Addresses = new List<Address>()
                            }
                        };
                        output.Result.personNationalAddressInfo.Addresses.Add(item);
                        output.Result.personNationalAddressInfo.Addresses[0].Id = (int)yakeenAddress.Id;
                    }
                    output.ErrorCode = BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success;
                    log.ErrorCode = "Success";

                }
                else
                {
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    output.ErrorCode = BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Failed;
                }

                var logEvent = new IntegrationLogEvent
                {
                    Log = log
                };
                _mediator.Publish(logEvent, token);

                //await _unitOfWorkLog.YakeenIntegration.AddAsync(log, token);
                //await _unitOfWorkLog.CompleteAsync(token);
            }
            else
            {
                var info = Mapper.MapperObject.Mapper.Map<Address>(yakeenAddr);
                output.Result = new PersonNationalAddressInfoOutPutDTO()
                {
                    personNationalAddressInfo = new PersonNationalAddressInfo()
                    {
                        Addresses = new List<Address> { info }
                    }
                };
            }
            return output;

        }

        private async Task<BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>> NonSaudiByIqama(NonSaudiByNinRequestDTO model, CancellationToken token)
        {
            YakeenClient yakeendata = await _unitOfWork.YakeenClient.GetLatestYakeenClient(model.iqama, token);
            var output = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>();
            output.Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO();
            try
            {
                if (model.iqama == "2130635150" || model.iqama == "2592431460")
                {
                    SetOutputWithNonExpiredYakeenData(yakeendata, output);
                    return output;
                }
                if (yakeendata is null || YakeenDataIsExpired(yakeendata))
                    output.Result.YakeenClientId = await DoProcessOfNewUserNonSaudi(model, output, token);
                else
                    SetOutputWithNonExpiredYakeenData(yakeendata, output);

                return output;
            }
            catch (Exception ex)
            {
                output.ErrorDescription = ex.Message;
                Serilog.Log.Error(ex, ex.ToString());

                return output;
            }
        }
        private async Task<BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>> SaudiByNin(SaudiByNinRequestDTO model, CancellationToken token)
        {
            YakeenClient yakeendata = await _unitOfWork.YakeenClient.GetLatestYakeenClient(model.nin, token);
            var output = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>();
            try
            {
                if (yakeendata is null || YakeenDataIsExpired(yakeendata))
                {
                    var id = await DoTheProccessOfNewUserSaudi(model, output, token);
                    output.Result.YakeenClientId = id;
                }
                else
                    SetOutputWithNonExpiredYakeenData(yakeendata, output);

                return output;
            }
            catch (Exception ex)
            {
                output.ErrorDescription = ex.Message;
                Serilog.Log.Error(ex, ex.ToString());

                return output;
            }
        }

        private YakeenIntegration CreateYakeenLog(string ClientId, string ClientDOB, string MethodName)
        {
            var log = new YakeenIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                //Channel = request.Channel,
                ClientId = ClientId,
                DateOfBirth = ClientDOB.ToString(),
                CreateDate = DateTime.Now,
                Method = MethodName,
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = _globalInfo.UserId,
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }

        //private async Task DoTheProcessOfYakeenExpiredDataForNonSaudi(NonSaudiByNinRequestDTO model, YakeenClient yakeendata, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output, CancellationToken token)
        //{
        //    var log = CreateYakeenLog(model.iqama, model.birthDateG.ToString(), "NonSaudiByIqama");
        //    var jsondmodel = JsonConvert.SerializeObject(model);
        //    log.Request = jsondmodel;

        //    output.Result = await _yakeenWebClient.NonSaudiByIqama(token, new NonSaudiByNinRequestDTO() { birthDateG = NonSaudiDOB, iqama = NonSaudiNin });
        //    log.Response = JsonConvert.SerializeObject(output);

        //    if (output.Result != null)//(output.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
        //    {
        //        Mapper.MapperObject.Mapper.Map(output.Result.personIdInfo, yakeendata, typeof(PersonIdInfo), typeof(YakeenClient));
        //        Mapper.MapperObject.Mapper.Map(output.Result.personBasicInfo, yakeendata, typeof(personBasicInfo), typeof(YakeenClient));
        //        yakeendata.DateOfBirth = model.birthDateG;
        //        yakeendata.CreateDate = DateTime.Now;
        //        await _unitOfWork.CompleteAsync(token);

        //        log.ErrorCode = "Success";
        //        output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success;
        //        output.Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO()
        //        {
        //            personBasicInfo = output.Result.personBasicInfo,
        //            personIdInfo = output.Result.personIdInfo,
        //        };
        //        output.Result.personIdInfo.Id = (int)yakeendata.Id;
        //        output.Result.personIdInfo.DateOfBirth = yakeendata.DateOfBirth;
        //    }
        //    else
        //    {
        //        log.ErrorCode = output.ErrorCode.ToString();
        //        log.ErrorDescription = output.ErrorDescription;
        //        output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Failed;
        //    }
        //    await SaveLog(log, token);
        //}
        //private async Task DoTheProcessOfYakeenExpiredDataForSaudi(CancellationToken token, SaudiByNinRequestDTO model, YakeenClient yakeendata, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output)
        //{
        //    var log = CreateYakeenLog(model.nin, model.dateString.ToString(), "SaudiByNin");
        //    var jsondmodel = JsonConvert.SerializeObject(model);
        //    log.Request = jsondmodel;

        //    output.Result = await _yakeenWebClient.SaudiByNin(token, new SaudiByNinRequestDTO() { nin = SaudiNin, dateString = SaudiDOB });
        //    log.Response = JsonConvert.SerializeObject(output);

        //    if (output.Result != null)//(output.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
        //    {
        //        Mapper.MapperObject.Mapper.Map(output.Result.personIdInfo, yakeendata, typeof(PersonIdInfo), typeof(YakeenClient));
        //        Mapper.MapperObject.Mapper.Map(output.Result.personBasicInfo, yakeendata, typeof(personBasicInfo), typeof(YakeenClient));
        //        yakeendata.DateOfBirth = model.dateString;
        //        yakeendata.CreateDate = DateTime.Now;
        //        await _unitOfWork.CompleteAsync(token);

        //        log.ErrorCode = "success";
        //        output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success;
        //        output.Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO()
        //        {
        //            personBasicInfo = output.Result.personBasicInfo,
        //            personIdInfo = output.Result.personIdInfo,
        //        };
        //        output.Result.personIdInfo.Id = (int)yakeendata.Id;
        //    }
        //    else
        //    {
        //        log.ErrorCode = output.ErrorCode.ToString();
        //        log.ErrorDescription = output.ErrorDescription;
        //        output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Failed;
        //    }
        //    await SaveLog(log, token);
        //}


        private async Task<long?> DoProcessOfNewUserNonSaudi(NonSaudiByNinRequestDTO model, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output, CancellationToken token)
        {

            string tempNin = model.iqama;
            model.birthDateG = DateFormatterforYakeenAPIs(model.iqama, model.birthDateG);
            if (_settings.Environment.ToLower() == "testing" || model.iqama == "2130635150" || model.iqama == "2592431460")
            {
                //model.iqama = "2054312802";
                //model.birthDateG = "1984-08";
                model.iqama = "2439807732";
                model.birthDateG = "1986-01";
            }


            long? YakeenClientId = null;
            var log = CreateYakeenLog(model.iqama, model.birthDateG.ToString(), "NonSaudiByIqama");
            var jsondmodel = JsonConvert.SerializeObject(model);
            log.Request = jsondmodel;

            output.Result = await _yakeenWebClient.NonSaudiByIqama(token, new NonSaudiByNinRequestDTO() { birthDateG = model.birthDateG, iqama = model.iqama });
            log.Response = JsonConvert.SerializeObject(output);
            if (output.Result != null)//(output.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
            {
                model.iqama = tempNin;
                YakeenClient yakeenclient = SetYakeenClientDataNonSaudi(model, output);
                YakeenClientId = await SaveYakeenClient(yakeenclient, token);

                log.ErrorCode = "Success";
                SetOutputSuccessData(output, yakeenclient);
            }
            else
            {
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Failed;
            }
            await SaveLog(log, token);
            return YakeenClientId;
        }
        private async Task<long?> DoTheProccessOfNewUserSaudi(SaudiByNinRequestDTO model, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output, CancellationToken token)
        {

            string tempNin = model.nin;
            model.dateString = DateFormatterforYakeenAPIs(model.nin, model.dateString);
            if (_settings.Environment.ToLower() == "testing"|| model.nin == "2130635150" || model.nin == "2592431460")
            {
                //model.nin = "1174202257";
                //model.dateString = "1379-07";
                model.nin = "1645443670";
                model.dateString = "1416-08";

            }

            long? YakeenClientId = null;
            var log = CreateYakeenLog(model.nin, model.dateString.ToString(), "SaudiByNin");
            var jsondmodel = JsonConvert.SerializeObject(model);
            log.Request = jsondmodel;

            output.Result = await _yakeenWebClient.SaudiByNin(token, new SaudiByNinRequestDTO() { nin = model.nin, dateString = model.dateString });
            log.Response = JsonConvert.SerializeObject(output);
            if (output.Result != null)//(output.ErrorCode == BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
            {
                model.nin = tempNin;
                YakeenClient yakeenclient = SetYakeenClientDataSaudi(model, output);
                YakeenClientId = await SaveYakeenClient(yakeenclient, token);

                log.ErrorCode = "success";
                SetOutputSuccessData(output, yakeenclient);
            }
            else
            {
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Failed;
            }
            await SaveLog(log, token);
            return YakeenClientId;
        }

        private YakeenClient SetYakeenClientDataNonSaudi(NonSaudiByNinRequestDTO model, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output)
        {
            var yakeenclient = new YakeenClient();

            yakeenclient.IdIssueDate = output.Result.personIdInfo.idIssueDate;
            yakeenclient.IdIssuePlaceDescEN = output.Result.personIdInfo.idIssuePlaceDescEN;
            yakeenclient.IdIssuePlaceDescAR = output.Result.personIdInfo.idIssuePlaceDescAR;
            yakeenclient.IdExpirationDate = output.Result.personIdInfo.idExpirationDate;
            yakeenclient.DateOfBirth = output.Result.personIdInfo.DateOfBirth;


            yakeenclient.FatherNameT = output.Result.personBasicInfo.fatherNameT;
            yakeenclient.FamilyNameT = output.Result.personBasicInfo.familyNameT;
            yakeenclient.FirstNameT = output.Result.personBasicInfo.firstNameT;
            yakeenclient.GrandFatherNameT = output.Result.personBasicInfo.grandFatherNameT;
            yakeenclient.MaritalStatusCode = output.Result.personBasicInfo.maritalStatusCode;
            yakeenclient.MaritalStatusDescAr = output.Result.personBasicInfo.maritalStatusDescAr;
            yakeenclient.MaritalStatusDescEn = output.Result.personBasicInfo.maritalStatusDescEn;
            yakeenclient.SexCode = output.Result.personBasicInfo.sexCode;
            yakeenclient.SexDescAr = output.Result.personBasicInfo.sexDescAr;
            yakeenclient.SexDescEn = output.Result.personBasicInfo.sexDescEn;
            yakeenclient.NationalityCode = output.Result.personBasicInfo.nationalityCode;
            yakeenclient.ClientId = model.iqama;
            yakeenclient.DateOfBirth = model.birthDateG;
            yakeenclient.CreateDate = DateTime.Now;
            yakeenclient.IsDeleted = yakeenclient.Expired = false;
            return yakeenclient;
        }
        private YakeenClient SetYakeenClientDataSaudi(SaudiByNinRequestDTO model, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output)
        {
            var yakeenclient = new YakeenClient();
            Mapper.MapperObject.Mapper.Map(output.Result.personIdInfo, yakeenclient, typeof(PersonIdInfo), typeof(YakeenClient));
            Mapper.MapperObject.Mapper.Map(output.Result.personBasicInfo, yakeenclient, typeof(personBasicInfo), typeof(YakeenClient));
            yakeenclient.NationalityCode = output.Result.personBasicInfo.nationalityCode;
            yakeenclient.ClientId = model.nin;
            yakeenclient.DateOfBirth = model.dateString;
            return yakeenclient;
        }

        private async Task<long> SaveYakeenClient(YakeenClient yakeenclient, CancellationToken token)
        {
            await _unitOfWork.YakeenClient.AddAsync(yakeenclient, token);
            await _unitOfWork.CompleteAsync(token);
            return yakeenclient.Id;
        }
        private async Task SaveLog(YakeenIntegration log, CancellationToken token)
        {
            var logEvent = new IntegrationLogEvent
            {
                Log = log
            };
            _mediator.Publish(logEvent, new CancellationToken());

            //await _unitOfWorkLog.YakeenIntegration.AddAsync(log,token);
            //await _unitOfWorkLog.CompleteAsync(token);
        }

        private void SetOutputSuccessData(BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output, YakeenClient yakeenclient)
        {
            output.ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success;
            output.Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO()
            {
                personBasicInfo = output.Result.personBasicInfo,
                personIdInfo = output.Result.personIdInfo,
            };
            output.Result.personIdInfo.Id = (int)yakeenclient.Id;
        }
        private void SetOutputWithNonExpiredYakeenData(YakeenClient yakeendata, BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> output)
        {
            var Personinfo = Mapper.MapperObject.Mapper.Map<PersonIdInfo>(yakeendata);
            var personbasicinfo = Mapper.MapperObject.Mapper.Map<personBasicInfo>(yakeendata);
            output.Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO()
            {
                personBasicInfo = personbasicinfo,
                personIdInfo = Personinfo
            };
            output.Result.YakeenClientId = yakeendata.Id;
        }
        private bool YakeenDataIsExpired(YakeenClient yakeendata)
        {
            return (DateTime.Now - yakeendata.CreateDate).TotalDays > _settings.Settings.YakeenExpiryData;
        }
        private bool YakeenAddressIsExpired(YakeenAddress yakeendata)
        {
            return (DateTime.Now - yakeendata.CreateDate).TotalDays > _settings.Settings.YakeenExpiryData;
        }
        #endregion

    }
}
