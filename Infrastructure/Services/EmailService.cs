using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Settings;
using Domain.Enums;
using System.Net;
using System.Net.Mail;

namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IEmailSettingsProvider _provider;
    private readonly EmailSettings _emailSettings;

    public EmailService(EmailSettings emailSettings, IEmailSettingsProvider provider)
    {
        _provider = provider;
        _emailSettings = provider.GetAsync().Result;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        // --- Prüfen ob Settings-Objekt existiert ---
        if (_emailSettings == null)
        {
            throw new ValidationException(ErrorCode.EMAIL_SETTINGS_MISSING, "EmailSettings ist NULL. Keine SMTP-Konfiguration vorhanden.");
        }

        // --- Einzelne Felder prüfen ---
        if (string.IsNullOrWhiteSpace(_emailSettings.SmtpServer))
        {
            throw new ValidationException(ErrorCode.SMTP_SERVER_MISSING, "SMTP-Server fehlt.");
        }

        if (_emailSettings.SmtpPort <= 0)
        {
            throw new ValidationException(ErrorCode.SMTP_PORT_INVALID, "SMTP-Port ist ungültig.");
        }

        if (string.IsNullOrWhiteSpace(_emailSettings.Username))
        {
            throw new ValidationException(ErrorCode.SMTP_USERNAME_MISSING, "SMTP-Benutzername fehlt.");
        }

        if (string.IsNullOrWhiteSpace(_emailSettings.Password))
        {
            throw new ValidationException(ErrorCode.SMTP_PASSWORD_MISSING, "SMTP-Passwort fehlt.");
        }

        if (string.IsNullOrWhiteSpace(_emailSettings.FromEmail))
        {
            throw new ValidationException(ErrorCode.FROM_EMAIL_MISSING, "Absender-E-Mail fehlt.");
        }

        if (string.IsNullOrWhiteSpace(_emailSettings.FromName))
        {
            throw new ValidationException(ErrorCode.FROM_NAME_MISSING, "Absender-Name fehlt.");
        }

        // --- Mail senden ---
        try
        {
            using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(to);

            await client.SendMailAsync(mailMessage);
            Console.WriteLine($"📧 Email gesendet an {to}");
        }
        catch (Exception ex)
        {
            throw new ValidationException(ErrorCode.EMAIL_SEND_FAILED, $"Fehler beim Senden der E-Mail: {ex.Message}");
        }
    }


    public Task SendInviteEmailAsync(string to, string inviteLink, Language language = Language.Fr)
    {
        try
        {
            string subject;
            string body;

            switch (language)
            {
                case Language.De:
                    subject = "Einladung zu Quantix";
                    body = $@"
                <h2>Willkommen bei Quantix!</h2>
                <p>Sie wurden eingeladen, sich bei Quantix zu registrieren.</p>
                <p>Klicken Sie auf den folgenden Link:</p>
                <p><a href='{inviteLink}'>{inviteLink}</a></p>
                <p>Der Link ist 7 Tage gültig.</p>
                <p>Viele Grüße<br/>Ihr Quantix Team</p>
            ";
                    break;

                case Language.Fr:
                    subject = "Invitation à Quantix";
                    body = $@"
                <h2>Bienvenue chez Quantix !</h2>
                <p>Vous avez été invité à vous inscrire sur Quantix.</p>
                <p>Cliquez sur le lien suivant :</p>
                <p><a href='{inviteLink}'>{inviteLink}</a></p>
                <p>Le lien est valide pendant 7 jours.</p>
                <p>Cordialement,<br/>L'équipe Quantix</p>
            ";
                    break;

                default:
                    subject = "Invitation to Quantix";
                    body = $@"
                <h2>Welcome to Quantix!</h2>
                <p>You have been invited to register for Quantix.</p>
                <p>Click the link below:</p>
                <p><a href='{inviteLink}'>{inviteLink}</a></p>
                <p>The link is valid for 7 days.</p>
                <p>Best regards,<br/>Quantix Team</p>
            ";
                    break;
            }

            return SendEmailAsync(to, subject, body);
        }
        catch (Exception ex)
        {
            throw new ValidationException(ErrorCode.EMAIL_SEND_FAILED, $"Fehler beim Senden der Einladung: {ex.Message}");
        }
    }

    public Task SendMfaCodeEmailAsync(string to, string code, Language language = Language.Fr)
    {
        try
        {
            string subject;
            string body;

            switch (language)
            {
                case Language.De:
                    subject = "Quantix - MFA Code";
                    body = $@"
                <h2>Ihr MFA Code</h2>
                <p>Ihr Code für Quantix ist: <strong>{code}</strong></p>
                <p>Dieser Code ist 5 Minuten gültig.</p>
            ";
                    break;

                case Language.Fr:
                    subject = "Quantix - Code MFA";
                    body = $@"
                <h2>Votre code MFA</h2>
                <p>Votre code pour Quantix est : <strong>{code}</strong></p>
                <p>Ce code est valable pendant 5 minutes.</p>
            ";
                    break;

                default:
                    subject = "Quantix - MFA Code";
                    body = $@"
                <h2>Your MFA Code</h2>
                <p>Your code for Quantix is: <strong>{code}</strong></p>
                <p>This code is valid for 5 minutes.</p>
            ";
                    break;
            }

            return SendEmailAsync(to, subject, body);
        }
        catch (Exception ex)
        {
            throw new ValidationException(ErrorCode.EMAIL_SEND_FAILED, $"Fehler beim Senden des MFA-Codes: {ex.Message}");
        }
    }

    public Task SendPasswordResetEmailAsync(string to, string resetToken, Language language = Language.Fr)
    {
        try
        {
            var resetLink = resetToken;

            string subject;
            string body;

            switch (language)
            {
                case Language.De:
                    subject = "Quantix – Passwort zurücksetzen";
                    body = $@"
                <h2>Passwort zurücksetzen</h2>
                <p>Klicken Sie auf den folgenden Link, um Ihr Passwort zurückzusetzen:</p>
                <p><a href='{resetLink}'>{resetLink}</a></p>
                <p>Der Link ist 1 Stunde gültig.</p>
                <p>Viele Grüße<br/>Ihr Quantix Team</p>
            ";
                    break;

                case Language.Fr:
                    subject = "Quantix – Réinitialisation du mot de passe";
                    body = $@"
                <h2>Réinitialiser votre mot de passe</h2>
                <p>Cliquez sur le lien suivant pour réinitialiser votre mot de passe :</p>
                <p><a href='{resetLink}'>{resetLink}</a></p>
                <p>Le lien est valable pendant 1 heure.</p>
                <p>Cordialement,<br/>L'équipe Quantix</p>
            ";
                    break;

                default: // English
                    subject = "Quantix – Reset Password";
                    body = $@"
                <h2>Reset Your Password</h2>
                <p>Click the link below to reset your password:</p>
                <p><a href='{resetLink}'>{resetLink}</a></p>
                <p>The link is valid for 1 hour.</p>
                <p>Best regards,<br/>Quantix Team</p>
            ";
                    break;
            }

            return SendEmailAsync(to, subject, body);
        }
        catch (Exception ex)
        {
            throw new ValidationException(ErrorCode.EMAIL_SEND_FAILED, $"Fehler beim Senden der Passwort-Reset-Mail: {ex.Message}");
        }
    }
}