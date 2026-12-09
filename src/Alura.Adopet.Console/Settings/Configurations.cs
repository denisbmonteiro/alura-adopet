using Microsoft.Extensions.Configuration;

namespace Alura.Adopet.Console.Settings;

public static class Configurations
{
    private static IConfiguration BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
            .AddUserSecrets("0ac0e5bc-9e2a-4772-be9b-2fc1f81235ab")
            .Build();
    }

    public static ApiSettings ApiSetting
    {
        get
        {
            var _config = BuildConfiguration();
            return _config
                .GetSection(ApiSettings.Section)
                .Get<ApiSettings>() ?? throw new ArgumentException("Seção para configuração da API não encontrada!");
        }
    }

    public static MailSettings MailSetting
    {
        get
        {
            var _config = BuildConfiguration();
            return _config
                .GetSection(MailSettings.EmailSection)
                .Get<MailSettings>() ??
                throw new ArgumentException("Seção para configuração do e-mail não encontrada!");
        }
    }
}