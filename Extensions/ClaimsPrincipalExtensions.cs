using System.Security.Claims;

namespace PlataformaCreditos.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserId(this ClaimsPrincipal principal)
        {
            return principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? 
                   principal.FindFirstValue("sub") ?? 
                   string.Empty;
        }
    }
}