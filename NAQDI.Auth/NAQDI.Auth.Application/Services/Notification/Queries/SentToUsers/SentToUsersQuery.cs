using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Ticket.Queries.SentToUsers
{
    public record SentToUsersQuery(string message_ar, string message_en, string[] userId, string infoId = "", string infoDesc = "") : IRequest
    {
    }
}
