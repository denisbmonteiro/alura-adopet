using System.Net;
using System.Net.Mail;
using Alura.Adopet.Console.Settings;

namespace Alura.Adopet.Console.Servicos.Mail;

public class EnvioDeEmail
{
    private IMailService CriarMailService()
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
}