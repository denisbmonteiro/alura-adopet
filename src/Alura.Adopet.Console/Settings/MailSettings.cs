namespace Alura.Adopet.Console.Settings;

public class MailSettings
{
    public const string EmailSection = "AdopetEmailConfiguration";
    public string? Servidor { get; set; }
    public int Porta { get; set; }
    public string? Usuario { get; set; }
    public string? Senha { get; set; }
    public string? Remetente { get; set; }
    public string? Destinatario { get; set; }
}