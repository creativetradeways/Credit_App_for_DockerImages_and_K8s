using Credit.Shared.Helpers;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;
using CREDIT.Core;
using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.InitAccountCreation;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.InitAccountCreation
{

    public class InitAccountCreationCommandHandler : IRequestHandler<InitAccountCreationCommand, AccountCreationDTO>
    {
         
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo; 
        private readonly IDakhleeService _dakhleeService;
        private readonly IUtilities _utilities; 
        private readonly AppSettingsConfiguration _settings;
        public InitAccountCreationCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo, 
            IDakhleeService dakhleeService,
            IUtilities utilities,
            AppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo; 
            _dakhleeService = dakhleeService;
            _utilities = utilities; 
            _settings = settings;
        }
        public async Task<AccountCreationDTO> Handle(InitAccountCreationCommand request, CancellationToken token)
        {
            var output = new AccountCreationDTO();
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                var dakhleeClientOutput = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
                if (!(dakhleeClientOutput == null))
                {
                    user.DakhleeClientId = (int)dakhleeClientOutput.Id;
                    if (dakhleeClientOutput.IsGoverment == true)
                    {
                        output.Allowances = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.TotalAllownces);
                        output.BaiscMonthlySalary = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.BasicSalary);
                        output.JobSectorCode = 1;
                    }
                    else
                    {
                      //  output.Allowances = (dakhleeClientOutput.OtherAllowance.HasValue || dakhleeClientOutput.HousingAllowance.HasValue) ? (dakhleeClientOutput.OtherAllowance + dakhleeClientOutput.HousingAllowance) : null;
                     //   output.BaiscMonthlySalary = dakhleeClientOutput.BasicWage.HasValue ? dakhleeClientOutput.BasicWage : null;
                        var otherAllowance = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.OtherAllowance);
                        var housingAllowance = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.HousingAllowance);
                        output.Allowances = (otherAllowance > 0 || housingAllowance > 0) ? (otherAllowance + housingAllowance) : null;
                        var basicWage = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.BasicWage);
                        output.BaiscMonthlySalary = basicWage > 0 ? basicWage : null;
                        output.JobSectorCode = 2;
                    }
                }
                output.ReferenceID = _utilities.GetNewReferenceId();
                output.ClientID = request. input.ClientId;
                output.ClientDateOfBirth = request.input.ClientDateOfBirth;
            }
            return output;
        }
    }
}
