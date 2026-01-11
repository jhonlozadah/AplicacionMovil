using MindCare.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    public partial class RecoverPasswordPage : ContentPage
    {
        private string verificationCode;
        private DateTime codeGeneratedAt;

        public RecoverPasswordPage()
        {
            InitializeComponent();
        }

        private async void OnVerifyClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(emailEntry.Text))
            {
                await DisplayAlert("Error", "Por favor ingresa tu correo electrónico.", "OK");
                return;
            }

            var user = await App.Database.GetUserByEmailAsync(emailEntry.Text);

            if (user != null)
            {
                verificationCode = new Random().Next(100000, 999999).ToString();
                codeGeneratedAt = DateTime.UtcNow;

                bool sent = await BrevoEmailService.SendVerificationEmailAsync(user.Email, user.FirstName, verificationCode);

                if (sent)
                    await DisplayAlert("Código enviado", "Revisa tu correo electrónico. El código expira en 5 minutos.", "OK");
                else
                    await DisplayAlert("Error", "No se pudo enviar el correo. Inténtalo más tarde.", "OK");
            }
            else
            {
                await DisplayAlert("Error", "No existe una cuenta registrada con ese correo.", "OK");
            }
        }

        private async void OnResetPasswordClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(codeEntry.Text) ||
                string.IsNullOrWhiteSpace(newPasswordEntry.Text) ||
                string.IsNullOrWhiteSpace(repeatNewPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Completa todos los campos.", "OK");
                return;
            }

            if ((DateTime.UtcNow - codeGeneratedAt).TotalMinutes > 5)
            {
                await DisplayAlert("Código expirado", "El código de verificación ha expirado. Solicita uno nuevo.", "OK");
                return;
            }

            if (codeEntry.Text != verificationCode)
            {
                await DisplayAlert("Error", "El código de verificación no es correcto.", "OK");
                return;
            }

            if (newPasswordEntry.Text != repeatNewPasswordEntry.Text)
            {
                await DisplayAlert("Error", "Las contraseñas no coinciden.", "OK");
                return;
            }

            if (newPasswordEntry.Text.Length < 8)
            {
                await DisplayAlert("Error", "La nueva contraseña debe tener al menos 8 caracteres.", "OK");
                return;
            }

            var user = await App.Database.GetUserByEmailAsync(emailEntry.Text);
            if (user != null)
            {
                user.Password = newPasswordEntry.Text;
                await App.Database.UpdateUserAsync(user);

                await DisplayAlert("Éxito", "Tu contraseña ha sido restablecida.", "OK");
                await Navigation.PopToRootAsync();
            }
            else
            {
                await DisplayAlert("Error", "Ocurrió un error inesperado. Inténtalo de nuevo.", "OK");
            }
        }

    }
}