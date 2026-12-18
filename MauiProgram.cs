using Microsoft.Extensions.Logging;
using EmberATMReconMobile.Services;
using Microsoft.Extensions.DependencyInjection;
using EmberATMReconMobile.Views;
using Serilog;

namespace EmberATMReconMobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		LoggingService.Initialize();

		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<TokenService>();
		builder.Services.AddSingleton<UserSessionService>();
		
		builder.Services.AddSingleton(provider =>
		{
			// Supply these from your excluded local development
			// configuration. Do not commit the actual values.
			string key = "3m6erC$p!y@cc#ss";
			string iv = "3m6erC$p!y@cc#ss";

			return new EncryptionService(key, iv);
		});

		builder.Services.AddHttpClient<ApiService>(
		client =>
		{
			client.BaseAddress = new Uri(ApiConfiguration.BaseUrl);
			client.Timeout = TimeSpan.FromSeconds(30);
		});

		builder.Services.AddHttpClient<AuthenticationService>(
		client =>
		{
			client.BaseAddress = new Uri(ApiConfiguration.BaseUrl);
			client.Timeout = TimeSpan.FromSeconds(30);
		});

		

		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<HomePage>();
		builder.Services.AddTransient<AppShell>();
		builder.Services.AddTransient<CBREntryPage>();


#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
