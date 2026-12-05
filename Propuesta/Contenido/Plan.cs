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
    /// <summary>El día del plan (sin hora), en Colombia (UTC-5). La cuenta regresiva llega hasta este día.</summary>
    public static readonly DateTimeOffset Inicio = new(2026, 12, 7, 0, 0, 0, TimeSpan.FromHours(-5));

    /// <summary>Lugar que aparece en el calendario. Puede ser "Sorpresa".</summary>
    public const string Lugar = "Parmesano · CC Mayorca · CC Santafé";

    /// <summary>Título del evento en el calendario.</summary>
    public const string TituloEvento = "Nuestro 7 de diciembre 🌹";

    // ───────── La carta (se escribe letra por letra) ─────────
    public static readonly string[] Mensajes =
    [
        "Antes que nada… gracias por abrir esto 🌹",
        "Quería hacer algo diferente para ti, algo que no se quedara en un simple mensaje.",
        "Así que pensé en lo que más te gusta: el rojo, las rosas rojas… y las uvas 🍇",
        "Porque te mereces detalles bonitos… y yo quiero ser quien te los dé.",
        "Pero antes, déjame decirte algunas cosas que me encantan de ti…",
    ];

    // ───────── 7 rosas, 7 razones ─────────
    public static readonly string[] Razones =
    [
        "Me encanta cómo sonríes: tu sonrisa le cambia el color a cualquier día.",
        "Me encanta cómo te brillan los ojos, sobre todo cuando algo te emociona.",
        "Me encanta tu olor; se me queda pegado aunque ya te hayas ido.",
        "Me encanta tu compañía: contigo las horas se pasan volando.",
        "Me encanta tu forma de ser, auténtica y única, que me tiene pensando en ti más de lo que admito.",
        "Me encanta hablar contigo; se siente fácil, como si te conociera de siempre.",
        "Y me encanta que seas dulce como las uvas y bonita como una rosa roja 🌹",
    ];

    // ───────── El plan (cada uva revela un momento) ─────────
        public static readonly Momento[] Momentos =
    [
        new("Al salir", "💼", "Nos escapamos del trabajo", "Apenas terminemos, salimos juntos. Ya con eso el día empieza bonito."),
        new("Almuerzo", "🍝", "Almuerzo en Parmesano", "Comida rica y, lo mejor, tu compañía al frente de mí."),
        new("Después", "🎳", "Bolos o brinquitos", "Jugar bolos en Mayorca (prometo dejarte ganar… o tal vez no 😏) o saltar en los brinquitos de Santafé. Tú escoges."),
        new("Al final", "🕯️", "Tú decides", "Si quieres, vamos a prender velitas juntos ✨, o cada uno para su casa con una sonrisa. Lo que tú decidas está perfecto."),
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
    public const string MensajeSi = "Ya sabes cómo es salir conmigo… y aun así dijiste que sí 😌 Prometo que este 7 le sube el nivel a todas las anteriores.";
    public const string MensajeWhatsApp = "¡Sí acepto! 🌹🍇 Nos vemos el 7 de diciembre.";

    // ───────── Ayudas (no hace falta tocarlas) ─────────
    public static string ParaQuien => string.IsNullOrWhiteSpace(NombreElla) ? "Para ti" : $"Para {NombreElla}";

    public static DateTimeOffset Fin => Inicio.AddDays(1);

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

}

/// <param name="Cuando">Etiqueta corta del momento (sin hora), ej. "Almuerzo".</param>
public sealed record Momento(string Cuando, string Icono, string Titulo, string Descripcion);
