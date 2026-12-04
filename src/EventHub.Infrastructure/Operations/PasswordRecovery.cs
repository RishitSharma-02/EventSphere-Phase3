using System.Net;
using System.Net.Mail;
using System.Text.Json;
using EventHub.Application.Operations;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EventHub.Infrastructure.Operations;

public sealed class PasswordRecovery(UserManager<AppUser> users, ResetDelivery delivery)
{
    public async Task Request(EmailInput input, CancellationToken ct)
    {
        delivery.CheckConfigured();
        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is { IsActive: true }) await delivery.Send(user.Email!, await users.GeneratePasswordResetTokenAsync(user), ct);
    }
    public async Task Confirm(ResetInput input)
    {
        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is not { IsActive: true } || !(await users.ResetPasswordAsync(user, input.Token, input.NewPassword)).Succeeded)
            throw RuleException.Invalid("Reset request is invalid, expired or the password does not meet policy.");
    }
}
public sealed class ResetDelivery(IConfiguration config, IHostEnvironment env, ILogger<ResetDelivery> log)
{
    public static string Mailbox => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create), "EventHub", "reset-mail");
    private bool Local => env.IsDevelopment() && config.GetValue<bool>("Recovery:DevelopmentMailbox");
    public void CheckConfigured()
    {
        if (!Local && (string.IsNullOrWhiteSpace(config["Recovery:Smtp:Host"]) || string.IsNullOrWhiteSpace(config["Recovery:Smtp:From"])))
            throw new RuleException(503, "Password recovery delivery is unavailable.");
    }
    public async Task Send(string email, string token, CancellationToken ct)
    {
        if (Local)
        {
            if (OperatingSystem.IsWindows()) Directory.CreateDirectory(Mailbox);
            else Directory.CreateDirectory(Mailbox, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            foreach (var path in Directory.EnumerateFiles(Mailbox, "*.json"))
                if (File.GetLastWriteTimeUtc(path) < DateTime.UtcNow.AddMinutes(-20)) File.Delete(path);
            var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using var stream = new FileStream(Path.Combine(Mailbox, Guid.NewGuid().ToString("N") + ".json"), options);
            await JsonSerializer.SerializeAsync(stream, new { email, token }, cancellationToken: ct);
            return;
        }
        using var smtp = new SmtpClient(config["Recovery:Smtp:Host"], config.GetValue("Recovery:Smtp:Port", 587)) { EnableSsl = true };
        if (config["Recovery:Smtp:User"] is { } user) smtp.Credentials = new NetworkCredential(user, config["Recovery:Smtp:Password"]);
        using var message = new MailMessage(config["Recovery:Smtp:From"]!, email, "EventHub password reset",
            $"Use this code in EventHub within 20 minutes.\n\n{token}");
        try
        {
            await smtp.SendMailAsync(message, ct);
        }
        catch (SmtpException failure)
        {
            // A recipient-specific transport failure must not reveal registered addresses.
            log.LogWarning("Password recovery SMTP delivery failed with status {Status}.", failure.StatusCode);
        }
    }
}
