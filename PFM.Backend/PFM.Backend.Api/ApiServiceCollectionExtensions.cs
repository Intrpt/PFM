using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Microsoft.Extensions.DependencyInjection;
using PFM.Backend.Api.Controllers;
using PFM.Backend.Api.ErrorHandling;

namespace PFM.Backend.Api;

/// <summary>
/// Registers the REST API (controllers, JSON settings and error handling) in the dependency injection container.
/// </summary>
public static class ApiServiceCollectionExtensions
{
    /// <summary>
    /// Adds the controllers of this assembly, JSON options and problem details.
    /// Together with <c>app.UseExceptionHandler()</c> in the request pipeline, business exceptions become
    /// 404/409/400 problem details responses (see <see cref="BusinessExceptionHandler"/>) and all other
    /// exceptions become 500 problem details responses.
    /// </summary>
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        // The controllers live in this class library, not in the web project, so register the assembly explicitly.
        services.AddControllers()
            .AddApplicationPart(typeof(CategoriesController).Assembly)
            .AddJsonOptions(options => ConfigureJson(options.JsonSerializerOptions));

        // Same settings for responses written outside of MVC, e.g. 500 problem details from the exception handler.
        services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));

        services.AddProblemDetails();

        // Global error handling: maps business exceptions to 404/409/400. Unknown exceptions fall through to a 500.
        services.AddExceptionHandler<BusinessExceptionHandler>();

        return services;
    }

    private static void ConfigureJson(JsonSerializerOptions options)
    {
        // Enums as text ("Income"/"Expense") instead of numbers.
        options.Converters.Add(new JsonStringEnumConverter());

        // Write "ü" and "€" as they are instead of escapes like "\u00FC"; HTML-sensitive characters stay escaped.
        options.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
    }
}
