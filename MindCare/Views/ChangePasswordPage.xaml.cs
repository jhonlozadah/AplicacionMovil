using MindCare.Models;
using MindCare.Services;
using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ChangePasswordPage : ContentPage
    {
        private User _user;

        public ChangePasswordPage(User user)
        {
            InitializeComponent();
            _user = user;
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (EntryActual.Text != _user.Password)
            {
                await DisplayAlert("Error", "La contraseña actual es incorrecta", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EntryNueva.Text) || EntryNueva.Text.Length < 8)
            {
                await DisplayAlert("Error", "La nueva contraseña debe tener al menos 8 caracteres", "OK");
                return;
            }

            if (EntryNueva.Text != EntryConfirmar.Text)
            {
                await DisplayAlert("Error", "Las contraseñas no coinciden", "OK");
                return;
            }

            _user.Password = EntryNueva.Text;
            var db = await UserDatabase.Inicializar();
            await db.UpdateUserAsync(_user);

            await DisplayAlert("Éxito", "Contraseña actualizada correctamente", "OK");
            await Navigation.PopAsync();
        }

    }
}
