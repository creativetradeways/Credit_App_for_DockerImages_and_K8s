//using System.Net.Mail;
using MailKit.Net.Smtp;
using MimeKit;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Integration.Application.Services.Email
{
    public class MailSender : IMailSender
    {
        private readonly Core.AppSettingsConfiguration appSettings; 
        public MailSender(Core.AppSettingsConfiguration mailSetting)
        {
            appSettings = mailSetting;
        }
        public async Task<bool> SendMailAsync(string to, string body, string subject, CancellationToken token)
        {
            var settings = appSettings.MailSettings;
            if (settings.Mail == null || settings.Mail == "" || settings.Password == null || settings.Host == null || settings.Port == 0)
                return false;
            try
            {

                var email = new MimeMessage();
                email.Sender = MailboxAddress.Parse(appSettings.MailSettings.Mail);
                email.To.Add(MailboxAddress.Parse(to));
                email.Subject = subject;

                var builder = new BodyBuilder();
                builder.HtmlBody = body;
                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                smtp.Connect(appSettings.MailSettings.Host, appSettings.MailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                smtp.Authenticate(appSettings.MailSettings.Mail, appSettings.MailSettings.Password);
                await smtp.SendAsync(email,token );
                smtp.Disconnect(true);
                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());
                Serilog.Log.Information("OS: Email Sending error is ", ex.ToString());
                return false;
            }
        }

    }
}
