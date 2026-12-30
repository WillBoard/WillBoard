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

            if (Guid.TryParseExact(httpContext.Request.Cookies[CookieName], "N", out Guid guid) == true)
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
            if (httpContext.Items.TryGetValue(ItemKey, out var csrf) == false)
            {
                return null;
            }

            return csrf as string;
        }

        public static async Task<bool> ValidateAsync(HttpContext httpContext)
        {
            var cookieCsrf = httpContext.Request.Cookies[CookieName];

            if (string.IsNullOrEmpty(cookieCsrf) == true)
            {
                return false;
            }

            if (httpContext.Request.HasFormContentType == false)
            {
                return false;
            }

            var form = await httpContext.Request.ReadFormAsync(httpContext.RequestAborted);
            var formCsrf = form[FormFieldName].ToString();

            if (string.IsNullOrEmpty(formCsrf) == true)
            {
                return false;
            }

            return cookieCsrf == formCsrf;
        }
    }
}
