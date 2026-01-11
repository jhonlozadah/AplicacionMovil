using MindCare.Models;
using MindCare.Services;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    public partial class IndexPage : ContentPage
    {
        private User usuarioActual;
        private string username;


        private TimeSpan tiempoRestante;
        private bool estaContando = false;
        private bool usuarioCargado = false;

        public IndexPage(string username)
        {
            InitializeComponent();
            CargarUsuario(username);
            VerificarDisponibilidadTest();
            NavigationPage.SetHasBackButton(this, false);
        }

        private async void CargarUsuario(string username)
        {
            var db = await UserDatabase.Inicializar();
            usuarioActual = await db.ObtenerUsuarioPorUsernameAsync(username);

            if (usuarioActual != null)
            {
                this.username = username; 
                WelcomeLabel.Text = $"Bienvenido {usuarioActual.FirstName} {usuarioActual.LastName}";
                usuarioCargado = true;
            }
            else
            {
                await DisplayAlert("Error", "Usuario no encontrado", "OK");
            }
        }

        private void VerificarDisponibilidadTest()
        {
            if (Application.Current.Properties.ContainsKey("ultimaVezTest"))
            {
                if (DateTime.TryParse(Application.Current.Properties["ultimaVezTest"]?.ToString(), out DateTime ultimaVez))
                {
                    var ahora = DateTime.Now;
                    var diferencia = ahora - ultimaVez;

                    if (diferencia.TotalSeconds < 2)
                    {
                        tiempoRestante = TimeSpan.FromSeconds(2) - diferencia;
                        IniciarCuentaRegresiva();

                        int delayEnMilisegundos = (int)tiempoRestante.TotalMilliseconds;
                        DependencyService.Get<IProgramarNotificacionService>()?.ProgramarEnMilisegundos(delayEnMilisegundos);

                        return;
                    }
                }

                Application.Current.Properties.Remove("ultimaVezTest");
            }

            // 🔓 El botón queda siempre habilitado
            btnIniciar.IsEnabled = true;
            btnIniciar.Text = "Iniciar Test";

            DependencyService.Get<INotificationService>()?.ShowNotification(
                "Test disponible",
                "Ya puedes realizar el test nuevamente."
            );
        }

        private void IniciarCuentaRegresiva()
        {
            estaContando = true;

            // ❌ Comentado para que NO se bloquee el botón durante la cuenta regresiva
            // btnIniciar.IsEnabled = false;

            ActualizarTextoBoton();

            Device.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                if (tiempoRestante.TotalSeconds > 0)
                {
                    tiempoRestante = tiempoRestante.Subtract(TimeSpan.FromSeconds(1));
                    ActualizarTextoBoton();
                    return true; // ⏳ El timer sigue corriendo
                }
                else
                {
                    estaContando = false;

                    // ❌ Comentado para que no haga falta volver a habilitarlo
                    // btnIniciar.IsEnabled = true;

                    btnIniciar.Text = "Iniciar Test";
                    return false; // ⏹ Se detiene el timer
                }
            });
        }

        private void ActualizarTextoBoton()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                btnIniciar.Text = $"Disponible en {tiempoRestante.Hours:D2}:{tiempoRestante.Minutes:D2}:{tiempoRestante.Seconds:D2}";
            });
        }

        private async void BtnIniciar_Clicked(object sender, EventArgs e)
        {
            if (estaContando)
                return;

            bool aceptar = await DisplayAlert(
                "Reglas del Test",
                "Este test consta de 10 preguntas seleccionadas aleatoriamente. Debes responder con sinceridad. Solo puedes realizar el test una vez cada 24 horas.",
                "Iniciar",
                "Cancelar");

            if (aceptar)
            {
                Application.Current.Properties["ultimaVezTest"] = DateTime.Now;
                await Application.Current.SavePropertiesAsync();

                await Navigation.PushAsync(new TestPage(usuarioActual.Username));

                tiempoRestante = TimeSpan.FromHours(24);
                IniciarCuentaRegresiva();
            }
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProfilePage(usuarioActual.Username));
        }


        private async void OnIAButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChatPage(usuarioActual.Username));
        }

        private async void OnGameButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DifficultyPage(username));
        }

        private async void BtnVerProgreso_Clicked(object sender, EventArgs e)
        {
            if (!usuarioCargado || usuarioActual == null)
            {
                await DisplayAlert("Espere", "Cargando datos del usuario. Intenta de nuevo en unos segundos.", "OK");
                return;
            }

            await Navigation.PushAsync(new GraficoProgresoPage(usuarioActual));
        }
        private async void OnEmocionDetector_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MainPage(usuarioActual.Username));
        }
        private async void BtnHistorial_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HistorialPage(username));
        }

    }
}
