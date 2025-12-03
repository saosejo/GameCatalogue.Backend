using GameCatalogue.API;

public class Program
{
    public static void Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();
        host.Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.ConfigureAppConfiguration((hostingContext, config) =>
                {
                    var env = hostingContext.HostingEnvironment;

#if DEBUG
                    if (env.IsDevelopment())
                    {
                        config.AddJsonFile("appsettings.Development.json", optional: true);
                    }
#endif
                });

                webBuilder.UseStartup<Startup>();
            });
}
