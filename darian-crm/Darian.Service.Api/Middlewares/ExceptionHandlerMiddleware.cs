using System.Text;
using System.Text.RegularExpressions;
using Darian.Service.Api.Middlewares.Models;
using Darian.Service.Domain.Settings;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Telegram.Bot;

namespace Darian.Service.Api.Middlewares;

public class ExceptionHandlerMiddleware(
    RequestDelegate next,
    IOptions<BotConfigurations> botConfigs)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            
            context.Response.StatusCode = 500;
            var request = context.Request;
            
            // Read the request URL
            var requestUrl = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
            
            // Read the request body
            request.EnableBuffering(); // Enable buffering so the request body can be read multiple times

            string requestBody;
            
            using (var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
            {
                requestBody = await reader.ReadToEndAsync();
                request.Body.Position = 0; // Reset the request body stream position so the next middleware can read it
            }
            
            string errorMessage;

            try
            {
                var errorObj = JsonConvert.DeserializeObject<JObject>(exception.Message);
                errorMessage = errorObj?["error"]?["message"]?.ToString() ?? "Unknown error";
            }
            catch
            {
                errorMessage = $"{exception.Message}";
                if (exception.InnerException != null)
                    errorMessage += " Inner: " + exception.InnerException.Message;
            }
            
            
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new WebResponse
            {
                Code = 500,
                Message = errorMessage,
                
            });
            
            var botClient = new TelegramBotClient(botConfigs.Value.BugCatcherBotToken);
            var safeMessage = exception?.Message ?? "Unknown";
            var innerSafe = exception?.InnerException?.Message ?? "None";

            var message = $"""
                PROD 

                Exception Message: {safeMessage}
                Inner Exception: {innerSafe}
                Request URL: {requestUrl}
                Method: {request.Method}
                """;

            await botClient.SendTextMessageAsync(
                chatId: -4940234753,
                text: message);
        }
    }
}