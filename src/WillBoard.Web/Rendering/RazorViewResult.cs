using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace WillBoard.Web.Rendering
{
    public sealed class RazorViewResult : IResult
    {
        private const int MaximumLayoutDepth = 16;

        private readonly string _path;
        private readonly int? _statusCode;

        public RazorViewResult(string path, int? statusCode = null)
        {
            _path = path;
            _statusCode = statusCode;
        }

        public async Task ExecuteAsync(HttpContext httpContext)
        {
            var buffer = new ViewBuffer();

            try
            {
                var view = RazorViewFactory.Create(_path);
                await view.RenderAsync(httpContext, buffer, null);

                var layoutPath = view.Layout;
                var layoutDepth = 0;

                while (layoutPath is not null)
                {
                    if (++layoutDepth > MaximumLayoutDepth)
                    {
                        throw new InvalidOperationException($"Layout chain of view '{_path}' is circular or deeper than {MaximumLayoutDepth} (last layout: '{layoutPath}').");
                    }

                    var layoutBuffer = new ViewBuffer();
                    var layout = RazorViewFactory.Create(layoutPath);

                    try
                    {
                        await layout.RenderAsync(httpContext, layoutBuffer, buffer);

                        if (layout.BodyRendered == false)
                        {
                            throw new InvalidOperationException($"Layout '{layoutPath}' did not call RenderBody.");
                        }
                    }
                    catch
                    {
                        layoutBuffer.Dispose();
                        throw;
                    }

                    buffer.Dispose();
                    buffer = layoutBuffer;
                    layoutPath = layout.Layout;
                }

                if (_statusCode is not null)
                {
                    httpContext.Response.StatusCode = _statusCode.Value;
                }

                httpContext.Response.ContentType = "text/html; charset=utf-8";

                await buffer.CopyToAsync(httpContext.Response.BodyWriter);
            }
            finally
            {
                buffer.Dispose();
            }
        }
    }
}
