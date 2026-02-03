using ControleDeGastos.Application;
using ControleDeGastos.Infrastructure;
using ControleDeGastos.Infrastructure.Persistence;
using ControleDeGastos.API.Middlewares;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ControleDeGastos API", Version = "v1" });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

if (args.Length > 0)
{
    var command = args[0].ToLower();
    if (command == "--seed" || command == "/seed" || command == "--reset" || command == "/reset")
    {
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<Program>>();
            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();

                if (command == "--reset" || command == "/reset")
                {
                    logger.LogInformation("Resetando o banco de dados (apagando tudo)...");
                    await context.Database.EnsureDeletedAsync();
                    logger.LogInformation("Banco de dados deletado.");

                    logger.LogInformation("Recriando estrutura do banco de dados...");
                    await context.Database.EnsureCreatedAsync();
                    logger.LogInformation("Banco de dados resetado com sucesso! Agora está vazio.");
                }
                else // seed
                {
                    logger.LogInformation("Verificando estrutura do banco de dados...");
                    await context.Database.EnsureCreatedAsync();
                    
                    logger.LogInformation("Populando banco de dados com dados de exemplo...");
                    await DbInitializer.SeedAsync(context);
                    
                    logger.LogInformation("Seed concluído com sucesso!");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao executar comando de manutenção do banco de dados.");
            }
        }
        return;
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao inicializar o banco de dados.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ControleDeGastos API v1");
    });
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();