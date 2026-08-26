using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SentNafathToUser
{
    public record SentNafathNotificationToUserQuery(
        string message, 
        string SessionId, 
        string clientId, 
        string infoId = "", 
        string infoDesc = "") : IRequest
    {
    }
}
