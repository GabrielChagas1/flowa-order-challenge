using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using OrderAccumulator.API.Models;
using OrderAccumulator.API.Services;
using OrderAccumulator.API.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(new OrderResponse
        {
            Sucesso = false,
            ExposicaoAtual = null,
            MsgErro = "Dados da requisição inválidos."
        });
    });

builder.Services.AddOpenApi();

builder.Services.AddSingleton<OrderValidator>();
builder.Services.AddSingleton<IOrderAccumulatorService, OrderAccumulatorService>();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeadersOptions.KnownIPNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeadersOptions);

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new OrderResponse
        {
            Sucesso = false,
            ExposicaoAtual = null,
            MsgErro = "Erro interno inesperado ao processar a ordem."
        });
    });
});

// Documentação habilitada também em produção para facilitar a avaliação do desafio.
app.MapOpenApi();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "OrderAccumulator API v1");
    options.RoutePrefix = "swagger";
});

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
