using ITFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Infrastructure.Repositories;
using ITFlow.Application.Features.Chamados.Commands.AbrirChamado;
using ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;
using ITFlow.Application.Features.Chamados.Queries.ListarChamados;
using ITFlow.Application.Features.Chamados.Commands.AssumirChamado;
using ITFlow.Application.Features.Chamados.Commands.IniciarAtendimento;
using ITFlow.Application.Features.Chamados.Commands.AguardarUsuario;
using ITFlow.Application.Features.Chamados.Commands.RetomarAtendimento;
using ITFlow.Application.Features.Chamados.Commands.ResolverChamado;
using ITFlow.Application.Features.Chamados.Commands.FecharChamado;
using ITFlow.Application.Features.Chamados.Commands.CancelarChamado;
using ITFlow.Application.Features.Chamados.Queries.ListarHistoricoChamado;
using ITFlow.Infrastructure.Persistence;
using ITFlow.Infrastructure.Persistence.Seeds;
using ITFlow.Application.Interfaces.Services;
using ITFlow.Infrastructure.Services;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddDbContext<ITFlowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IChamadoRepository, ChamadoRepository>();
builder.Services.AddScoped<ObterChamadoPorIdQueryHandler>();
builder.Services.AddScoped<ListarChamadosQueryHandler>();
builder.Services.AddScoped<AssumirChamadoCommandHandler>();
builder.Services.AddScoped<
    IniciarAtendimentoCommandHandler>();
builder.Services.AddScoped<
    IHistoricoChamadoRepository,
    HistoricoChamadoRepository>();
builder.Services.AddScoped<AbrirChamadoCommandHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<AguardarUsuarioCommandHandler>();
builder.Services.AddScoped<RetomarAtendimentoCommandHandler>();
builder.Services.AddScoped<ResolverChamadoCommandHandler>();
builder.Services.AddScoped<FecharChamadoCommandHandler>();
builder.Services.AddScoped<CancelarChamadoCommandHandler>();
builder.Services.AddScoped<ListarHistoricoChamadoQueryHandler>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ITFlowDbContext>();

    await EquipeSeed.SeedAsync(context);
    await CategoriaSeed.SeedAsync(context);
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ITFlowDbContext>();

    await EquipeSeed.SeedAsync(context);
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ITFlowDbContext>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasherService>();

    await EquipeSeed.SeedAsync(context);
    await CategoriaSeed.SeedAsync(context);
    await UsuarioSeed.SeedAsync(context, passwordHasher);
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ITFlowDbContext>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasherService>();

    await EquipeSeed.SeedAsync(context);
    await CategoriaSeed.SeedAsync(context);
    await UsuarioSeed.SeedAsync(context, passwordHasher);
    await RegraSlaSeed.SeedAsync(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();


