using MindCare.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TestPage : ContentPage
    {
        private List<Pregunta> preguntasSeleccionadas = new List<Pregunta>();
        private Dictionary<int, int> respuestas = new Dictionary<int, int>();
        private string username;
        private bool testCompletado = false;

        public TestPage(string username)
        {
            InitializeComponent();
            this.username = username; 
            CargarPreguntas();
            NavigationPage.SetHasBackButton(this, false);
        }
        private async void CargarPreguntas()
        {
            var assembly = typeof(TestPage).GetTypeInfo().Assembly;
            Stream stream = assembly.GetManifestResourceStream("MindCare.Views.Preguntas.json");

            string json = "";
            using (var reader = new StreamReader(stream))
                json = await reader.ReadToEndAsync();

            var todasLasPreguntas = JsonConvert.DeserializeObject<List<Pregunta>>(json);

            var random = new Random();
            preguntasSeleccionadas = todasLasPreguntas.OrderBy(x => random.Next()).Take(10).ToList();

            foreach (var pregunta in preguntasSeleccionadas)
            {
                preguntasStack.Children.Add(new Label
                {
                    Text = pregunta.Texto,
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 17,
                    TextColor = Color.FromHex("#000000"),
                    Margin = new Thickness(0, 10, 0, 5)
                });

                var grupo = new StackLayout { Spacing = 8 };

                int index = 0;
                foreach (var alt in pregunta.Alternativas)
                {
                    var button = new RadioButton
                    {
                        Content = alt,
                        GroupName = $"pregunta_{pregunta.Id}",
                        Value = pregunta.Puntos[index],
                        TextColor = Color.Black,
                        FontSize = 15,
                        Margin = new Thickness(10, 0, 0, 0),
                        Visual = VisualMarker.Material
                    };


                    button.CheckedChanged += (s, e) =>
                    {
                        if (e.Value)
                            respuestas[pregunta.Id] = (int)button.Value;
                    };

                    grupo.Children.Add(button);
                    index++;
                }

                preguntasStack.Children.Add(grupo);
            }


        }
        protected override bool OnBackButtonPressed()
        {
            if (!testCompletado)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Atención", "Debes completar el test antes de salir.", "Entendido");
                });
                return true; 
            }

            return base.OnBackButtonPressed(); 
        }

        private async void CalcularResultado(object sender, EventArgs e)
        {
            int puntajeTotal = 0;
            bool todasRespondidas = true;

            foreach (var child in preguntasStack.Children)
            {
                if (child is StackLayout preguntaLayout)
                {
                    bool respondida = false;

                    foreach (var subchild in preguntaLayout.Children)
                    {
                        if (subchild is RadioButton rb && rb.IsChecked)
                        {
                            respondida = true;
                            puntajeTotal += Convert.ToInt32(rb.Value);
                            break;
                        }
                    }

                    if (!respondida)
                    {
                        todasRespondidas = false;
                        break;
                    }
                }
            }

            if (!todasRespondidas)
            {
                await DisplayAlert("Faltan respuestas", "Por favor, responde todas las preguntas antes de calcular el resultado.", "Aceptar");
                return;
            }

            loader.IsVisible = true;
            loader.IsRunning = true;

            await Task.Delay(1000);

            loader.IsRunning = false;
            loader.IsVisible = false;

            Application.Current.Properties["ultimaVezTest"] = DateTime.Now.ToString();
            await Application.Current.SavePropertiesAsync();

            testCompletado = true;

            await Navigation.PushAsync(new ResultadoPage(puntajeTotal, username));
        }
    }
}
