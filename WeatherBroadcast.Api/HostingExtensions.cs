
namespace WeatherBroadcast.Api
{
    public static class HostingExtensions
    {
        public static WebApplication ConfigureService(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "WeatherBroadcastWebAPI", Version = "v1" });
            });

            Dependencies.InstallServices(builder.Services, builder.Configuration);
            Application.Dependencies.InstallServices(builder.Services, builder.Configuration);

            return builder.Build();
        }

        public static WebApplication ConfigurePileLine(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.MapControllers();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "WeatherBroadcastWebAPI");
            });
            return app;
        }
    }
}
