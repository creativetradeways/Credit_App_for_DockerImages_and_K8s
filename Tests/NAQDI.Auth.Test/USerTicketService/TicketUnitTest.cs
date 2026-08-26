using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using CREDIT.Auth.Application.Services.Ticket.Queries.CreateUserTicket;
using CREDIT.Auth.Application.Services.Ticket.Queries.GetAllUserTickets;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Enum;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CREDIT.Auth.Test.Mock;

namespace CREDIT.Auth.Test.USerTicketService
{
    public class TicketUnitTest
    {
        private Mock<IUnitOfWork> _unitOfWork;
        private Mock<GlobalInfo> _globalInfo;
        private ApplicationUserManager _userManger;

        public TicketUnitTest()
        {
            _globalInfo = new Mock<GlobalInfo>();
            _unitOfWork = MockAuthUnitOfWorkWrapper.GetMock();
            var userRepositoryMock = new Mock<IUserTicketRepository>();

            var store = new Mock<IUserStore<ApplicationUser<string>>>();
            var options = new Mock<IOptions<IdentityOptions>>();
            var passwordHasher = new Mock<IPasswordHasher<ApplicationUser<string>>>();
            var userValidators = new Mock<IEnumerable<IUserValidator<ApplicationUser<string>>>>();
            var passwordValidators = new Mock<IEnumerable<IPasswordValidator<ApplicationUser<string>>>>();
            var keyNormalizer = new Mock<ILookupNormalizer>();
            var errors = new Mock<IdentityErrorDescriber>();
            var services = new Mock<IServiceProvider>();
            var logger = new Mock<ILogger<UserManager<ApplicationUser<string>>>>();
            options.Setup(o => o.Value).Returns(new IdentityOptions());

            var userStore = store.Object as UserStore<ApplicationUser<string>, ApplicationRole<string>, NAQDIAuthContext, string, IdentityUserClaim<string>,
                    IdentityUserRole<string>, IdentityUserLogin<string>, IdentityUserToken<string>, IdentityRoleClaim<string>>;

            //_userManger = new ApplicationUserManager(userStore, options.Object);
        }

        //[Fact]
        //public async Task GetAllUserTicketsTest()
        //{
        //    var userManager = _userManger;

        //    var add_handler = new CreateUserTicketCommandHandler(_unitOfWork.Object, _globalInfo.Object, userManager);
        //    var add_command = new CreateUserTicketCommand(new Core.Dto.Tickets.CreateUserTicketInputDto
        //    {
        //        TicketTypeId = 1,
        //        Status = Core.Enum.TicketStatusEnum.Pending,
        //        UserDescription = "test ticket"
        //    });
        //    var add_result = await add_handler.Handle(add_command, CancellationToken.None);


        //    var handler = new GetAllUserTicketsQueryHandler(_unitOfWork.Object, _globalInfo.Object);
        //    var command = new GetAllUserTicketsQuery();

        //    // Act
        //    var result = await handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    Assert.Equal(result.Count, 1);

        //}
    }
}
