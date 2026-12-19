using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using ProductCatalog.Api.Endpoints;
using ProductCatalog.Application;
using ProductCatalog.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Registrasi Clean Architecture Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// OpenAPI 3.1 (mendukung JSON & YAML di .NET 10)
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Global Exception Handler untuk FluentValidation
app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is ValidationException validationEx)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            var errors = validationEx.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            await context.Response.WriteAsJsonAsync(new
            {
                Title = "Validasi gagal",
                Status = StatusCodes.Status400BadRequest,
                Errors = errors
            });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new
        {
            Title = "Terjadi kesalahan pada server",
            Status = StatusCodes.Status500InternalServerError
        });
    });
});

if (app.Environment.IsDevelopment())
{
    // Endpoint default: /openapi/v1.json dan /openapi/v1.yaml
    app.MapOpenApi();
    app.MapOpenApi("/openapi/{documentName}.yaml");
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapProductEndpoints();

app.Run();