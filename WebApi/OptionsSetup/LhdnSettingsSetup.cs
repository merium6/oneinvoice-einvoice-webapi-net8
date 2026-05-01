using Infrastructure.ThirdParty.LhdnService;
using Microsoft.Extensions.Options;

namespace WebApi.OptionsSetup;
public class LhdnSettingsSetup : IConfigureOptions<LhdnSettings>
{
    private readonly IConfiguration _configuration;

    public LhdnSettingsSetup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Configure(LhdnSettings options)
    {
        _configuration.Bind(options);
    }
}