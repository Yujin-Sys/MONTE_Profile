using Microsoft.Extensions.Logging;

namespace MONTE_Profile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    //Fonts
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Roboto-Regular.ttf", "Roboto");
                    fonts.AddFont("JUST-Sans-Regular.otf", "JustSans");

                    //Font Icons
                    fonts.AddFont("Font-Awesome.ttf", "FontAwesome");
                    fonts.AddFont("Brandico.ttf", "Brandico");
                    fonts.AddFont("Entypo.ttf", "Entypo");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
