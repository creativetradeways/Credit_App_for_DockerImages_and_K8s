using AutoMapper;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Lookup.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Application.DTO.Dto.Statistics.Output;
using CREDIT.Auth.Core.Entities.Integeration.Notification;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.Sayarah;
using CREDIT.Core.Dto.Notification.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using CREDIT.Core.Entities.CREDIT.Funding.Credit;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.NQDI.Statistics;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using Org.BouncyCastle.Math.EC.Rfc7748;
using System;
using System.Globalization;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CREDIT.AutoLeasing.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AdditionalDriver, AdditionalDriverInputDto>().ReverseMap();

            CreateMap<GetNotificationOutput, Notification>().ReverseMap();

            CreateMap<GetJobSectorOutputDto, JobSector>();
            CreateMap<JobSector, GetJobSectorOutputDto>();
            CreateMap<JobSector, LookupOutputDto>().ReverseMap();
            CreateMap<DwellingType, LookupOutputDto>().ReverseMap();



            CreateMap<DwellingType, GetDwellingTypeOutputDto>().ReverseMap();

            CreateMap<GetProviderListOutputDto, Provider>().ReverseMap();

            CreateMap<FundingResponse, FundingResponseDto>().ReverseMap();

            CreateMap<GetFundingOutputDto, FundingResponseDto>().ReverseMap();
             


            CreateMap<FundingRequestDto, InquiryRequest>()
                   .ForMember(dest => dest.JobSectorCode, src => src.MapFrom(x => x.JobSector))
                   .ForMember(dest => dest.ProductTypeId, src => src.MapFrom(x => x.ProductTypes)).ReverseMap()
                   .ForMember(dest => dest.QuotationPDF, opt => opt.Ignore());

            CreateMap<FundingResponse, GetActiveFundingRequestsOutputDto>().ReverseMap();
            CreateMap<FundingResponse, FundingResponseDto>().ReverseMap();


            CreateMap<FinalApprovalRequestDto, FinalApprovalRequest>().ReverseMap();

            CreateMap<FinalApprovalResponse, FinalApprovalResponseDto>().ReverseMap();

            CreateMap<InitInquiryOutputDto, InquiryRequest>().ReverseMap();

            CreateMap<InitialFundingRequestDto, InquiryRequest >()
                .ForMember(dest => dest.JobSectorCode, opt => opt.MapFrom(src => src.JobSector))
                .ForMember(dest => dest.QuotationPdf, opt => opt.Ignore());

            CreateMap<InquiryRequest, InitialFundingRequestDto >()
                .ForMember(dest => dest.JobSector, opt => opt.MapFrom(src => src.JobSector.Id));

            CreateMap<InitialFundingRequestDto, InitialFundingRequest>().ReverseMap();
            CreateMap<FundingResponse, InitialFundingResponseDto>().ReverseMap();
            CreateMap<GetInitialFundingOutputDto, InitialFundingResponseDto>().ReverseMap();            
            CreateMap<GetAllInitialFundingOutputDto, InitialFundingResponseDto>().ReverseMap();

            CreateMap<GetAllFinalFundingOutputDto, FundingResponseDto>().ReverseMap();
            CreateMap<FinalApprovalRequest, InquiryRequest>().ReverseMap();

            CreateMap<GetProviderListOutputSmallDto, GetProviderListOutputSmallDto>().ReverseMap();
            CreateMap<GetProviderListOutputSmallDto, Provider>().ReverseMap();

            CreateMap<FinalApprovalRequest, User>()
                .ForMember(dest => dest.UserName, src => src.MapFrom(x => x.CreateUserName))
                .ForMember(dest => dest.PhoneNumber, src => src.MapFrom(x => x.MobileNumber))
                .ForMember(dest => dest.Email, src => src.MapFrom(x => x.Email))
                .ForMember(dest => dest.Id, src => src.MapFrom(x => x.UserId))
                .ForMember(dest => dest.Id, src => src.MapFrom(x => x.CreateUser)).ReverseMap();

            CreateMap<FinalApprovalRequest, FundingIban>().ReverseMap();

            CreateMap<FinalApprovalRequest, Provider>()
                 .ForMember(dest => dest.Key, src => src.MapFrom(x => x.Key))
                 .ForMember(dest => dest.Id, src => src.MapFrom(x => x.ProviderId))
                 .ForMember(dest => dest.NameEn, src => src.MapFrom(x => x.ProviderName)).ReverseMap();


            CreateMap<UserVehcile, FundingResponse>().ReverseMap();

            CreateMap<YakeenInfoRequestModel, InitInquiryInputDto>()
                .ForMember(dest => dest.ClientDateOfBirth, src => src.MapFrom(x => x.BirthDate)).ReverseMap();

            CreateMap<InitInquiryOutputDto, DakhleeResponseModel>().ReverseMap();

            CreateMap<YakeenAddressResponseModel, InquiryRequest>().ReverseMap();
            CreateMap<YakeenClientInfoResponseModel, InquiryRequest>().ReverseMap();

            CreateMap<DakhleeResponseModel, InquiryRequest>().ReverseMap();
			
            // DakhleeClient -> DakhleeResponseModel mapping with custom decimal/DateTime parsing
            CreateMap<DakhleeClient, DakhleeResponseModel>()
                .ForMember(dest => dest.BasicWage, opt => opt.MapFrom(src => ParseDecimal(src.BasicWage)))
                .ForMember(dest => dest.HousingAllowance, opt => opt.MapFrom(src => ParseDecimal(src.HousingAllowance)))
                .ForMember(dest => dest.OtherAllowance, opt => opt.MapFrom(src => ParseDecimal(src.OtherAllowance)))
                .ForMember(dest => dest.BasicSalary, opt => opt.MapFrom(src => ParseDecimal(src.BasicSalary)))
                .ForMember(dest => dest.TotalAllownces, opt => opt.MapFrom(src => ParseDecimal(src.TotalAllownces)))
                .ForMember(dest => dest.TotalDeductions, opt => opt.MapFrom(src => ParseDecimal(src.TotalDeductions)))
                .ForMember(dest => dest.NetSalary, opt => opt.MapFrom(src => ParseDecimal(src.NetSalary)))
                .ForMember(dest => dest.PayMonth, opt => opt.MapFrom(src => src.PayMonth ?? string.Empty))
                .ForMember(dest => dest.AgencyEmploymentDate, opt => opt.MapFrom(src => ParseDateTime(src.AgencyEmploymentDate)))
                .ForMember(dest => dest.WorkingMonths, opt => opt.MapFrom(src => ParseInt(src.WorkingMonths)));
            
            // Reverse mapping: DakhleeResponseModel -> DakhleeClient (used for mock/test data)
            CreateMap<DakhleeResponseModel, DakhleeClient>()
                .ForMember(dest => dest.BasicWage, opt => opt.MapFrom(src => src.BasicWage.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.HousingAllowance, opt => opt.MapFrom(src => src.HousingAllowance.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.OtherAllowance, opt => opt.MapFrom(src => src.OtherAllowance.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.BasicSalary, opt => opt.MapFrom(src => src.BasicSalary.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.TotalAllownces, opt => opt.MapFrom(src => src.TotalAllownces.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.TotalDeductions, opt => opt.MapFrom(src => src.TotalDeductions.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.NetSalary, opt => opt.MapFrom(src => src.NetSalary.ToString(CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.PayMonth, opt => opt.MapFrom(src => src.PayMonth ?? "0"))
                .ForMember(dest => dest.AgencyEmploymentDate, opt => opt.MapFrom(src => src.AgencyEmploymentDate != default(DateTime) 
                    ? src.AgencyEmploymentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) 
                    : string.Empty))
                .ForMember(dest => dest.WorkingMonths, opt => opt.MapFrom(src => src.WorkingMonths.ToString()));

			CreateMap<SubmitInquiryInputDto, InquiryRequest>()
				.ForMember(dest => dest.DateOfJoiningWork,
					opt => opt.MapFrom(src =>
						string.IsNullOrWhiteSpace(src.DateOfJoiningWork)
							? default(DateTime)
							: DateTime.ParseExact(src.DateOfJoiningWork, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None)
					))
				.ReverseMap()
				.ForMember(dest => dest.DateOfJoiningWork,
					opt => opt.MapFrom(src =>
						src.DateOfJoiningWork != default(DateTime)
							? src.DateOfJoiningWork.ToString("dd-MM-yyyy") 
							: null
					));

			CreateMap<FundingRequest, GetFundingInputDto>().ReverseMap();

            CreateMap<FundingIban, SubmitInquiryInputDto>().ReverseMap();
            CreateMap<YakeenInfoRequestModel, InquiryRequest>().ReverseMap();
            CreateMap<ApprovementQueue, FundingResponse>().ForMember(dest => dest.ProviderName,
                    src => src.MapFrom(x => x.Key))
                .ForMember(x => x.Id, opt => opt.Ignore()).ReverseMap();

            CreateMap<FundingRequest, GetInitialFundingInputDto>().ReverseMap();

            CreateMap<UserVehcile, ProductDeliverNotificationInputDto>().ReverseMap();
            CreateMap<UserVehcile, ExtractingPlateInputDto>().ReverseMap();
            CreateMap<UserVehcile, CarDeliverdInputDto>().ReverseMap();

            CreateMap<FundingFees, FundingFeesDto>().ReverseMap();
            CreateMap<FinalApprovalFees, FinalApprovalFeesDTO>().ReverseMap();

            CreateMap<YakeenInfoRequestModel, SubmitInquiryInputDto>().ForMember(dest => dest.ClientDateOfBirth,
                    src => src.MapFrom(x => x.BirthDate))
                .ReverseMap();

            CreateMap<FundingIban, SubmitIBANInputDto>().ReverseMap();


            CreateMap<InquiryRequest, UpdateInitialFundingInputDto>().ReverseMap();
            CreateMap<InitialFundingRequest, UpdateInitialFundingInputDto>()
                .ReverseMap();


            CreateMap<AttachmentNotificationRequest, RequestAttachmentsInputDto>().ReverseMap();
            CreateMap<AttachmentToUpload, AttachmentToUploadByClientDto>().ReverseMap();
            CreateMap<RequestedProviderAttachment, AttachmentToUploadByClientOutPut>().ReverseMap();
            CreateMap<GetAttachmentNotificationOutputDto, AttachmentToUpload>().ReverseMap();

            CreateMap<UserUploadedAttachment, UploadAttachmentInputDto>().ForMember(dest => dest.AttachmentCode,
                    src => src.MapFrom(x => x.AttachmentFormatCode)).ForMember(dest => dest.FileName,
                    src => src.MapFrom(x => x.AttachmentName)).ForMember(dest => dest.FileName,
                    src => src.MapFrom(x => x.AttachmentPath)).ReverseMap();

            CreateMap<DakhleeResponseModel, FundingRequestDto>().ReverseMap()
                .ForMember(dest => dest.JobSectorCode, src => src.MapFrom(x => x.JobSector));


            CreateMap<GetInitialFundingOutputDto, FundingResponse>().ReverseMap();
            CreateMap<CheckoutFundingOutputDto, FundingResponse>().ReverseMap();
            CreateMap<GetFundingOutputDto, FundingResponse>().ReverseMap();
            CreateMap<FundingResponse, GetFundingOutputDto>()
             .ForMember(dest => dest.Key, src => src.MapFrom(x => x.Provider.Key)).ReverseMap();
            CreateMap<personBasicInfo, InquiryRequest>()
                .ForMember(dest => dest.MiddleNameEn, src => src.MapFrom(x => x.fatherNameT))
                .ForMember(dest => dest.LastNameEn, src => src.MapFrom(x => x.familyNameT))
                .ForMember(dest => dest.FirstNameEn, src => src.MapFrom(x => x.firstNameT))
                .ReverseMap();
            
            CreateMap<PersonIdInfo, InquiryRequest>()

                .ForMember(dest => dest.ClientIdIssuePlace, src => src.MapFrom(x => x.idIssuePlaceDescEN))

                .ForMember(dest => dest.ClientDateOfBirth, src => src.MapFrom(x => x.DateOfBirth))
                .ForMember(dest => dest.ClientIdExpiryDate, src => src.MapFrom(x => x.idExpirationDate));

            CreateMap<YakeenAddress, FinalApprovalRequestDto>().ReverseMap();

            CreateMap<InquiryRequest, InitialFundingRequest>()
                 .ForMember(dest => dest.Id, act => act.Ignore())
                 .ForMember(dest => dest.JobSector, act => act.Ignore());

            CreateMap<DakhleeClient, InquiryRequest>()
              //.ForMember(dest => dest.Allowances, src => src.MapFrom(x => x.TotalAllownces))
              .ForMember(dest => dest.BasicMonthlySalary, src => src.MapFrom(x => x.BasicSalary))
              .ForMember(dest => dest.Mortgage, src => src.MapFrom(x => x.TotalDeductions))
              .ForMember(dest => dest.ClientId, opt => opt.Ignore())
              .ForMember(dest => dest.ClientDateOfBirth, opt => opt.Ignore())
              .ReverseMap();

            CreateMap<DakhleeClient, ClientSalary>().ReverseMap();


            CreateMap<SayarahResponse, CarInformationResponseDto>().ReverseMap();
            CreateMap< VehicleDetailDto, VehicleDetail>()
                  .ForMember(dest => dest.VehicleMakerCode, src => src.MapFrom(x=> Convert.ToInt32 (x.VehicleMakerCode)))
                  .ForMember(dest => dest.VehicleModelCode, src => src.MapFrom(x => Convert.ToInt32(x.VehicleModelCode)))
                  .ForMember(dest => dest.VehicleMajorColorCode, src => src.MapFrom(x => Convert.ToInt32(x.VehicleMajorColorCode)))
                  .ForMember(dest => dest.VehicleBodyTypeCode, src => src.MapFrom(x => Convert.ToInt32(x.VehicleBodyTypeCode)))
                  .ForMember(dest => dest.VehicleRegPlaceCode, src => src.MapFrom(x => Convert.ToInt32(x.VehicleRegPlaceCode)))
                  .ForMember(dest => dest.VehicleMaker, opt => opt.Ignore())
                  .ForMember(dest => dest.VehicleModel, opt => opt.Ignore())
                  .ForMember(dest => dest.VehicleColor, opt => opt.Ignore())
                  .ForMember(dest => dest.VehicleBodyType, opt => opt.Ignore()) 

                .ReverseMap();


            CreateMap<CarInformationRequestDto, SayarahRequest>().ReverseMap();

            CreateMap<VehicleDetailOutputDto, VehicleDetailDto>().ReverseMap();

            CreateMap<VehicleDetail , VehicleDetailOutputDto>()
                  .ForMember(dest => dest.VehicleMaker, src => src.MapFrom(x=> x.VehicleMaker == null ?"" :  GlobalInfo.Lang == "ar" ? x.VehicleMaker.NameAr : x.VehicleMaker.NameEn))
                  .ForMember(dest => dest.VehicleModel, src => src.MapFrom(x => x.VehicleModel == null ? "" : GlobalInfo.Lang == "ar" ? x.VehicleModel.NameAr : x.VehicleModel.NameEn))
                  .ForMember(dest => dest.VehicleRegPlace, src => src.MapFrom(x=> x.City == null ? "" : GlobalInfo.Lang == "ar" ? x.City.NameAr : x.City.NameEn))
                  .ForMember(dest => dest.VehicleBodyType, src => src.MapFrom(x=>x.VehicleBodyType == null ? "" : GlobalInfo.Lang == "ar" ? x.VehicleBodyType.NameAr : x.VehicleBodyType.NameEn))
                  .ForMember(dest => dest.VehicleMajorColor, src => src.MapFrom(x=>x.VehicleColor == null ? "" : GlobalInfo.Lang == "ar" ? x.VehicleColor.NameAr : x.VehicleColor.NameEn))
                  .ForMember(dest => dest.VehicleIdType, src => src.MapFrom(x=>x.VehicleIdType == null ? "" : GlobalInfo.Lang == "ar" ? x.VehicleIdType.NameAr : x.VehicleIdType.NameEn))
                  .ForMember(dest => dest.VehicleFuel , src => src.MapFrom(x => x.VehicleFuel))
                  .ReverseMap(); 

            

            CreateMap<DakhleeClient, InquiryRequest>().ReverseMap();

            CreateMap<VehicleDetail, VehicleInformationDTO>()

                .ForMember(dest => dest.VehicleMajorColor, src => src.MapFrom(x => x.VehicleColor.NameEn))
                .ForMember(dest => dest.VehicleModel, src => src.MapFrom(x => x.VehicleModel.NameEn))
                .ForMember(dest => dest.VehicleMaker, src => src.MapFrom(x => x.VehicleMaker.NameEn))
                .ForMember(dest => dest.VehicleRegPlace, src => src.MapFrom(x => x.City.NameEn)).ReverseMap();

            CreateMap<VehicleSpecificationDto, VehicleSpecification>().ReverseMap();
            CreateMap<FundingResponseAttachment, AttachmentDto>().ReverseMap();

            CreateMap<FundingResponse, GetProfileFundingOutPutDto>()
              .ForMember(dest => dest.ProviderId, src => src.MapFrom(x => x.Provider.Id))
              .ForMember(dest => dest.Key, src => src.MapFrom(x => x.Provider.Key))
              .ReverseMap();

			CreateMap<MilitaryJobTitle, GetMilitaryJobTitleOutputDto>().ReverseMap();
			CreateMap<MilitaryJobTitle, LookupOutputDto>().ReverseMap();
            CreateMap<FundingFeesDto, FundingFeesOutputDto>().ReverseMap();
            CreateMap<FundingFeesDto, FundingFees>().ReverseMap();


            CreateMap<RequestStatisticsResult, RequestStatisticsResultOutput>()
                .ForMember(dest => dest.RequestsPerProduct, opt => opt.MapFrom(src => src.RequestsPerProduct))
                .ForMember(dest => dest.RequestsPerStatus, opt => opt.MapFrom(src => src.RequestsPerStatus));

        }

        /// <summary>
        /// Parses a string to decimal using InvariantCulture to handle values like "1500.0"
        /// </summary>
        private static decimal ParseDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "0")
                return 0m;

            // Trim whitespace
            value = value.Trim();
            if (string.IsNullOrWhiteSpace(value) || value == "0")
                return 0m;

            // Try parsing with InvariantCulture first (most common case)
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;

            // Try parsing with current culture as fallback
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out result))
                return result;

            // Remove common formatting characters and try again
            string cleanedValue = value
                .Replace(",", "")
                .Replace(" ", "")
                .Replace("SAR", "", StringComparison.OrdinalIgnoreCase)
                .Replace("ر.س", "")
                .Trim();

            if (!string.IsNullOrWhiteSpace(cleanedValue) && cleanedValue != "0")
            {
                if (decimal.TryParse(cleanedValue, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                    return result;

                if (decimal.TryParse(cleanedValue, NumberStyles.Any, CultureInfo.CurrentCulture, out result))
                    return result;
            }

            return 0m;
        }

        /// <summary>
        /// Parses a string to int using InvariantCulture
        /// </summary>
        private static int ParseInt(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "0")
                return 0;

            if (int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;

            return 0;
        }

        /// <summary>
        /// Parses a string to DateTime using "yyyy-MM-dd" format
        /// </summary>
        private static DateTime ParseDateTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return default(DateTime);

            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
                return result;

            return default(DateTime);
        }
    }
}
