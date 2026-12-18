namespace EmberATMReconMobile;

using EmberATMReconMobile.Views;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(CBREntryPage), typeof(CBREntryPage));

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
