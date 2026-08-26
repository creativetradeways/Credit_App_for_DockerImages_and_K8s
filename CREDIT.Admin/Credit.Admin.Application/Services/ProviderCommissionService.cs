using Credit.Admin.Application.Dto.Provider;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Auth.Core.Enum;
using CREDIT.Core;
using CREDIT.Core.Dto.NQDI.Provider;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using NQDI.Admin.Application.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services
{
    public class ProviderCommissionService : IProviderCommissionService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettings;
        public ProviderCommissionService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration appSettings)
        {
            this.unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }
        public async Task<PagingResultDto<ProviderCommissionDto>> GetAll(ProviderCommissionPagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = new PagingResultDto<ProviderCommissionDto>();
            List<ProviderCommissionDto> ProviderDto = await GetAllData(pagingInputDto, token);
            result.Total = ProviderDto.Count;
            if (ProviderDto != null && ProviderDto.Count > 0)
                result.Result = ProviderDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
            return result;
        }
        public async Task<ProviderCommissionDto> ActivateDeactivate(long id, CancellationToken token)
        {
            if (globalInfo.UserTypeId != (int)UserTypeEnum.CreditAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);
            ProviderCommissionDto providerCommissionDto = new ProviderCommissionDto();
            var Provider = await this.unitOfWork.ProviderCommission.GetById(id, token);
            Provider.IsActive = Provider.IsActive ? false : true;
            await unitOfWork.CompleteAsync(token);
            providerCommissionDto = Mapper.MapperObject.Mapper.Map<ProviderCommissionDto>(Provider);
            return providerCommissionDto;
        }
        public async Task<ProviderCommissionDto> Update(ProviderCommissionDto providerCommissionDto, CancellationToken token)
        {
            if (globalInfo.UserTypeId != (int)UserTypeEnum.CreditAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);
            ProviderCommissionDto ProviderDto = new ProviderCommissionDto();
            var providerCommission = await this.unitOfWork.ProviderCommission.GetById(providerCommissionDto.Id, token);
            providerCommission.UpdateUserName= globalInfo.UserName;
            Mapper.MapperObject.Mapper.Map(providerCommissionDto, providerCommission, typeof(ProviderCommissionDto), typeof(ProviderCommission));
            await unitOfWork.CompleteAsync(token);
            providerCommissionDto = Mapper.MapperObject.Mapper.Map<ProviderCommissionDto>(providerCommission);
            return providerCommissionDto;
        }
        public async Task<bool> SaveData(ProviderCommissionDto pageInformations, CancellationToken token)
        {
            if (globalInfo.UserTypeId != (int)UserTypeEnum.CreditAdminUser)
                throw new AppException(ExceptionEnum.UserMustBeAdmin);

            {
                var providerCommission = new ProviderCommission
                {
                    ProviderId = pageInformations.ProviderId,
                    AmountFrom = pageInformations.AmountFrom,
                    AmountTo = pageInformations.AmountTo,
                    CommissionTypeId = pageInformations.CommissionTypeId,
                    IsActive = pageInformations.IsActive.ToLower() == "active" ? true : false,
                    ProductId = pageInformations.ProductId,
                    CreateUserName = globalInfo.UserName,
                    Commission = pageInformations.Commission
                };
                await unitOfWork.ProviderCommission.AddAsync(providerCommission, token);
            }
            await unitOfWork.CompleteAsync(token);
            return true;
        }
        private async Task<List<ProviderCommissionDto>> GetAllData(ProviderCommissionPagingInputDto pagingInputDto, CancellationToken token)
        {
            List<ProviderCommissionDto> ProviderDto = new List<ProviderCommissionDto>();
            var PersonalLoanProviders = await this.unitOfWork.ProviderCommission.GetAllAsync(pagingInputDto, token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<List<ProviderCommissionDto>>(PersonalLoanProviders.Item1);
            return ProviderDto;
        }

        public async Task<List<ProductType>> GetAllProductTypes(CancellationToken token)
        {
            List<ProductType> ProductTypeDto = await this.unitOfWork.ProductType.GetAllAsync(token);
            return ProductTypeDto;
        }

        public async Task<List<CommissionType>> GetAllCommissionTypes(CancellationToken token)
        {
            List<CommissionType> CommissionTypeDto = await this.unitOfWork.CommissionType.GetAllAsync(token);
            return CommissionTypeDto;
        }

        public async Task<List<ProviderCommissionDto>> GetProviderCommissionById(long providerId, CancellationToken token)
        {
            List<ProviderCommissionDto> ProviderDto = new List<ProviderCommissionDto>();
            var result = await this.unitOfWork.ProviderCommission.GetByProviderId(providerId, token);
            ProviderDto = Mapper.MapperObject.Mapper.Map<List<ProviderCommissionDto>>(result);
            return ProviderDto;
        }

    }
}
