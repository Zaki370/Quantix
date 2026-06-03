using Domain.Enums;

namespace Application.Common.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendInviteEmailAsync(string to, string inviteLink, Language language);
    Task SendMfaCodeEmailAsync(string to, string code, Language language = Language.De);
    Task SendPasswordResetEmailAsync(string to, string resetToken, Language language = Language.De);
}