using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ArtemisBankingAPI.Extensions
{
    public static class AppExtension
    {
        public static WebApplication UseApiConfiguration(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseExceptionHandler(handler => handler.Run(async context =>
            {
                var error = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
                var status = error switch
                {
                    Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException => 409,
                    InvalidOperationException or ArgumentException or FormatException => 400,
                    _ => 500
                };
                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(new { error = status == 400 ? "Revisa los datos de la operación." :
                    status == 409 ? "Los datos cambiaron. Actualiza la consulta." : "No se pudo completar la solicitud." });
            }));
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            return app;
        }
    }
}
