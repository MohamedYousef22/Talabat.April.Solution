namespace Talabat.APIs.Extensions
{
    public static class SwaggerServicesExtension
    {

        public static IServiceCollection AddSwaggerServices(this IServiceCollection Services)
        {

           Services.AddEndpointsApiExplorer();
           Services.AddSwaggerGen();

            return Services;
        }

        public static WebApplication AddSwaggerMiddleWare(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            return app;
        }

    }
}
