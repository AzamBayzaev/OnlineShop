namespace OnlineShop.Application.Helper.interfaces;

public interface IMimeKitService
{
    Task SendEmailAsync(string email, string subject, string htmlbody,CancellationToken ct = default);

}