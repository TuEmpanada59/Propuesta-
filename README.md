# 🌹 Para ti — una propuesta para el 7 de diciembre 🍇

Pequeña app hecha **100 % en C#** con Blazor WebAssembly: sin base de datos, sin servidor.
Rojo, rosas rojas y uvas por todos lados. Se ve bien en celular y en computador.

## El recorrido

1. **El sobre** — un sobre rojo con sello de lacre en forma de rosa. Se toca y se abre.
2. **La carta** — mensajes que se escriben solos, letra por letra.
3. **7 rosas, 7 razones** — un ramo de botones de rosa; cada uno florece y revela una razón.
4. **El racimo del plan** — cada uva que toca revela una parte del plan del 7 de diciembre.
5. **La pregunta** — "¿Me regalas tu 7 de diciembre?". El botón "No" es tímido y se escapa 🙈.
6. **¡Sí!** — confeti de pétalos, corazones y uvas, la invitación con cuenta regresiva y un botón para guardarla en el calendario.

## Cambiar los textos y el plan

Todo está en un solo archivo: [`Propuesta/Contenido/Plan.cs`](Propuesta/Contenido/Plan.cs)

- `NombreElla`, `NombreEl` — nombres (vacíos = "Para ti").
- `WhatsAppNumero` — tu número con indicativo (ej. `573001234567`) para que ella te avise que dijo que sí.
- `Inicio`, `Duracion`, `Lugar` — fecha, hora (Colombia, UTC-5) y lugar del plan.
- `Mensajes`, `Razones`, `Momentos`, `Nota` — la carta, las 7 razones y el plan.

## Estructura

- `Propuesta/` — la app (Blazor WebAssembly): pasos, ilustraciones SVG generadas en C# y estilos.
- `Propuesta.Servidor/` — un servidor ASP.NET Core mínimo que entrega la app. Es lo que corre en Azure App Service.

## Correrla en tu computador

Necesitas el [SDK de .NET 10](https://dotnet.microsoft.com/download).

```bash
dotnet run --project Propuesta.Servidor
```

Y abre la dirección que aparece en la consola (por ejemplo `http://localhost:5180`).

## Publicarla

Cada push a la rama `QA` la publica en Azure App Service con
[`.github/workflows/qa_dte.yml`](.github/workflows/qa_dte.yml), que publica `Propuesta.Servidor`
(el servidor incluye la app).
