using System.Text;
using static System.FormattableString;

namespace Propuesta.Componentes;

/// <summary>
/// Ilustraciones SVG (rosas, uvas, lazo, pétalos) generadas en C#.
/// Se dibujan una sola vez en <see cref="Definiciones"/> y luego se reutilizan con &lt;use href="#..."&gt;.
/// </summary>
public static class Dibujos
{
    /// <summary>Posiciones de las uvas del racimo decorativo (viewBox 0 0 100 100).</summary>
    private static readonly (int X, int Y)[] UvasDecorativas =
    [
        (22, 32), (41, 30), (60, 31), (79, 34),
        (31, 49), (50, 48), (69, 50),
        (40, 66), (60, 66),
        (50, 83),
    ];

    // Va después de UvasDecorativas: los campos estáticos se inicializan en orden.
    public static readonly string Definiciones = Crear();

    private static string Crear()
    {
        var sb = new StringBuilder();
        sb.Append("""<svg class="svg-defs" width="0" height="0" aria-hidden="true" focusable="false"><defs>""");

        // ── Degradados ──
        sb.Append("""
            <linearGradient id="rp1" x1="0" y1="1" x2="0" y2="0"><stop offset="0" stop-color="#4a000b"/><stop offset=".55" stop-color="#9d0208"/><stop offset="1" stop-color="#d00000"/></linearGradient>
            <linearGradient id="rp2" x1="0" y1="1" x2="0" y2="0"><stop offset="0" stop-color="#5c0011"/><stop offset=".55" stop-color="#b5121b"/><stop offset="1" stop-color="#e01e2b"/></linearGradient>
            <linearGradient id="rp3" x1="0" y1="1" x2="0" y2="0"><stop offset="0" stop-color="#6a040f"/><stop offset=".6" stop-color="#c9182c"/><stop offset="1" stop-color="#ec3b46"/></linearGradient>
            <linearGradient id="rp4" x1="0" y1="1" x2="0" y2="0"><stop offset="0" stop-color="#7a0a14"/><stop offset="1" stop-color="#f04a55"/></linearGradient>
            <radialGradient id="r-centro"><stop offset="0" stop-color="#3d0008"/><stop offset="1" stop-color="#9d0208"/></radialGradient>
            <linearGradient id="r-capullo" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#ff5a64"/><stop offset=".5" stop-color="#c1121f"/><stop offset="1" stop-color="#5c0011"/></linearGradient>
            <linearGradient id="g-hoja" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#74c69d"/><stop offset="1" stop-color="#1b4332"/></linearGradient>
            <linearGradient id="g-vid" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#95d5b2"/><stop offset=".5" stop-color="#40916c"/><stop offset="1" stop-color="#1b4332"/></linearGradient>
            <radialGradient id="g-uva" cx=".5" cy=".5" r=".5" fx=".33" fy=".28"><stop offset="0" stop-color="#e9c8ff"/><stop offset=".18" stop-color="#a45ee5"/><stop offset=".5" stop-color="#6a1b9a"/><stop offset=".82" stop-color="#3c096c"/><stop offset="1" stop-color="#240046"/></radialGradient>
            <linearGradient id="g-lazo" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ff5a64"/><stop offset=".5" stop-color="#c1121f"/><stop offset="1" stop-color="#7a0a14"/></linearGradient>
            <linearGradient id="g-petalo" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#ff6b75"/><stop offset=".55" stop-color="#d00000"/><stop offset="1" stop-color="#7a0a14"/></linearGradient>
            <linearGradient id="g-petalo-oscuro" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#e5383b"/><stop offset=".6" stop-color="#9d0208"/><stop offset="1" stop-color="#4a000b"/></linearGradient>
            <linearGradient id="g-tallo" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#40916c"/><stop offset="1" stop-color="#1b4332"/></linearGradient>
            """);

        // ── Rosa abierta (vista desde arriba, pétalos en espiral áurea) ──
        sb.Append("""<g id="rosetta">""");
        const int petalos = 17;
        for (var i = 0; i < petalos; i++)
        {
            var t = i / (double)(petalos - 1);
            var largo = 47 - 33 * Math.Pow(t, 0.85);
            var ancho = largo * 0.56;
            var angulo = i * 137.5;
            var degradado = t < .3 ? "rp1" : t < .55 ? "rp2" : t < .8 ? "rp3" : "rp4";
            sb.Append(Invariant($"""<path d="{Petalo(largo + 1.5, ancho + 1.5)}" transform="rotate({angulo + 4:0.#})" fill="#2a0006" opacity=".35"/>"""));
            sb.Append(Invariant($"""<path d="{Petalo(largo, ancho)}" transform="rotate({angulo:0.#})" fill="url(#{degradado})" stroke="#3d0008" stroke-opacity=".4" stroke-width=".6"/>"""));
        }
        sb.Append("""<circle r="8" fill="url(#r-centro)"/><path d="M-1,-1 C-1,-4 4,-4 4,0 C4,5 -4,6 -5,0 C-6,-6 2,-9 6,-5" fill="none" stroke="#ff6b75" stroke-opacity=".75" stroke-width="1.3" stroke-linecap="round"/>""");
        sb.Append("</g>");

        // ── Botón de rosa (cerrado) ──
        sb.Append("""
            <g id="capullo">
              <path d="M0 -38 C -24 -16, -22 20, 0 28 C 22 20, 24 -16, 0 -38Z" fill="url(#r-capullo)"/>
              <path d="M0 -38 C 12 -24, 14 0, 5 26" fill="none" stroke="#5c0011" stroke-opacity=".6" stroke-width="2"/>
              <path d="M-3 -28 C -14 -12, -12 8, -3 22" fill="none" stroke="#ff8a8f" stroke-opacity=".55" stroke-width="1.6"/>
              <path d="M0 34 C -12 30, -22 18, -25 4 C -15 12, -8 20, 0 24 C 8 20, 15 12, 25 4 C 22 18, 12 30, 0 34Z" fill="url(#g-hoja)"/>
              <path d="M0 36 C -5 26, -5 14, 0 4 C 5 14, 5 26, 0 36Z" fill="#2d6a4f"/>
            </g>
            """);

        // ── Hoja de rosa ──
        sb.Append("""
            <g id="hoja">
              <path d="M0 0 C -12 -10, -12 -28, 0 -38 C 12 -28, 12 -10, 0 0Z" fill="url(#g-hoja)"/>
              <path d="M0 -2 L0 -34" stroke="#1b4332" stroke-opacity=".5" stroke-width="1"/>
            </g>
            """);

        // ── Hoja de parra ──
        sb.Append("""
            <g id="hoja-vid">
              <path d="M50 95 C 46 82, 32 84, 22 76 C 28 72, 18 62, 8 60 C 18 54, 14 44, 6 36 C 20 36, 26 30, 28 20 C 36 28, 44 26, 50 6 C 56 26, 64 28, 72 20 C 74 30, 80 36, 94 36 C 86 44, 82 54, 92 60 C 82 62, 72 72, 78 76 C 68 84, 54 82, 50 95Z" fill="url(#g-vid)"/>
              <path d="M50 92 L50 14 M50 70 L22 44 M50 70 L78 44 M50 82 L26 70 M50 82 L74 70" stroke="#1b4332" stroke-opacity=".45" stroke-width="1.6" fill="none" stroke-linecap="round"/>
            </g>
            """);

        // ── Racimo de uvas (decorativo) ──
        sb.Append("""<g id="racimo">""");
        sb.Append("""<path d="M50 2 C 52 8, 50 14, 50 22" stroke="#6b4226" stroke-width="3.5" fill="none" stroke-linecap="round"/>""");
        sb.Append("""<path d="M48 12 C 38 6, 30 14, 34 20 C 37 24, 42 20, 39 16" stroke="#52b788" stroke-width="1.6" fill="none" stroke-linecap="round"/>""");
        sb.Append("""<use href="#hoja-vid" transform="translate(52 -6) rotate(28) scale(.42)"/>""");
        foreach (var (x, y) in UvasDecorativas)
        {
            sb.Append(Invariant($"""<circle cx="{x}" cy="{y}" r="11.5" fill="url(#g-uva)"/>"""));
        }
        sb.Append("</g>");

        // ── Lazo ──
        sb.Append("""
            <g id="lazo">
              <path d="M-3 2 C -10 16, -18 28, -26 38 L -15 38 C -8 27, -2 15, 1 4Z" fill="#9d0208"/>
              <path d="M3 2 C 10 16, 18 28, 26 38 L 15 38 C 8 27, 2 15, -1 4Z" fill="#7a0a14"/>
              <path d="M0 0 C -10 -22, -44 -26, -42 -4 C -40 12, -14 8, 0 0Z" fill="url(#g-lazo)"/>
              <path d="M0 0 C 10 -22, 44 -26, 42 -4 C 40 12, 14 8, 0 0Z" fill="url(#g-lazo)"/>
              <path d="M-6 -3 C -16 -14, -32 -16, -34 -6" stroke="#ff8a8f" stroke-opacity=".6" stroke-width="2" fill="none" stroke-linecap="round"/>
              <path d="M6 -3 C 16 -14, 32 -16, 34 -6" stroke="#ff8a8f" stroke-opacity=".6" stroke-width="2" fill="none" stroke-linecap="round"/>
              <ellipse rx="7.5" ry="8.5" fill="#b5121b" stroke="#6a040f" stroke-width="1"/>
            </g>
            """);

        // ── Pétalos sueltos ──
        sb.Append("""<path id="petalo" d="M15 1 C 27 7, 29 21, 15 29 C 6 24, 1 15, 4 8 C 6 4, 10 2, 15 1Z" fill="url(#g-petalo)"/>""");
        sb.Append("""<path id="petalo-oscuro" d="M15 1 C 27 7, 29 21, 15 29 C 6 24, 1 15, 4 8 C 6 4, 10 2, 15 1Z" fill="url(#g-petalo-oscuro)"/>""");
        sb.Append("""<path id="corazon" d="M15 27 C 6 20, 1 14, 1 9 C 1 4.5, 4.5 1.5, 8.5 1.5 C 11.5 1.5, 13.8 3.3, 15 5.6 C 16.2 3.3, 18.5 1.5, 21.5 1.5 C 25.5 1.5, 29 4.5, 29 9 C 29 14, 24 20, 15 27Z" fill="url(#g-lazo)"/>""");

        sb.Append("</defs></svg>");
        return sb.ToString();
    }

    private static string Petalo(double largo, double ancho) => Invariant(
        $"M0,0 C{-ancho:0.##},{-0.18 * largo:0.##} {-ancho * 1.05:0.##},{-largo:0.##} 0,{-largo:0.##} C{ancho * 1.05:0.##},{-largo:0.##} {ancho:0.##},{-0.18 * largo:0.##} 0,0Z");
}
