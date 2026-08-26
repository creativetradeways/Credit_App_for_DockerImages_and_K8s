using AutoMapper;
using CREDIT.Integration.Application.Services.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Output;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Providers;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.BlackList;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using System.Globalization;

namespace CREDIT.Integration.Application.Mapper
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{


			CreateMap<YakeenClient, YakeenClientDTO>().ReverseMap();
			CreateMap<YakeenClient, YakeenClientInfoResponseModel>();
			CreateMap<YakeenClientInfoResponseModel, YakeenClient>();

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

			CreateMap<YakeenAddress, YakeenAddressResponseModel>();
			CreateMap<YakeenAddressResponseModel, YakeenAddress>();

			CreateMap<MobileVerificationResponseModel, MobileVerificationClient>().ReverseMap();
			CreateMap<MobileVerificationOutPutDTO, MobileVerificationClient>()
				.ForMember(dest => dest.ClientId, source => source.MapFrom(i => i.id))
				.ForMember(dest => dest.PhoneNumber, source => source.MapFrom(i => i.mobile))
				.ForMember(dest => dest.Status, source => source.MapFrom(i => i.isOwner))
				.ForMember(dest => dest.Id, opt => opt.Ignore());

			CreateMap<MobileVerificationClient, MobileVerificationOutPutDTO>()
				.ForMember(dest => dest.id, source => source.MapFrom(i => i.ClientId))
				.ForMember(dest => dest.mobile, source => source.MapFrom(i => i.PhoneNumber))
				.ForMember(dest => dest.isOwner, source => source.MapFrom(i => i.Status))
				.ForMember(dest => dest.referenceNumber, opt => opt.Ignore());

			//yakeen
			CreateMap<personBasicInfo, YakeenClient>().ReverseMap();
			CreateMap<PersonIdInfo, YakeenClient>()
				.ForMember(x => x.Id, opt => opt.Ignore())
				.ReverseMap();
			CreateMap<CREDIT.Integration.Core.Entities.Integeration.Yakeen.YakeenAddress,
				CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut.Address>().ReverseMap();
			//Dakhlee gosi
			CreateMap<EmploymentStatusInfo, DakhleeClient>()
				.ForMember(dest => dest.HousingAllowance, input => input.MapFrom(i => i.housingAllowance))
				.ForMember(dest => dest.IsActive, input => input.MapFrom(i => i.employmentStatus))
				.ForMember(dest => dest.WorkingMonths, input => input.MapFrom(i => i.workingMonths))
				.ForMember(dest => dest.FullName, input => input.MapFrom(i => i.fullName))
				.ForMember(dest => dest.BasicWage, input => input.MapFrom(i => i.basicWage))
				.ForMember(dest => dest.OtherAllowance, input => input.MapFrom(i => i.otherAllowance))
				.ForMember(dest => dest.EmployerName, input => input.MapFrom(i => i.employerName))
				.ReverseMap();
			//dakhlee government
			CreateMap<PayslipInfo, DakhleeClient>()
				.ForMember(dest => dest.TotalAllownces, input => input.MapFrom(i => i.totalAllownces))
				.ForMember(dest => dest.BasicSalary, input => input.MapFrom(i => i.basicSalary))
				.ForMember(dest => dest.NetSalary, input => input.MapFrom(i => i.netSalary))
				.ForMember(dest => dest.TotalDeductions, input => input.MapFrom(i => i.totalDeductions))
				.ForMember(dest => dest.PayMonth, input => input.MapFrom(i => i.payMonth))
				.ReverseMap();

			CreateMap<EmploymentInfo, DakhleeClient>()
				.ForMember(dest => dest.EmployeeJobNumber, input => input.MapFrom(i => i.employeeJobNumber))
				.ForMember(dest => dest.EmployeeJobTitle, input => input.MapFrom(i => i.employeeJobTitle))
				.ForMember(dest => dest.AgencyEmploymentDate, input => input.MapFrom(i => i.agencyEmploymentDate))
				.ReverseMap();

			CreateMap<BankInfo, DakhleeClient>()
				.ForMember(dest => dest.AccountNumber, input => input.MapFrom(i => i.accountNumber))
				.ForMember(dest => dest.BankName, input => input.MapFrom(i => i.bankName))
				.ForMember(dest => dest.BankCode, input => input.MapFrom(i => i.bankCode))
				.ReverseMap();

			CreateMap<EmployerInfo, DakhleeClient>()
				.ForMember(dest => dest.AgencyName, input => input.MapFrom(i => i.agencyName))
				.ForMember(dest => dest.AgencyCode, input => input.MapFrom(i => i.agencyCode))
				.ReverseMap();

			CreateMap<PersonalInfo, DakhleeClient>()
						  .ForMember(dest => dest.EmployeeNameAr, input => input.MapFrom(i => i.employeeNameAr))
						  .ForMember(dest => dest.EmployeeNameEn, input => input.MapFrom(i => i.employeeNameEn))
						  .ReverseMap();

			CreateMap<SendNafathResponseModel, NafathRequest>().ReverseMap();

			CreateMap<NafathRequest, RetriveRequestStatusResponseModel>().ReverseMap();
			CreateMap<BlackListServiceRequest, BlackListRequestModel>().ReverseMap();

			#region Lean

			CreateMap<LeanIbanVerificationResponse, LeanIbanVerification>()
				.ForMember(dest => dest.IbanOwnershipVerified, opt => opt.MapFrom(src => src.Verifications.IbanOwnershipVerified))
				.ForMember(dest => dest.AccountHolderName, opt => opt.MapFrom(src => src.Verifications.AccountHolderName))
				.ForMember(dest => dest.SwiftCode, opt => opt.MapFrom(src => src.Verifications.SwiftCode))
				.ForMember(dest => dest.BankCode, opt => opt.MapFrom(src => src.Verifications.BankCode))
				.ForMember(dest => dest.BankNameEn, opt => opt.MapFrom(src => src.Verifications.BankName.English))
				.ForMember(dest => dest.BankNameAr, opt => opt.MapFrom(src => src.Verifications.BankName.Arabic))
				.ForMember(dest => dest.AccountStatus, opt => opt.MapFrom(src => src.Verifications.AccountStatus))
				.ForMember(dest => dest.VerificationMethod, opt => opt.MapFrom(src => src.Verifications.VerificationMethod))
				.ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Timestamp))
				.ForMember(dest => dest.LeanResultsId, opt => opt.MapFrom(src => src.ResultsId))
				// These values don't exist in the source directly, so set to null or ignore
				.ForMember(dest => dest.Iban, opt => opt.Ignore())
				.ForMember(dest => dest.IdentificationNumber, opt => opt.Ignore())
				.ForMember(dest => dest.Id, opt => opt.Ignore()) 
				.ReverseMap();

			#endregion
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
