namespace OnlineShop.Application.Helper.interfaces;

public interface IEmailService
{
    Task SendConfirmationEmailAsync(string email, CancellationToken ct);
    Task<bool> ConfirmEmailAsync(string email, string code, CancellationToken ct);
    Task SendResetPasswordEmailAsync(string email, CancellationToken ct);
    Task<bool> ConfirmCodeforChangingEmailAsync(string email,string code, CancellationToken ct);
}