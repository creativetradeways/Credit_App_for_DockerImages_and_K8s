using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Enum;
using CREDIT.Core.Notifications;
using CREDIT.Core.UnitOfWork;

namespace CREDIT.Application.Reminders
{
	public class WeeklyPendingFundingReminderJob
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IEmailNotification _emailSender;
		private readonly IProviderUserManager _providerUserManager;
		private readonly AppSettingsConfiguration _settings;

		public WeeklyPendingFundingReminderJob(
			IUnitOfWork unitOfWork,
			IEmailNotification emailSender,
			IProviderUserManager providerUserManager,
			AppSettingsConfiguration settings)
		{
			_unitOfWork = unitOfWork;
			_emailSender = emailSender;
			_providerUserManager = providerUserManager;
			_settings = settings;
		}
		public async Task Execute(CancellationToken token = default)
		{
			if (!(_settings.WeeklyLoanRequestsReminderSettings?.IsEnabled ?? false))
				return;

			var pendingRequests = await _unitOfWork.ApprovementQueue.GetPendingFundingRequests(token);

			var groupedByProvider = pendingRequests
				.GroupBy(r => r.ProviderId);
			
			foreach (var group in groupedByProvider)
			{
				var providerId = group.Key;

				var provider = await _unitOfWork.Provider.GetById(providerId, token);
				if (provider == null) continue;

				var providerUsers = await _providerUserManager.GetDashboardProviderUsers(providerId);
				if (providerUsers == null || !providerUsers.Any()) continue;

				int pendingCount = group.Count();

				foreach (var providerUser in providerUsers)
				{
					var reminderEmail = SendEmailInput.Create(
						
						DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
						MailMethodsEnum.PendingRequestReminder,
						provider.Key,
						" ", // No quotation number
						providerUser.Email,
						CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.PersonalLoan.ToString()),
						providerUser.Id,
						providerUser.ClientId,
						(int)ProductTypeEnum.PersonalLoan
					);
					reminderEmail.PendingCount = pendingCount.ToString();
					await _emailSender.SendMailAsync(reminderEmail, token);
				}
			}
		}
	}
}

