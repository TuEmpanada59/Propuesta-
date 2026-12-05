// Servidor mínimo para Azure App Service: entrega la app Blazor WebAssembly del proyecto Propuesta.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Archivos de la app (_framework, css, imágenes), comprimidos y con caché.
app.MapStaticAssets();

// Página principal. El index.html del cliente trae marcadores que solo se resuelven al
// publicarlo como sitio estático; aquí se resuelven al vuelo, y además se pone la URL real
// del sitio en la vista previa (og:image) para que WhatsApp muestre la imagen del ramo.
app.MapFallback(async (HttpContext contexto, IWebHostEnvironment entorno) =>
{
    var archivo = entorno.WebRootFileProvider.GetFileInfo("index.html");
    if (!archivo.Exists)
    {
        return Results.NotFound();
    }

    using var lector = new StreamReader(archivo.CreateReadStream());
    var html = (await lector.ReadToEndAsync())
        .Replace("#[.{fingerprint}]", "")
        .Replace("<link rel=\"preload\" id=\"webassembly\" />", "")
        .Replace("<script type=\"importmap\"></script>", "")
        .Replace("https://tuempanada59.github.io/Propuesta-/", $"https://{contexto.Request.Host}{contexto.Request.PathBase}/");

    contexto.Response.Headers.CacheControl = "no-cache";
    return Results.Content(html, "text/html; charset=utf-8");
});

app.Run();
