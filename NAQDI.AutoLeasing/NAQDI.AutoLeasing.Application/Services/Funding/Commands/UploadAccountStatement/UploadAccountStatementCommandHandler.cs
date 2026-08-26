using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands.CheckoutFunding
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
