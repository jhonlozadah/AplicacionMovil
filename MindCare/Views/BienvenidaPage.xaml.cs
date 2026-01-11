using SkiaSharp;
using SkiaSharp.Views.Forms;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Timers;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BienvenidaPage : ContentPage
    {
        private List<Confetti> confettiList;
        private Random random = new Random();
        private Timer animationTimer;

        public BienvenidaPage()
        {
            InitializeComponent();
            StartAnimations();
            InitializeConfetti();
            StartConfettiAnimation();
        }

        private async void StartAnimations()
        {
            await Contenido.FadeTo(1, 800);
            await Contenido.TranslateTo(0, 0, 500, Easing.CubicOut);

            StartHeartbeatAnimation();

            await Task.Delay(4500);
            await Contenido.FadeTo(0, 500, Easing.CubicIn);
            await this.FadeTo(0, 300);
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }

        private void StartHeartbeatAnimation()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                while (true)
                {
                    await ImagenLatido.ScaleTo(1.1, 800, Easing.SinInOut);
                    await ImagenLatido.ScaleTo(1.0, 800, Easing.SinInOut);
                }
            });
        }

        private void InitializeConfetti()
        {
            confettiList = new List<Confetti>();
            for (int i = 0; i < 120; i++)
            {
                confettiList.Add(new Confetti
                {
                    X = random.NextDouble(),
                    Y = random.NextDouble() * -1,
                    Speed = 0.005 + random.NextDouble() * 0.02,
                    Size = 3 + random.Next(5),
                    Color = new SKColor(
                        (byte)random.Next(150, 256),
                        (byte)random.Next(150, 256),
                        (byte)random.Next(150, 256))
                });
            }
            ConfettiCanvas.PaintSurface += OnPaintSurface;
        }

        private void StartConfettiAnimation()
        {
            animationTimer = new Timer(33);
            animationTimer.Elapsed += (s, e) =>
            {
                foreach (var confetti in confettiList)
                {
                    confetti.Y += confetti.Speed;
                    if (confetti.Y > 1)
                        confetti.Y = -0.1;
                }
                Device.BeginInvokeOnMainThread(() =>
                {
                    ConfettiCanvas.InvalidateSurface();
                });
            };
            animationTimer.Start();
        }

        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            var info = e.Info;
            foreach (var confetti in confettiList)
            {
                using (var paint = new SKPaint
                {
                    Color = confetti.Color,
                    IsAntialias = true,
                    Style = SKPaintStyle.Fill
                })
                {
                    float x = (float)(confetti.X * info.Width);
                    float y = (float)(confetti.Y * info.Height);
                    canvas.DrawCircle(x, y, confetti.Size, paint);
                }
            }
        }
        private class Confetti
        {
            public double X { get; set; }
            public double Y { get; set; }
            public double Speed { get; set; }
            public float Size { get; set; }
            public SKColor Color { get; set; }
        }
    }
}