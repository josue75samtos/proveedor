
using CommunityToolkit.Mvvm;
using ProveedoresApp.ViewModels;

namespace ProveedoresApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<ProveedorViewModel>();

        return builder.Build();
    }
}
