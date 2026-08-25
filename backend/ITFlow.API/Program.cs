using ITFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Infrastructure.Repositories;
using ITFlow.Application.Features.Chamados.Commands.AbrirChamado;
using ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;
using ITFlow.Application.Features.Chamados.Queries.ListarChamados;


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

builder.Services.AddScoped<
    IHistoricoChamadoRepository,
    HistoricoChamadoRepository>();
builder.Services.AddScoped<AbrirChamadoCommandHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();


