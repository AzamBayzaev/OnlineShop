using System.Security.Cryptography;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Helper.Interfaces;
using OnlineShop.Application.Helper.Specifications;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastucture.Email;

public class EmailService(
    IMimeKitService mimeKitService,
    IEmailRepository emailRepository) : IEmailService
{
    public async Task SendConfirmationEmailAsync(string email, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email) || email == "string")
            throw new ArgumentNullException(nameof(email));

        var code = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();

        await emailRepository.AddAsync(new Vertification(email, code), ct);

        var html = $@"
            <h2>Confirm email</h2>
            <p>Your code Confirmation:</p>
            <h1 style='font-size: 24px; letter-spacing: 4px;'>{code}</h1>";

        await mimeKitService.SendEmailAsync(email, "Code for Confirmation", html, ct);
    }

    public Task SendResetPasswordEmailAsync(string email, CancellationToken ct)
        => SendConfirmationEmailAsync(email, ct);

    public async Task<bool> ConfirmEmailAsync(string email, string code, CancellationToken ct)
    {
        var current = await emailRepository.FirstOrDefaultAsync(new GetByEmailVertificationSpec(email));

        if (current is null)
            throw new ArgumentNullException(nameof(current), "Verification record not found.");

        if (current.Attempt >= 5 && DateTime.UtcNow - current.Timer > TimeSpan.FromMinutes(3))
        {
            current.Attempt = 0;
            current.Timer = null;
            await emailRepository.UpdateAsync(current, ct);
        }

        if (current.Attempt >= 5 && DateTime.UtcNow - current.Timer < TimeSpan.FromMinutes(3))
            throw new Exception(
                "You have reached your verification request limit. You can verify your email after 3 minuts");

        if (current.Code == code && current.ExpiresAt <= DateTime.UtcNow)
        {
            await emailRepository.DeleteAsync(current, ct);
            throw new Exception("You have reached your verification time try to call SendResetPasswordEmail method");
        }

        if (current.Code != code)
        {
            current.Attempt += 1;
            current.Timer = DateTime.UtcNow;
            await emailRepository.UpdateAsync(current, ct);
            return false;
        }

        await emailRepository.DeleteAsync(current, ct);
        return true;
    }

    public async Task<bool> ConfirmCodeforChangingEmailAsync(string email, string code, CancellationToken ct)
    {
        var current = await emailRepository.FirstOrDefaultAsync(new GetByEmailVertificationSpec(email));

        if (current is null)
            throw new ArgumentNullException(nameof(current), "Verification record not found.");

        if (current.Attempt >= 5 && DateTime.UtcNow - current.Timer > TimeSpan.FromMinutes(3))
        {
            current.Attempt = 0;
            current.Timer = null;
            await emailRepository.UpdateAsync(current, ct);
        }

        if (current.Attempt >= 5 && DateTime.UtcNow - current.Timer < TimeSpan.FromMinutes(3))
            throw new Exception(
                "You have reached your verification request limit. You can verify your new email after 3 minuts");

        if (current.Code == code && current.ExpiresAt <= DateTime.UtcNow)
        {
            await emailRepository.DeleteAsync(current, ct);
            throw new Exception("You have reached your verification time try latter");
        }

        if (current.Code != code)
        {
            current.Attempt += 1;
            current.Timer = DateTime.UtcNow;
            await emailRepository.UpdateAsync(current, ct);
            return false;
        }

        await emailRepository.DeleteAsync(current, ct);
        return true;
    }
}