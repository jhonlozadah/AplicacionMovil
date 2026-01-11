using MindCare.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DifficultyPage : ContentPage
    {
        private string username;
        public DifficultyPage(string username)
        {
            InitializeComponent();
            this.username = username;
            BindingContext = new DifficultyViewModel(username);
            NavigationPage.SetHasBackButton(this, false);
        }

        private async void OnDifficultySelected(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is string difficulty)
            {
                if (difficulty.ToLower() == "difícil")
                {
                    bool aceptar = await DisplayAlert(
                        "Modo Difícil - Contrarreloj",
                        "Tendrás 1 minutos y 30 segundos para encontrar todas las parejas. ¿Deseas continuar?",
                        "Jugar",
                        "Cancelar");

                    if (!aceptar)
                        return;
                }

                await Navigation.PushAsync(new GamePage(difficulty, username));
            }
        }

        private async void OnVolverInicioClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new IndexPage(username));
        }
    }
}