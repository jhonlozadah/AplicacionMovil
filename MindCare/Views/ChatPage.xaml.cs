using MindCare.ViewModels;
using MindCare.Models;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ChatPage : ContentPage
    {
        private readonly string _username; 

        public ChatPage(string username)
        {
            InitializeComponent();
            _username = username; 
            BindingContext = new ChatViewModel(username);
        }

        private async void OnEliminarChatClicked(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet("Opciones", "Cancelar", null, "Eliminar chat");

            if (action == "Eliminar chat")
            {
                bool confirm = await DisplayAlert("Confirmar", "¿Seguro que quieres eliminar el historial del chat?", "Sí", "No");
                if (confirm && BindingContext is ChatViewModel vm)
                {
                    await vm.EliminarChatAsync();
                }
            }
        }
        private async void OnOpcionesClicked(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet("Opciones", "Cancelar", null,
                                                     "Chatear con Avatar",
                                                     "Eliminar chat");

            if (action == "Chatear con Avatar")
                OnChatAvatarClicked(sender, e);
            else if (action == "Eliminar chat")
                OnEliminarChatClicked(sender, e);
        }


        private async void OnChatAvatarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChatAvatar(_username));
        }
    }
}
