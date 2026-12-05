namespace Propuesta.Contenido;

/// <summary>
/// 🌹 TODO lo que dice la app vive aquí. Cambia los textos, la hora o el plan
/// y vuelve a publicar (un push a main) — no hay base de datos.
/// </summary>
public static class Plan
{
    // ───────── Personas ─────────
    /// <summary>Su nombre (o como le dices de cariño). Vacío = "Para ti".</summary>
    public const string NombreElla = "";

    /// <summary>Tu nombre, para firmar la invitación. Vacío = sin firma.</summary>
    public const string NombreEl = "";

    /// <summary>
    /// Tu número de WhatsApp con indicativo y sin "+" (ej: 573001234567).
    /// Si lo llenas, al final aparece un botón para que ella te avise que dijo que sí.
    /// </summary>
    public const string WhatsAppNumero = "";

    // ───────── Fecha y lugar ─────────
    /// <summary>Inicio del plan, hora de Colombia (UTC-5).</summary>
    public static readonly DateTimeOffset Inicio = new(2026, 12, 7, 18, 0, 0, TimeSpan.FromHours(-5));

    /// <summary>Cuánto dura el plan (para el evento del calendario).</summary>
    public static readonly TimeSpan Duracion = TimeSpan.FromHours(5);

    /// <summary>Lugar que aparece en el calendario. Puede ser "Sorpresa".</summary>
    public const string Lugar = "Sorpresa 🤫";

    /// <summary>Título del evento en el calendario.</summary>
    public const string TituloEvento = "Nuestro 7 de diciembre 🌹";

    // ───────── La carta (se escribe letra por letra) ─────────
    public static readonly string[] Mensajes =
    [
        "Antes que nada… gracias por abrir esto 🌹",
        "Quería hacer algo diferente para ti, algo que no se quedara en un simple mensaje.",
        "Así que pensé en lo que más te gusta: el rojo, las rosas rojas… y las uvas 🍇",
        "Con eso armé este pequeño detalle, hecho solo para ti.",
        "Tengo una propuesta… pero primero déjame decirte algunas cosas.",
    ];

    // ───────── 7 rosas, 7 razones ─────────
    public static readonly string[] Razones =
    [
        "Por tu sonrisa, que tiene la mala costumbre de alegrarme el día.",
        "Porque hablar contigo se siente fácil, como si te conociera de siempre.",
        "Por tu forma de ser: auténtica, linda y única.",
        "Porque contigo hasta lo más simple se vuelve especial.",
        "Por esa mirada tuya que no se me sale de la cabeza.",
        "Porque eres dulce, como las uvas que tanto te gustan 🍇",
        "Y porque, igual que el rojo, eres imposible de ignorar ❤️",
    ];

    // ───────── El plan (cada uva revela un momento) ─────────
    // ✏️ Pendiente: reemplazar con el plan real.
    public static readonly Momento[] Momentos =
    [
        new("6:00 p. m.", "🌹", "Paso por ti", "Tú solo ponte linda (aunque eso ya lo tienes resuelto)."),
        new("6:30 p. m.", "✨", "Primera parada", "Un lugar que elegí pensando en ti. Por ahora es secreto 🤫"),
        new("8:00 p. m.", "🍽️", "Comida rica", "Porque un buen plan siempre incluye algo delicioso."),
        new("9:30 p. m.", "🕯️", "Final especial", "Una sorpresa para cerrar la noche como te mereces."),
    ];

    /// <summary>Un detalle extra que se muestra en la invitación.</summary>
    public const string Nota = "Lleva tu sonrisa… y algo rojo, si quieres 😉";

    // ───────── La pregunta ─────────
    public const string PreguntaAntes = "¿Me regalas tu";
    public const string PreguntaResaltado = "7 de diciembre";
    public const string PreguntaDespues = "?";

    public static readonly string[] RespuestasAlNo =
    [
        "¿Segura? 🥺",
        "Piénsalo otra vez…",
        "Las rosas se van a marchitar 🥀",
        "Las uvas se pusieron tristes 🍇",
        "Ese botón es muy tímido 🙈",
        "Creo que ya sabes la respuesta 😌",
        "Está bien, te doy una ayudita…",
    ];

    // ───────── Final ─────────
    public const string TituloSi = "¡Dijiste que sí!";
    public const string MensajeSi = "Me acabas de alegrar el año. Prometo que va a ser un día bonito, de esos que dan ganas de repetir.";
    public const string MensajeWhatsApp = "¡Sí acepto! 🌹🍇 Nos vemos el 7 de diciembre.";

    // ───────── Ayudas (no hace falta tocarlas) ─────────
    public static string ParaQuien => string.IsNullOrWhiteSpace(NombreElla) ? "Para ti" : $"Para {NombreElla}";

    public static DateTimeOffset Fin => Inicio + Duracion;

    public static string DiaSemana => Inicio.DayOfWeek switch
    {
        DayOfWeek.Monday => "Lunes",
        DayOfWeek.Tuesday => "Martes",
        DayOfWeek.Wednesday => "Miércoles",
        DayOfWeek.Thursday => "Jueves",
        DayOfWeek.Friday => "Viernes",
        DayOfWeek.Saturday => "Sábado",
        _ => "Domingo",
    };

    public static string Mes => Inicio.Month switch
    {
        1 => "enero", 2 => "febrero", 3 => "marzo", 4 => "abril", 5 => "mayo", 6 => "junio",
        7 => "julio", 8 => "agosto", 9 => "septiembre", 10 => "octubre", 11 => "noviembre", _ => "diciembre",
    };

    public static string FechaLarga => $"{DiaSemana}, {Inicio.Day} de {Mes}";

    public static string Hora
    {
        get
        {
            var h = Inicio.Hour % 12 == 0 ? 12 : Inicio.Hour % 12;
            var sufijo = Inicio.Hour < 12 ? "a. m." : "p. m.";
            return $"{h}:{Inicio.Minute:00} {sufijo}";
        }
    }
}

public sealed record Momento(string Hora, string Icono, string Titulo, string Descripcion);
