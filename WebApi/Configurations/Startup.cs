namespace WebApi.Configurations;

internal static class Startup
{
    private const string configurationsDirectory = "Configurations";

    internal static WebApplicationBuilder AddConfigurations(this WebApplicationBuilder builder)
    {
        builder.Configuration
            .AddJsonFile($"{configurationsDirectory}/logger.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/database.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/jwt.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/lhdn.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/QrCode.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/SMTP.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/TokenExpire.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/EncryptionHelperKey.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/Invoice.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/OfficalEmail.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"{configurationsDirectory}/CronJob.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"{configurationsDirectory}/middleware.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"{configurationsDirectory}/security.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"{configurationsDirectory}/openapi.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"{configurationsDirectory}/cache.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"{configurationsDirectory}/dms.json", optional: false, reloadOnChange: true)
            ////added by 
            //.AddJsonFile($"{configurationsDirectory}/MasterAgencyApiUrl.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"{configurationsDirectory}/PaymentGateway.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables();
        return builder;
    }
}
