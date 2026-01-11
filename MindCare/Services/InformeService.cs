using PdfSharpCore.Drawing;
using PdfSharpCore.Drawing.Layout;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MindCare.Services
{
    public static class InformeService
    {
        public static byte[] GenerarInformeSemanal(string nombreCompleto)
        {
            GlobalFontSettings.FontResolver = new FontResolver();

            var resultados = ResultadosService.ObtenerResultados();
            if (resultados == null || !resultados.Any())
                throw new InvalidOperationException("No hay resultados disponibles para generar el informe.");

            var documento = new PdfDocument();
            var fuenteTitulo = new XFont("OpenSans", 20, XFontStyle.Bold);
            var fuenteIntro = new XFont("OpenSans", 12, XFontStyle.Regular);
            var fuenteTexto = new XFont("OpenSans", 11, XFontStyle.Regular);
            var fuenteEstado = new XFont("OpenSans", 13, XFontStyle.BoldItalic);
            var fuenteRecomendacion = new XFont("OpenSans", 11, XFontStyle.Italic);
            var fuenteFecha = new XFont("OpenSans", 10, XFontStyle.Regular);
            var fuenteInspiracion = new XFont("OpenSans", 11, XFontStyle.BoldItalic);

            XImage logoPequeño = null;
            XImage marcaAgua = null;

            using (var logoStream = typeof(InformeService).GetTypeInfo().Assembly
                .GetManifestResourceStream("MindCare.Resource.logologin.png"))
            {
                if (logoStream != null)
                    logoPequeño = XImage.FromStream(() => logoStream);
            }

            using (var marcaAguaStream = typeof(InformeService).GetTypeInfo().Assembly
                .GetManifestResourceStream("MindCare.Resource.logotransparente.png"))
            {
                if (marcaAguaStream != null)
                    marcaAgua = XImage.FromStream(() => marcaAguaStream);
            }


            var pagina = documento.AddPage();
            pagina.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(pagina);
            var tf = new XTextFormatter(gfx);

            int y = 40;

            if (marcaAgua != null)
            {
                gfx.Save();
                gfx.DrawImage(marcaAgua, (pagina.Width - 200) / 2, (pagina.Height - 200) / 2, 200, 200);
                gfx.Restore();
            }

            if (logoPequeño != null)
            {
                gfx.DrawImage(logoPequeño, 40, y, 65, 65);
            }

            gfx.DrawString("INFORME SEMANAL DE SALUD MENTAL", fuenteTitulo, XBrushes.DarkSlateBlue,
                new XRect(140, y + 20, pagina.Width - 180, 40), XStringFormats.TopLeft);
            y += 90;

            gfx.DrawString($"Emitido para: {nombreCompleto}", fuenteTexto, XBrushes.Black, 40, y);
            y += 25;

            string introduccion = $"Hola {nombreCompleto}, gracias por usar MindCare. Esta semana realizaste un seguimiento diario de tu salud mental. Este informe resume tu evolución emocional y te brinda recomendaciones personalizadas.";
            var rectIntro = new XRect(40, y, pagina.Width - 80, 80);
            tf.DrawString(introduccion, fuenteIntro, XBrushes.Black, rectIntro);
            y += (int)rectIntro.Height + 10;

            gfx.DrawLine(new XPen(XColors.LightGray, 0.7), 40, y, pagina.Width - 40, y);
            y += 20;

            gfx.DrawString("📝 Resultados diarios del test:", fuenteEstado, XBrushes.DarkSlateBlue, 40, y);
            y += 25;

            foreach (var r in resultados.OrderBy(r => r.Fecha))
            {
                if (y > pagina.Height - 160)
                {
                    pagina = documento.AddPage();
                    pagina.Size = PdfSharpCore.PageSize.A4;
                    gfx = XGraphics.FromPdfPage(pagina);
                    tf = new XTextFormatter(gfx);
                    y = 40;

                    if (marcaAgua != null)
                    {
                        gfx.Save();
                        gfx.DrawImage(marcaAgua, (pagina.Width - 200) / 2, (pagina.Height - 200) / 2, 200, 200);
                        gfx.Restore();
                    }

                    if (logoPequeño != null)
                    {
                        gfx.DrawImage(logoPequeño, 40, y, 65, 65);
                    }

                    y += 70;
                }

                gfx.DrawString($"📅 {r.Fecha:dddd dd/MM/yyyy}", fuenteTexto, XBrushes.Black, 50, y);
                y += 18;
                gfx.DrawString($"   • Puntaje: {r.Puntaje}    Estado: {r.Estado}", fuenteTexto, ObtenerColorPdf(r.Estado), 60, y);
                y += 22;
            }

            y += 10;

            var estadoFinal = resultados
                .GroupBy(r => r.Estado)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "No determinado";

            gfx.DrawString($"📊 Estado emocional predominante: {estadoFinal}", fuenteEstado, ObtenerColorPdf(estadoFinal), 40, y);
            y += 30;

            gfx.DrawLine(new XPen(XColors.LightGray, 0.7), 40, y, pagina.Width - 40, y);
            y += 20;

            gfx.DrawString("💡 Recomendaciones personalizadas:", fuenteEstado, XBrushes.DarkGreen, 40, y);
            y += 25;

            string recomendacionFinal = ObtenerRecomendacion(estadoFinal);
            var recomendacionesAdicionales = ObtenerRecomendacionesAdicionales(estadoFinal);

            int altoCaja = 20 + (1 + recomendacionesAdicionales.Count) * 25;
            if (y + altoCaja + 80 > pagina.Height)
            {
                pagina = documento.AddPage();
                pagina.Size = PdfSharpCore.PageSize.A4;
                gfx = XGraphics.FromPdfPage(pagina);
                tf = new XTextFormatter(gfx);
                y = 40;

                if (marcaAgua != null)
                {
                    gfx.Save();
                    gfx.DrawImage(marcaAgua, (pagina.Width - 200) / 2, (pagina.Height - 200) / 2, 200, 200);
                    gfx.Restore();
                }

                if (logoPequeño != null)
                {
                    gfx.DrawImage(logoPequeño, 40, y, 65, 65);
                }

                y += 70;
            }

            var rectFondo = new XRect(40, y, pagina.Width - 80, altoCaja);
            gfx.DrawRoundedRectangle(new XSolidBrush(XColors.Beige), rectFondo, new XSize(10, 10));

            int yTexto = y + 10;
            tf.DrawString("• " + recomendacionFinal, fuenteRecomendacion, XBrushes.Black,
                new XRect(50, yTexto, pagina.Width - 100, 25));
            yTexto += 25;

            foreach (var rec in recomendacionesAdicionales)
            {
                tf.DrawString("• " + rec, fuenteRecomendacion, XBrushes.Black,
                    new XRect(50, yTexto, pagina.Width - 100, 25));
                yTexto += 25;
            }

            y += altoCaja + 20;

            gfx.DrawLine(new XPen(XColors.LightGray, 0.7), 40, y, pagina.Width - 40, y);
            y += 20;

            gfx.DrawString($"📅 Fecha de emisión: {DateTime.Now:dd MMMM yyyy}", fuenteFecha, XBrushes.Gray,
                new XRect(40, y, pagina.Width - 80, 30), XStringFormats.TopLeft);
            y += 30;

            string frase = "\"No tienes que tenerlo todo resuelto para empezar a avanzar. Lo importante es que sigas caminando.\"";
            tf.Alignment = XParagraphAlignment.Center;
            tf.DrawString(frase, fuenteInspiracion, XBrushes.DarkSlateGray,
                new XRect(40, y, pagina.Width - 80, 50));
            tf.Alignment = XParagraphAlignment.Left;
            y += 40;

            gfx.DrawString("Atentamente,\nEquipo de MindCare 💙", fuenteFecha, XBrushes.DarkBlue,
                new XRect(40, y, pagina.Width - 80, 30), XStringFormats.TopLeft);

            var stream = new MemoryStream();
            documento.Save(stream, false);
            return stream.ToArray();
        }
        private static XBrush ObtenerColorPdf(string estado)
        {
            switch (estado)
            {
                case "Sufriendo":
                    return XBrushes.Red;
                case "Manejando":
                    return XBrushes.Orange;
                case "Mejorando":
                    return XBrushes.SteelBlue;
                case "Prosperando":
                    return XBrushes.Green;
                default:
                    return XBrushes.Gray;
            }
        }
        private static string ObtenerRecomendacion(string estado)
        {
            switch (estado)
            {
                case "Sufriendo":
                    return "Busca ayuda profesional y conéctate con personas que te escuchen.";
                case "Manejando":
                    return "Refuerza tus hábitos y trabaja en tu bienestar con intención.";
                case "Mejorando":
                    return "Sigue cultivando tus fortalezas y tu bienestar emocional.";
                case "Prosperando":
                    return "Inspira a otros y continúa con tu crecimiento personal.";
                default:
                    return "Recomendación no disponible.";
            }
        }
        private static List<string> ObtenerRecomendacionesAdicionales(string estado)
        {
            switch (estado)
            {
                case "Sufriendo":
                    return new List<string>
                    {
                        "No tengas miedo de pedir apoyo: hablar ayuda.",
                        "Evita el aislamiento, mantente en contacto con tus seres queridos.",
                        "Dedica unos minutos diarios a la respiración consciente o meditación guiada."
                    };
                case "Manejando":
                    return new List<string>
                    {
                        "Anota tus emociones en un diario personal.",
                        "Establece metas pequeñas y alcanzables cada día.",
                        "Evita la sobreexigencia: date permiso para descansar."
                    };
                case "Mejorando":
                    return new List<string>
                    {
                        "Reconoce tus logros semanales, por pequeños que sean.",
                        "Comparte actividades con personas positivas.",
                        "Sigue reforzando tus rutinas saludables."
                    };
                case "Prosperando":
                    return new List<string>
                    {
                        "Explora nuevas formas de crecimiento personal.",
                        "Apoya a otros que puedan necesitar orientación.",
                        "Sigue practicando la gratitud y la empatía diariamente."
                    };
                default:
                    return new List<string> { "Recomendaciones no disponibles." };
            }
        }
    }
}
