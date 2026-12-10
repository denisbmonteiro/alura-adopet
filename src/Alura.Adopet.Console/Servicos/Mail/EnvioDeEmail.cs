using System.Net;
using System.Net.Mail;
using Alura.Adopet.Console.Results;
using Alura.Adopet.Console.Settings;
using FluentResults;

namespace Alura.Adopet.Console.Servicos.Mail;

public static class EnvioDeEmail
{
    private static IMailService CriarMailService()
    {
        var settings = Configurations.MailSetting;
        var smtp = new SmtpClient()
        {
            Host = settings.Servidor ?? string.Empty,
            Port = settings.Porta,
            Credentials = new NetworkCredential(settings.Usuario, settings.Senha),
            EnableSsl = true,
            UseDefaultCredentials = false
        };

        return new SmtpClientMailService(smtp);
    }

    public static void Disparar(Result resultado)
    {
        var success = resultado.Successes.FirstOrDefault();

        if (success is null)
            return;

        if (success is SuccessWithPets sucesso)
        {
            var emailService = CriarMailService();
            emailService.SendMailAsync(
                remetente: Configurations.MailSetting.Remetente ?? "",
                destinatario: Configurations.MailSetting.Destinatario ?? "",
                titulo: $"[Adopet] { sucesso.Message }",
                corpo: $"Foram importados { sucesso.Data.Count() } pets."
            );
        }
    }
}