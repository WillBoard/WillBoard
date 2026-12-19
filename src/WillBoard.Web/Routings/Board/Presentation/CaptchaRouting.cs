using System;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using WillBoard.Core.Consts;
using WillBoard.Core.Enums;
using WillBoard.Core.Extensions;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Web.Extensions;
using WillBoard.Web.Services;

namespace WillBoard.Web.Routings.Board.Presentation
{
    public static class CaptchaRouting
    {
        public static void RegisterApi(RouteGroupBuilder routeGroupBuilder)
        {
            var routeGroup = routeGroupBuilder
                .MapGroup("/captcha")
                .WithApplicationAreaType(ApplicationAreaType.BoardPresentation)
                .AddApiExceptionFilter();

            routeGroup.MapGet("", ([FromServices] IClassicCaptchaService classicCaptchaService, [FromServices] ApiService apiService) =>
            {
                ReadOnlySpan<byte> image = classicCaptchaService.GenerateCaptcha(out string captchaValue);
                string captchaKey = classicCaptchaService.AddCaptcha(captchaValue, out DateTime captchaStart, out DateTime captchaEnd);
                string imageBase64Data = Convert.ToBase64String(image);

                var data = new
                {
                    captchaKey = captchaKey,
                    captchaImage = string.Format("data:image/png;base64,{0}", imageBase64Data),
                    captchaStart = captchaStart.ToIso8601String(),
                    captchaEnd = captchaEnd.ToIso8601String()
                };

                var json = apiService.SerializeData(data);

                return Results.Content(json, ContentType.ApplicationJson, Encoding.UTF8);
            })
            .WithName("Board.Presentation.Api.Captcha")
            .AddApiBoardFilter();

            routeGroup.MapGet("/wildcard", ([FromRoute] string boardId, [FromServices] IClassicCaptchaService classicCaptchaService) =>
            {
                ReadOnlySpan<byte> image = classicCaptchaService.GenerateCaptcha(out string captchaValue);
                string captchaKey = classicCaptchaService.AddCaptcha(captchaValue, out DateTime captchaStart, out DateTime captchaEnd);
                string imageBase64Data = Convert.ToBase64String(image);

                string html =
                    $"""
                    <!doctype html>
                    <html>
                    <head>
                        <meta charset="utf-8">
                        <meta name="viewport" content="width=device-width, initial-scale=1.0">
                        <link rel="stylesheet" href="/css/captcha-wildcard.css">
                    </head>
                    <body>
                        <form enctype="multipart/form-data" action="/api/{boardId}/captcha/wildcard" method="post">
                            <input type="hidden" name="captchaKey" value="{captchaKey}" autocomplete="off">
                            <img src="data:image/png;base64,{imageBase64Data}">
                            <input type="text" name="captchaValue" autocomplete="off" placeholder="Captcha">
                            <button type="submit">Verify</button>
                            <p>This captcha is valid for 5 minutes <small></small><small>({captchaStart.ToRfc3339String()} UTC - {captchaEnd.ToRfc3339String()} UTC)</small></p>
                        </form>
                    </body>
                    </html>
                    """;

                return Results.Content(html, ContentType.TextHtml, Encoding.UTF8);
            })
            .WithName("Board.Presentation.Api.CaptchaWildcard")
            .AddApiBoardFilter();

            routeGroup.MapPost("/wildcard", ([FromForm] string captchaKey, [FromForm] string captchaValue, [FromServices] IClassicCaptchaService classicCaptchaService) =>
            {
                if (classicCaptchaService.Verify(captchaKey, captchaValue))
                {
                    string captchaWildcard = classicCaptchaService.AddWildcard(out DateTime captchaStart, out DateTime captchaEnd);

                    string html =
                        $"""
                        <!doctype html>
                        <html>
                        <head>
                            <meta charset="utf-8">
                            <meta name="viewport" content="width=device-width, initial-scale=1.0">
                            <link rel="stylesheet" href="/css/captcha-wildcard.css">
                        </head>
                        <body>
                            <p>Copy this code and paste it below</p>
                            <textarea>{captchaWildcard}</textarea>
                            <p>This code is valid for 5 minutes<small>({captchaStart.ToRfc3339String()} UTC - {captchaEnd.ToRfc3339String()} UTC)</small></p>
                        </body>
                        </html>
                        """;

                    return Results.Content(html, ContentType.TextHtml, Encoding.UTF8);
                }

                return Results.RedirectToRoute("Board.Presentation.Api.CaptchaWildcard");
            })
            .AddApiBoardFilter()
            .DisableAntiforgery();
        }
    }
}
