using Microcharts;
using MindCare.Models;
using MindCare.Services;
using SkiaSharp;
using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    public partial class GraficoProgresoPage : ContentPage
    {
        private User usuarioActual;

        public GraficoProgresoPage(User usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            MostrarGrafico();
        }

        private void MostrarGrafico()
        {
            var resultados = ResultadosService.ObtenerResultados()
                .OrderBy(r => r.Fecha)
                .ToList();

            var entries = resultados.Select(r => new ChartEntry(r.Puntaje)
            {
                Label = r.Fecha.ToString("dd/MM"),
                ValueLabel = r.Puntaje.ToString(),
                Color = ObtenerColorEstado(r.Estado),
                TextColor = SKColors.Black
            }).ToList();

            graficoView.Chart = new BarChart { Entries = entries };

            btnGenerarInforme.IsVisible = resultados.Count == 7;
        }

        private SKColor ObtenerColorEstado(string estado)
        {
            switch (estado)
            {
                case "Sufriendo":
                    return SKColors.Red;
                case "Manejando":
                    return SKColors.Orange;
                case "Mejorando":
                    return SKColors.Blue;
                case "Prosperando":
                    return SKColors.Green;
                default:
                    return SKColors.Gray;
            }
        }

        private async void BtnGenerarInforme_Clicked(object sender, EventArgs e)
        {
            try
            {
                string nombreCompleto = $"{usuarioActual.FirstName} {usuarioActual.LastName}";

                var pdfBytes = InformeService.GenerarInformeSemanal(nombreCompleto);

                string nombreArchivo = $"InformeSemanal_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                var saver = DependencyService.Get<IPdfSaver>();
                string ruta = saver.GuardarPdf(nombreArchivo, pdfBytes);

                await DisplayAlert("Informe Generado", $"El informe fue guardado en:\n{ruta}", "OK");

                string accion = await DisplayActionSheet("¿Qué deseas hacer ahora?", "Cancelar", null, "Compartir informe", "Cerrar");

                if (accion == "Compartir informe")
                {
                    var shareService = DependencyService.Get<IShareService>();
                    shareService.CompartirArchivo(ruta);
                }

                ResultadosService.ReiniciarResultados();
                MostrarGrafico();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo generar el informe: {ex.Message}", "OK");
            }
        }
    }
}
