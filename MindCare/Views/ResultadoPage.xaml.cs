using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using MindCare.Models; 
using MindCare.Services;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ResultadoPage : ContentPage
    {
        private string username;

        public ResultadoPage(int puntuacionTotal, string username)
        {
            InitializeComponent();
            this.username = username;

            lblPuntuacion.Text = $"Tu resultado del test es: {puntuacionTotal} puntos.";

            string estado = "";
            Color color = Color.Gray;
            string descripcion = "";
            string recomendaciones = "";

            if (puntuacionTotal <= 7)
            {
                estado = "Sufriendo";
                color = Color.Red;
                descripcion = "Estás en un momento difícil emocionalmente. Es importante reconocer que pedir ayuda no es debilidad, sino un acto de valentía.";
                recomendaciones = "Recomendaciones:\n- Habla con alguien de confianza\n- Busca apoyo profesional\n- Intenta establecer una rutina diaria\n- Practica respiración consciente y pausas";
            }
            else if (puntuacionTotal <= 14)
            {
                estado = "Manejando";
                color = Color.Orange;
                descripcion = "Estás lidiando con tus emociones, pero aún hay aspectos que pueden mejorar para lograr bienestar más estable.";
                recomendaciones = "Recomendaciones:\n- Escribe tus pensamientos en un diario\n- Practica ejercicios de gratitud\n- Intenta mantener hábitos de sueño saludables\n- Considera un espacio terapéutico";
            }
            else if (puntuacionTotal <= 23)
            {
                estado = "Mejorando";
                color = Color.Blue;
                descripcion = "Tu estado emocional está en progreso. Ya estás desarrollando herramientas internas valiosas para afrontar la vida con más equilibrio.";
                recomendaciones = "Recomendaciones:\n- Mantén tu red de apoyo activa\n- Sigue explorando tus emociones\n- Alimenta tus pasiones y hobbies\n- Date permisos para descansar";
            }
            else
            {
                estado = "Prosperando";
                color = Color.Green;
                descripcion = "Tienes una buena relación con tu mundo emocional y herramientas sólidas para enfrentar desafíos. ¡Sigue cultivando tu bienestar!";
                recomendaciones = "Recomendaciones:\n- Comparte tu bienestar con otros\n- Inspira desde el ejemplo\n- Continúa con tus hábitos saludables\n- Disfruta tu presente con plenitud";
            }

            lblEstado.Text = $"Estado: {estado}";
            lblEstado.TextColor = color;
            lblDescripcion.Text = descripcion;
            lblRecomendaciones.Text = recomendaciones;

            var resultado = new ResultadoTest
            {
                Username = username,
                Puntaje = puntuacionTotal,
                Estado = estado,
                Fecha = DateTime.Now
            };

            ResultadosService.GuardarResultado(resultado);
        }

        private async void VolverInicio_Clicked(object sender, EventArgs e)
        {
            Application.Current.Properties["ultimaVezTest"] = DateTime.Now.ToString();
            await Application.Current.SavePropertiesAsync();

            Application.Current.MainPage = new NavigationPage(new IndexPage(username));
        }
    }
}
