using MindCare.Models;
using MindCare.Services;
using MindCare.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Xamarin.Forms;

namespace MindCare.ViewModels
{
    public class GameViewModel : BindableObject
    {
        public ObservableCollection<CardModel> Cards { get; set; } = new ObservableCollection<CardModel>();
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        private int score;
        public int Score
        {
            get => score;
            set
            {
                score = value;
                OnPropertyChanged();
            }
        }

        private TimeSpan timeElapsed;
        public TimeSpan TimeElapsed
        {
            get => timeElapsed;
            set
            {
                timeElapsed = value;
                OnPropertyChanged();
            }
        }

        private Timer timer;
        private bool isTimerRunning = true;
        private CardModel firstFlipped;
        private bool isAnimating = false;
        private int matchedPairs = 0;
        private int totalPairs;
        private string username;

        public GameViewModel(string difficulty, string username)
        {
            SetDifficulty(difficulty);
            LoadCards();
            StartTimer();
            this.username = username;
        }
        private void SetDifficulty(string difficulty)
        {
            switch (difficulty.ToLower())
            {
                case "fácil":
                    Rows = 4;
                    Columns = 2;
                    break;
                case "normal":
                    Rows = 4;
                    Columns = 3;
                    break;
                case "difícil":
                    Rows = 6;
                    Columns = 4;
                    break;
                default:
                    Rows = 2;
                    Columns = 4;
                    break;
            }
        }
        private void LoadCards()
        {
            var allImages = new List<string>
    {
        "img1", "img2", "img3", "img4", "img5",
        "img6", "img7", "img8", "img9", "img10",
        "img11", "img12", "img13", "img14", "img15",
        "img16", "img17", "img18", "img19", "img20",
        "img21", "img22", "img23", "img24", "img25",
        "img26", "img27", "img28", "img29", "img30"
    };

            int totalCards = Rows * Columns;
            if (totalCards % 2 != 0)
                totalCards--; 

            int neededPairs = totalCards / 2;

            var selectedImages = allImages
                .OrderBy(_ => Guid.NewGuid())
                .Take(neededPairs)
                .ToList();

            var cards = new List<CardModel>();
            foreach (var image in selectedImages)
            {
                cards.Add(new CardModel { ImageName = image });
                cards.Add(new CardModel { ImageName = image });
            }

            var shuffledCards = cards.OrderBy(_ => Guid.NewGuid()).ToList();

            Cards.Clear();
            foreach (var card in shuffledCards)
                Cards.Add(card);

            totalPairs = neededPairs;
            matchedPairs = 0;
            firstFlipped = null;
            isAnimating = false;
            Score = 0;
        }
        public async Task<bool> FlipCard(CardModel selectedCard)
        {
            if (selectedCard == null || selectedCard.IsFlipped || selectedCard.IsMatched || isAnimating)
                return false;

            selectedCard.IsFlipped = true;

            if (firstFlipped == null)
            {
                firstFlipped = selectedCard;
                return false;
            }

            isAnimating = true;
            bool match = false;

            if (firstFlipped.ImageName == selectedCard.ImageName)
            {
                firstFlipped.IsMatched = true;
                selectedCard.IsMatched = true;
                Score += 10;
                matchedPairs++;

                AudioService.PlayAcierto();

                if (matchedPairs == totalPairs)
                {
                    isTimerRunning = false;
                    AudioService.StopFondo();
                    await Application.Current.MainPage.DisplayAlert(
                        "¡Ganaste! 🎉",
                        $"Puntos: {Score}\nTiempo: {TimeElapsed:mm\\:ss}",
                        "Volver");

                    var difficultyPage = new DifficultyPage(username);

                    Application.Current.MainPage = new NavigationPage(difficultyPage);
                }
            }
            else
            {
                AudioService.PlayFallo();

                await Task.Delay(1000);
                firstFlipped.IsFlipped = false;
                selectedCard.IsFlipped = false;
            }

            firstFlipped = null;
            isAnimating = false;
            return match;
        }
        private void StartTimer()
        {
            timer = new Timer(1000);
            timer.Elapsed += (s, e) =>
            {
                if (isTimerRunning)
                {
                    TimeElapsed = TimeElapsed.Add(TimeSpan.FromSeconds(1));

                    if (Rows == 6 && Columns == 4 && TimeElapsed >= TimeSpan.FromMinutes(1.5))
                    {
                        isTimerRunning = false;
                        timer.Stop();
                        AudioService.StopFondo();

                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            await Application.Current.MainPage.DisplayAlert(
                                "¡Tiempo agotado!",
                                $"No lograste encontrar todas las parejas a tiempo.\nPuntos: {Score}",
                                "Volver");

                            Application.Current.MainPage = new NavigationPage(new DifficultyPage(username));
                        });
                    }
                }
            };
            timer.Start();
        }
    }
}
