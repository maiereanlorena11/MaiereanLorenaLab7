using Microsoft.Extensions.Logging;
using MaiereanLorenaLab7.Data;

namespace MaiereanLorenaLab7;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(Constants.BaseAddress),
            Timeout = TimeSpan.FromSeconds(10)
        });

        builder.Services.AddSingleton<IShopListService, RestShopListService>();
        builder.Services.AddSingleton<ListEntryPage>();
        builder.Services.AddTransient<ListPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
