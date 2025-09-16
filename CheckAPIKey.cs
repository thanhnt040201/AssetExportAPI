using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class CheckAPIKey
{
    private readonly RequestDelegate _next;
    private const string API_KEY_HEADER = "API-KEY";
    private const string API_KEY_QUERY = "key";
    private const string API_KEY_VALUE = "123456";

    //public CheckAPIKey(RequestDelegate next)
    //{
    //    _next = next;
    //}

    //public async Task InvokeAsync(HttpContext context)
    //{
    //    // Chỉ check cho API /api/AssetExport/*
    //    if (context.Request.Path.StartsWithSegments("/api/AssetExport"))
    //    {
    //        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey) ||
    //            extractedApiKey != API_KEY_VALUE)
    //        {
    //            context.Response.StatusCode = 401; // Unauthorized
    //            await context.Response.WriteAsync("Unauthorized: Invalid API Key");
    //            return;
    //        }
    //    }

    //    await _next(context);
    //}

    //public async Task InvokeAsync(HttpContext context)
    //{
    //    // Chỉ check cho API /api/AssetExport/*
    //    if (context.Request.Path.StartsWithSegments("/api/AssetExport"))
    //    {
    //        if (!context.Request.Query.TryGetValueAPI_KEY_QUERY, out var extractedApiKey) ||
    //            extractedApiKey != API_KEY_VALUE)
    //        {
    //            context.Response.StatusCode = 401; // Unauthorized
    //            await context.Response.WriteAsync("Unauthorized: Invalid API Key");
    //            return;
    //        }
    //    }

    //    await _next(context);
    //}
}
