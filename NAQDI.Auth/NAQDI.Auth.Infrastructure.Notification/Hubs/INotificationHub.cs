namespace CREDIT.Auth.Infrastructure.Notification.Hubs
{
    public interface INotificationHub
    {
        Task DisplayMessage(string message);
    }

}
