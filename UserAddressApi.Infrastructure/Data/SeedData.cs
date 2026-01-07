using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using UserAddressApi.Domain.Entities;

namespace UserAddressApi.Infrastructure.Data
{
    //public static class SeedData
    //{
    //    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    //    {
    //        using var scope = serviceProvider.CreateScope();
    //        var services = scope.ServiceProvider;

    //        try
    //        {
    //            var context = services.GetRequiredService<ApplicationDbContext>();
    //            var logger = services.GetRequiredService<ILogger<SeedData>>();

    //            logger.LogInformation("Inicializando datos de prueba...");

    //            // Verificar si ya hay datos
    //            if (await context.Countries.AnyAsync())
    //            {
    //                logger.LogInformation("La base de datos ya tiene datos. Saltando seed.");
    //                return;
    //            }

    //            // Seed countries
    //            var countries = new[]
    //            {
    //                new Country("CO", "Colombia"),
    //                new Country("US", "Estados Unidos"),
    //                new Country("MX", "México"),
    //                new Country("AR", "Argentina"),
    //                new Country("ES", "España")
    //            };

    //            await context.Countries.AddRangeAsync(countries);
    //            await context.SaveChangesAsync();

    //            logger.LogInformation("Países insertados: {Count}", countries.Length);

    //            // Obtener IDs de países
    //            var colombia = await context.Countries.FirstAsync(c => c.Code == "CO");
    //            var usa = await context.Countries.FirstAsync(c => c.Code == "US");
    //            var mexico = await context.Countries.FirstAsync(c => c.Code == "MX");

    //            // Seed departments
    //            var departments = new[]
    //            {
    //                new Department("ANT", "Antioquia", colombia.Id),
    //                new Department("CUN", "Cundinamarca", colombia.Id),
    //                new Department("VAL", "Valle del Cauca", colombia.Id),
    //                new Department("CA", "California", usa.Id),
    //                new Department("NY", "New York", usa.Id),
    //                new Department("TX", "Texas", usa.Id),
    //                new Department("CMX", "Ciudad de México", mexico.Id),
    //                new Department("JAL", "Jalisco", mexico.Id)
    //            };

    //            await context.Departments.AddRangeAsync(departments);
    //            await context.SaveChangesAsync();

    //            logger.LogInformation("Departamentos insertados: {Count}", departments.Length);

    //            // Obtener IDs de departamentos
    //            var antioquia = await context.Departments.FirstAsync(d => d.Code == "ANT" && d.CountryId == colombia.Id);
    //            var california = await context.Departments.FirstAsync(d => d.Code == "CA" && d.CountryId == usa.Id);
    //            var cundinamarca = await context.Departments.FirstAsync(d => d.Code == "CUN" && d.CountryId == colombia.Id);

    //            // Seed municipalities
    //            var municipalities = new[]
    //            {
    //                new Municipality("MED", "Medellín", antioquia.Id),
    //                new Municipality("BGT", "Bello", antioquia.Id),
    //                new Municipality("ITG", "Itagüí", antioquia.Id),
    //                new Municipality("ENV", "Envigado", antioquia.Id),
    //                new Municipality("LA", "Los Angeles", california.Id),
    //                new Municipality("SF", "San Francisco", california.Id),
    //                new Municipality("SD", "San Diego", california.Id),
    //                new Municipality("BOG", "Bogotá", cundinamarca.Id),
    //                new Municipality("SOA", "Soacha", cundinamarca.Id)
    //            };

    //            await context.Municipalities.AddRangeAsync(municipalities);
    //            await context.SaveChangesAsync();

    //            logger.LogInformation("Municipios insertados: {Count}", municipalities.Length);

    //            // Obtener IDs de municipios
    //            var medellin = await context.Municipalities.FirstAsync(m => m.Code == "MED");
    //            var bogota = await context.Municipalities.FirstAsync(m => m.Code == "BOG");
    //            var losAngeles = await context.Municipalities.FirstAsync(m => m.Code == "LA");

    //            // Seed users
    //            var users = new[]
    //            {
    //                new User("Juan Pérez", "+573001234567", "Calle 123 #45-67",
    //                        colombia.Id, antioquia.Id, medellin.Id),
    //                new User("María García", "+573005678901", "Carrera 78 #12-34",
    //                        colombia.Id, cundinamarca.Id, bogota.Id),
    //                new User("John Smith", "+13125551234", "123 Main Street",
    //                        usa.Id, california.Id, losAngeles.Id),
    //                new User("Ana López", "+525512345678", "Avenida Reforma 500",
    //                        mexico.Id, await context.Departments.FirstAsync(d => d.Code == "CMX").Id,
    //                        await context.Municipalities.FirstAsync(m => m.Code == "BOG").Id)
    //            };

    //            await context.Users.AddRangeAsync(users);
    //            await context.SaveChangesAsync();

    //            logger.LogInformation("Usuarios insertados: {Count}", users.Length);
    //            logger.LogInformation("Seed de datos completado exitosamente.");
    //        }
    //        catch (Exception ex)
    //        {
    //            var logger = services.GetRequiredService<ILogger<SeedData>>();
    //            logger.LogError(ex, "Ocurrió un error durante el seed de datos.");
    //            throw;
    //        }
    //    }
    //}
}