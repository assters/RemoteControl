
namespace WebApplication5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/shutdown", (HttpContext httpContext) =>
            {
                System.Diagnostics.Process.Start("cmd.exe", "/c shutdown /s");
                return "shutdown will invoked in 30 seconds";
            })
            .WithName("GetShutdown");

            app.MapGet("/shutdownabort", (HttpContext httpContext) =>
            {
                System.Diagnostics.Process.Start("cmd.exe", "/c shutdown /a");
                return "shutdown aborted";
            })
            .WithName("GetShutdownAbort");

            app.MapGet("/soundoff", (HttpContext httpContext) =>
            {
                System.Diagnostics.Process.Start("C:\\repos\\mute-unmute-app\\mute.exe");
                return "sound off";
            })
            .WithName("GetSoundOff");

            app.MapGet("/soundon", (HttpContext httpContext) =>
            {
                System.Diagnostics.Process.Start("C:\\repos\\mute-unmute-app\\unmute.exe");
                return "sound on";
            })
            .WithName("GetSoundOn");

            app.Run();
        }
    }
}
