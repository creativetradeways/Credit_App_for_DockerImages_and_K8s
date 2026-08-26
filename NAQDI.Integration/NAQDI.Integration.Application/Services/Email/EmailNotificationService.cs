using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Entities.Integeration.Notification;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Data;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CREDIT.Integration.Application.Services.Email
{
    public class EmailNotificationService : IEmailNotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMailSender _mailSender;
        private readonly IMailCreator _mailCreator;

        private static System.Timers.Timer _timer;
        private static bool _isRunning = false;
        IApplicationBuilder _app;

        public EmailNotificationService(
            IUnitOfWork unitOfWork,
            IMailSender mailSender,
            IMailCreator mailCreator )
        {
            _unitOfWork = unitOfWork; 
            _mailCreator = mailCreator;
            _mailSender = mailSender;
        }

        public async Task<bool> SendEmail(SendEmailInput model, CancellationToken token)
        {
            Serilog.Log.Information("Email model: " + JsonSerializer.Serialize(model));

            try
            {
                string subject = _mailCreator.CreateMailSubject(token, model.Method).Result;

                string mailBody = _mailCreator.CreateMailBody(token, model).Result;

                //if (model.Method == EN_MailMethodsEnum.TicketAssigned || model.Method == EN_MailMethodsEnum.TicketClosed)
                //{
                //    mailBody = _mailCreator.CreateMailBodyForTickets(token, model).Result;
                //}
                //else
                //{
                    //mailBody = _mailCreator.CreateMailBody(token, model).Result;
                //}

                bool isSent = await _mailSender.SendMailAsync(model.To, mailBody, subject, CancellationToken.None);

                await SaveToDB(model, mailBody, subject, isSent, token);

                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Information("OS: Email Sending Exception is " + ex.InnerException);
                return false;
            }

        }

        private async Task SaveToDB(SendEmailInput model, string mailBody, string subject, bool isSent, CancellationToken token)
        {
            var email = new EmailNotification
            {
                ClientId = model.ClientId,
                CreateDate = DateTime.Now,
                UserId = model.UserId,
                Email = model.To,
                EmailBody = mailBody,
                EmailSubject = subject,
                IsSent = isSent,
                ProductTypeId = model.ProductTypeId,

            };

            if(isSent)
                email.SentDate = DateTime.Now;

            await _unitOfWork.EmailNotification.AddAsync(email, token);
            await _unitOfWork.CompleteAsync(token);
        }       
    }
}