namespace Api.Security;

/// <summary>Nombre y opciones de la cookie de sesión.</summary>
public static class SessionCookie
{
    public const string Name = "sid";

    public static CookieOptions Options() => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Lax,
        Secure = false, // en producción tras HTTPS debería ser true
        Path = "/",
    };
}
