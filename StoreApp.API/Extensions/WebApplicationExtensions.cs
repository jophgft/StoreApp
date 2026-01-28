namespace StoreApp.API.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Store App API V1");
                c.RoutePrefix = string.Empty; // Swagger en la raíz
            });
        }

        return app;
    }
}