using MailKit;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Security;
using OnlineShop.Application.Helper.interfaces;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace OnlineShop.Infrastucture.Email;

public class MimeKitService : IMimeKitService
{
    private readonly EmailOption _option;

    public MimeKitService(IOptions<EmailOption> option)
        => _option = option.Value ?? throw new ArgumentNullException(nameof(option));

    public async Task SendEmailAsync(string email, string subject, string html,CancellationToken cancellationToken = default)
    {
        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException(nameof(email));

        var message = new MimeMessage();
        
        message.From.Add(MailboxAddress.Parse(_option.From));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = html }.ToMessageBody();

        try
        {
            using var smtp = new SmtpClient();
            
            await smtp.ConnectAsync(_option.SmtpServer, _option.Port, SecureSocketOptions.StartTls, cancellationToken);
            await smtp.AuthenticateAsync(_option.Username, _option.Password, cancellationToken);
            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);
            
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message, ex);
        }
    }
}