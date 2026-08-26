using CREDIT.Auth.Core.Dto.Tickets;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.UseCases
{
    //public class TicketService:ITicketService
    //{
       
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly ApplicationUserManager _userManager;


    //    public TicketService(IUnitOfWork unitOfWork, GlobalInfo globalInfo  , ApplicationUserManager userManger
    //        )
    //    {
             
    //        this._unitOfWork = unitOfWork;
    //        this._globalInfo = globalInfo;
    //        this._userManager = userManger; 
    //    }

    //    public async Task<CreateUserTicketOutputDto> CreateUserTicket(CreateUserTicketInputDto model, CancellationToken token)
    //    {
    //        var output = new CreateUserTicketOutputDto();

    //        var user = await _userManager.GetUserByIdAsync(_globalInfo.UserId);
    //        if (user == null)
    //            throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

    //        var usrTicket =   UserTicket.Create
    //        (
    //            UserDescription : model.UserDescription,
    //            CreateDate : DateTime.Now,
    //            CreateUser : user.Id,
    //            Status : TicketStatusEnum.Pending,
    //            CreateUserName : user.UserName,
    //            TicketTypeId : model.TicketTypeId.Value
    //        );
    //        await _unitOfWork.UserTickets.AddAsync(usrTicket,token);
    //        await _unitOfWork.CompleteAsync(token);
    //        output.Status = true;
    //        return output;
    //    }

    //    public async Task<ICollection<GetTicketTypeOutPutDto>> GetAllTicketTypes(  CancellationToken token)
    //    {
    //        var tickettypes = Mapper.MapperObject.Mapper.Map<List<GetTicketTypeOutPutDto>>(await _unitOfWork.ticketType.GetAllAsync(token));
    //        return tickettypes;
    //    }

    //    public async Task<ICollection<GetAllUserTicketsOutputDto>> GetAllUserTickets(CancellationToken token)
    //    {

    //        var tickets = Mapper.MapperObject.Mapper.Map<List<GetAllUserTicketsOutputDto>>(await _unitOfWork.UserTickets.GetAllUserTickets(_globalInfo.UserId, token));
    //        return tickets;
    //    }

    //}
}
