using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;

namespace control_de_inventario.Services;

/// <summary>
/// Identidad ambiente del dispositivo/sesión — no es autenticación real, es
/// "quién soy" elegido una sola vez para no repetir el mismo dropdown de
/// usuario en cada acción (marcar preparado, cobrar, sentar mesa...).
/// Se guarda en una cookie liviana para sobrevivir a la navegación de
/// página completa (cada navegación reinicia el circuito de Blazor Server).
/// </summary>
public class SesionService
{
    private const string CookieId = "agoyan_usuario_id";
    private const string CookieNombre = "agoyan_usuario_nombre";

    private readonly IJSRuntime _js;

    public int? UsuarioActivoId { get; private set; }
    public string? UsuarioActivoNombre { get; private set; }

    public event Action? OnChange;

    public SesionService(IHttpContextAccessor httpContextAccessor, IJSRuntime js)
    {
        _js = js;

        var ctx = httpContextAccessor.HttpContext;
        if (ctx is not null)
        {
            if (ctx.Request.Cookies.TryGetValue(CookieId, out var idStr) && int.TryParse(idStr, out var id))
            {
                UsuarioActivoId = id;
            }
            if (ctx.Request.Cookies.TryGetValue(CookieNombre, out var nombre))
            {
                UsuarioActivoNombre = Uri.UnescapeDataString(nombre);
            }
        }
    }

    public async Task EstablecerAsync(int idUsuario, string nombre)
    {
        UsuarioActivoId = idUsuario;
        UsuarioActivoNombre = nombre;
        OnChange?.Invoke();

        try
        {
            await _js.InvokeVoidAsync("agoyanSesion.set", CookieId, idUsuario.ToString());
            await _js.InvokeVoidAsync("agoyanSesion.set", CookieNombre, nombre);
        }
        catch (JSDisconnectedException) { /* la pestaña se cerró justo al cambiar — no pasa nada */ }
    }

    public async Task LimpiarAsync()
    {
        UsuarioActivoId = null;
        UsuarioActivoNombre = null;
        OnChange?.Invoke();

        try
        {
            await _js.InvokeVoidAsync("agoyanSesion.clear", CookieId);
            await _js.InvokeVoidAsync("agoyanSesion.clear", CookieNombre);
        }
        catch (JSDisconnectedException) { }
    }
}
