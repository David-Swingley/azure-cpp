using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

using CPP.Data.Business.Logs;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CPP.Data
{
    public interface IEmailService
    {
        event EventHandler<EmailServiceEventArgs> EmailSent;
        Task<bool> SendEmailAsync(EmailMessage em);
        EmailServiceOptions EmailConfig { get; }
    }

    public class EmailMessage
    {
        public EmailType Type { get; set; }
        public string To { get; set; }
        public string BCC { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public List<string> ToGroup { get; set; } = new();
        public MailPriority Priority { get; set; } = MailPriority.Normal;
        public List<EmailAttachment> Attachments { get; set; } = new();
    }

    public class EmailAttachment
    {
        public EmailAttachment(byte[] content, string name, string contentType)
        {
            Content = content;
            Name = name;
            ContentType = contentType;
        }

        public string Name { get; set; }
        public string ContentType { get; set; }
        public byte[] Content { get; set; }
    }

    public class EmailServiceOptions
    {
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string DefaultFrom { get; set; }
        public string DefaultTo { get; set; }
        public string ErrorEmail { get; set; }
    }

    public class EmailServiceEventArgs : EventArgs
    {
        public bool Succeeded { get; set; }
        public EmailType EmailType { get; set; }
        public MailMessage Message { get; set; }
    }

    internal class EmailService : IEmailService
    {
        private readonly ILogger _logger;

        public EmailService(
            ILogger<EmailService> logger,
            IOptions<EmailServiceOptions> options)
        {
            _logger = logger;

            EmailConfig = options.Value;
        }

        public EmailServiceOptions EmailConfig { get; }

        public event EventHandler<EmailServiceEventArgs> EmailSent;

        public async Task<bool> SendEmailAsync(EmailMessage em)
        {
            var sent = false;

            using SmtpClient smtp = new(EmailConfig.SmtpHost, EmailConfig.SmtpPort);

            smtp.Credentials = new NetworkCredential(EmailConfig.Username, EmailConfig.Password);
            smtp.Timeout = 10000; // 10s

            using MailMessage mail = new();

            mail.Subject = em.Subject;
            mail.SubjectEncoding = Encoding.UTF8;
            mail.Body = em.Message;
            mail.BodyEncoding = Encoding.UTF8;
            mail.IsBodyHtml = true;
            mail.Priority = em.Priority;

            SetFrom(mail);
            SetTo(mail, em);
            SetBcc(mail, em);
            SetAttachments(mail, em);

            try
            {
                await smtp.SendMailAsync(mail);

                sent = true;
            }
            catch (SmtpException e)
            {
                _logger.LogError(e, $"{nameof(EmailService)} SMTP error - {e.Message}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"{nameof(EmailService)} unexpected error - {e.Message}");
            }

            PostProcess(sent, mail, em);

            return sent;
        }

        private void SetFrom(MailMessage mail)
        {
            if (MailAddress.TryCreate(EmailConfig.DefaultFrom, "The Compliance Team", out var from))
            {
                mail.From = from;
            }
        }

        private void SetTo(MailMessage mail, EmailMessage em)
        {
            if (em.To == "none@noemail.com")
            {
                em.To = "anton.burkovsky@guidance.com";
            }

            List<string> toEmails = new();

            if (em.ToGroup.Count > 0)
            {
                toEmails.AddRange(em.ToGroup);
            }
            else
            {
                toEmails.Add(em.To);
            }

            foreach (string email in toEmails)
            {
                if (MailAddress.TryCreate(email, out var to))
                {
                    mail.To.Add(to);
                }
            }

            if (mail.To.Count == 0 &&
                MailAddress.TryCreate(EmailConfig.DefaultTo, out var toDefault))
            {
                mail.To.Add(toDefault);
            }
        }

        private static void SetBcc(MailMessage mail, EmailMessage em)
        {
            if (MailAddress.TryCreate(em.BCC, out var bcc))
            {
                mail.Bcc.Add(bcc);
            }
        }

        private static void SetAttachments(MailMessage mail, EmailMessage em)
        {
            foreach (EmailAttachment ea in em.Attachments)
            {
                if (ea.Content is not { Length: > 0 })
                {
                    continue;
                }

                Attachment attachment = new(
                    new MemoryStream(ea.Content),
                    ea.Name,
                    ea.ContentType);
                mail.Attachments.Add(attachment);
            }
        }

        private void PostProcess(bool sent, MailMessage mail, EmailMessage em)
        {
            EmailSent?.Invoke(this, new EmailServiceEventArgs
            {
                Succeeded = sent,
                EmailType = em.Type,
                Message = mail
            });
        }
    }
}
