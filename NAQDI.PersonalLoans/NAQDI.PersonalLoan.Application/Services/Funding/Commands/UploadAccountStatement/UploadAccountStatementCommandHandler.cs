using MediatR;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.CheckoutFunding
{
    public class UploadAccountStatementCommandHandler : IRequestHandler<UploadAccountStatementCommand, UploadAccountStatementOutputDto>
    {  
        public UploadAccountStatementCommandHandler( )
        { 
        }
        public async Task<UploadAccountStatementOutputDto> Handle(UploadAccountStatementCommand request, CancellationToken token)
        {
            throw new NotImplementedException();
        }      

    }
}
