using MindCare.ViewModels;
using Xamarin.CommunityToolkit.Effects;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ChatAvatar : ContentPage
    {
        public ChatAvatar(string username)
        {
            InitializeComponent();
            BindingContext = new ChatAvatarViewModel(username);
        }

        private async void OnMicStatusChanged(object sender, TouchStatusChangedEventArgs e)
        {
            if (BindingContext is ChatAvatarViewModel vm)
            {
                var button = sender as Button;

                if (button == null) return;

                if (e.Status == TouchStatus.Started)
                {
                    await button.ScaleTo(1.5, 100, Easing.CubicOut);
                    ListeningLabel.IsVisible = true;
                    vm.StartRecordingCommand.Execute(null);
                }
                else if (e.Status == TouchStatus.Completed || e.Status == TouchStatus.Canceled)
                {
                    await button.ScaleTo(1.0, 300, Easing.SpringOut);
                    ListeningLabel.IsVisible = false;
                    vm.StopRecordingCommand.Execute(null);
                }
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            if (BindingContext is ChatAvatarViewModel vm)
            {
                vm.StopRecordingCommand.Execute(null);
                vm.StopSpeaking();
            }
        }

    }
}


