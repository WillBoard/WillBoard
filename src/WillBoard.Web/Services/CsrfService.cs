using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace WillBoard.Web.Services
{
    public static class CsrfService
    {
        private const string CookieName = "csrf";
        private const string FormFieldName = "csrf";
        private const string ItemKey = "csrf";

        public static string Ensure(HttpContext httpContext)
        {
            string csrf;

            if (Guid.TryParseExact(httpContext.Request.Cookies[CookieName], "N", out Guid guid))
            {
                csrf = guid.ToString("N");
            }
            else
            {
                csrf = Guid.NewGuid().ToString("N");

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Strict
                };

                httpContext.Response.Cookies.Append(CookieName, csrf, cookieOptions);
            }

            httpContext.Items[ItemKey] = csrf;

            return csrf;
        }

        public static string Get(HttpContext httpContext)
        {
            return httpContext.Items.TryGetValue(ItemKey, out var csrf) ? csrf as string : null;
        }

        public static async Task<bool> ValidateAsync(HttpContext httpContext)
        {
            var cookieCsrf = httpContext.Request.Cookies[CookieName];

            if (string.IsNullOrEmpty(cookieCsrf))
            {
                return false;
            }

            if (!httpContext.Request.HasFormContentType)
            {
                return false;
            }

            var form = await httpContext.Request.ReadFormAsync(httpContext.RequestAborted);
            var formCsrf = form[FormFieldName].ToString();

            if (string.IsNullOrEmpty(formCsrf))
            {
                return false;
            }

            return cookieCsrf == formCsrf;
        }
    }
}
