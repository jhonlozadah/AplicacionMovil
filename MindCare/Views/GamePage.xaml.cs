using MindCare.Models;
using MindCare.Services;
using MindCare.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GamePage : ContentPage
    {
        private string username;
        public GamePage(string difficulty, string username)
        {
            InitializeComponent();
            this.username = username;

            var viewModel = new GameViewModel(difficulty, username);
            BindingContext = viewModel;
            NavigationPage.SetHasBackButton(this, false);
            BuildCardGrid(viewModel);
            AudioService.PlayFondo();
        }
       
        private void BuildCardGrid(GameViewModel vm)
        {
            CardsGrid.RowDefinitions.Clear();
            CardsGrid.ColumnDefinitions.Clear();
            CardsGrid.Children.Clear();

            for (int i = 0; i < vm.Rows; i++)
                CardsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(100) });

            for (int j = 0; j < vm.Columns; j++)
                CardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

            int cardIndex = 0;
            for (int i = 0; i < vm.Rows; i++)
            {
                for (int j = 0; j < vm.Columns; j++)
                {
                    if (cardIndex >= vm.Cards.Count) return;

                    var card = vm.Cards[cardIndex];
                    var frame = CreateCardView(card);
                    CardsGrid.Children.Add(frame, j, i);
                    cardIndex++;
                }
            }
            Device.BeginInvokeOnMainThread(() =>
            {
                foreach (var frame in CardsGrid.Children.OfType<Frame>())
                {
                    VisualStateManager.GoToState(frame, "Normal");
                }
            });
        }
        private View CreateCardView(CardModel card)
        {
            var frontImage = new Image
            {
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill
            };
            frontImage.BindingContext = card;
            frontImage.SetBinding(Image.SourceProperty, nameof(CardModel.Image));

            var backImage = new Image
            {
                Source = "logo.png", 
                Aspect = Aspect.AspectFill,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill
            };

            var frontContent = new ContentView { Content = frontImage };
            var backContent = new ContentView { Content = backImage };
            var grid = new Grid();
            grid.Children.Add(backContent);
            grid.Children.Add(frontContent);

            void UpdateFlipState()
            {
                frontContent.IsVisible = card.IsFlipped;
                backContent.IsVisible = !card.IsFlipped;
            }

            UpdateFlipState();

            card.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(CardModel.IsFlipped))
                {
                    Device.BeginInvokeOnMainThread(UpdateFlipState);
                }
            };

            var frame = new Frame
            {
                Padding = 0,
                Margin = 5,
                CornerRadius = 10,
                HasShadow = true,
                Content = grid,
                BindingContext = card,
                WidthRequest = 100,
                HeightRequest = 100
            };

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += async (s, e) =>
            {
                if (BindingContext is GameViewModel vm)
                {
                    await vm.FlipCard(card);
                }
            };

            frame.GestureRecognizers.Add(tapGesture);

            return frame;
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            AudioService.StopFondo();
        }
        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                bool confirm = await DisplayAlert(
                    "¿Deseas salir?",
                    "Se perderá el progreso actual del juego.",
                    "Sí", "No");

                if (confirm)
                {
                    AudioService.StopFondo();

                    var difficultyPage = new DifficultyPage(username);
                    Navigation.InsertPageBefore(difficultyPage, this);
                    await Navigation.PopAsync(); 
                }
            });
            return true;
        }
    }
}