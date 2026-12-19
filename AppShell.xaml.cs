namespace EmberATMReconMobile;

using EmberATMReconMobile.Views;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(CBREntryPage), typeof(CBREntryPage));
        Routing.RegisterRoute(nameof(DashboardChart), new DiRouteFactory<DashboardChart>(services));

        
        // Resolve LoginPage using dependency injection
        var loginPage = services.GetRequiredService<
            Views.LoginPage>();

        // Assign the DI-created page to the Login ShellContent
        var loginShellContent = Items
            .OfType<ShellContent>()
            .FirstOrDefault(x => x.Route == "LoginPage");

        if (loginShellContent != null)
        {
            loginShellContent.Content = loginPage;
        }
        

        var splashShellContent = Items
            .OfType<ShellContent>()
            .FirstOrDefault(x => x.Route == "SplashPage");

        if (splashShellContent != null)
        {
            splashShellContent.Content =
                services.GetRequiredService<SplashPage>();

            CurrentItem = splashShellContent;
        }
    }
}

public sealed class DiRouteFactory<T> : RouteFactory
    where T : Element
{
    private readonly IServiceProvider _services;

    public DiRouteFactory(IServiceProvider services)
    {
        _services = services;
    }

    public override Element GetOrCreate()
    {
        return _services.GetRequiredService<T>();
    }

    public override Element GetOrCreate(
        IServiceProvider services)
    {
        return services.GetRequiredService<T>();
    }
}
