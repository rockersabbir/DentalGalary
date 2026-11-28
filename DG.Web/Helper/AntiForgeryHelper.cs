using System;
using System.Web;

namespace DG.Web
{
    /// <summary>
    /// Helpers for the ASP.NET MVC anti-forgery token system.
    ///
    /// The anti-forgery cookie/token pair is bound to the current user identity
    /// (IIdentity.Name). When the authentication state changes (login / logout /
    /// session invalidation) the auth cookie is updated but the anti-forgery
    /// cookie is not, which can throw:
    ///
    ///   "The provided anti-forgery token was meant for user '', but the current
    ///    user is '2|DEV|Development||Global_SupAdmin'."
    ///
    /// Call ClearAntiForgeryCookie() whenever the identity changes so the next
    /// page render issues a fresh cookie/token pair bound to the current user.
    /// </summary>
    public static class AntiForgeryHelper
    {
        // Defaults used by System.Web.Helpers.AntiForgery when no custom
        // AntiForgeryConfig is registered (this application does not customize it).
        private const string CookieName = "__RequestVerificationToken";
        private const string CookiePath = "/";

        /// <summary>
        /// Expires the anti-forgery cookie so the browser drops it. The next
        /// page render issues a fresh cookie/token pair bound to the current
        /// authenticated identity. Call this after FormsAuthentication.SetAuthCookie
        /// or FormsAuthentication.SignOut.
        /// </summary>
        public static void ClearAntiForgeryCookie()
        {
            var ctx = HttpContext.Current;
            if (ctx == null || ctx.Response == null)
            {
                return;
            }

            var expired = new HttpCookie(CookieName, string.Empty)
            {
                Expires = DateTime.Now.AddYears(-1),
                Path = CookiePath,
                HttpOnly = true,
            };

            // Tell the browser to drop the stale anti-forgery cookie.
            ctx.Response.Cookies.Add(expired);

            // Also drop it from the current request so any code still running in
            // this request cannot re-use the stale value.
            if (ctx.Request.Cookies[CookieName] != null)
            {
                ctx.Request.Cookies.Remove(CookieName);
            }
        }
    }
}
