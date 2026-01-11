using MindCare.Models;
using MindCare.Services;
using System;
using System.IO;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.CommunityToolkit.UI.Views;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HistorialPage : ContentPage
    {
        private string usuario;

        public HistorialPage(string usuario)
        {
            InitializeComponent();
            this.usuario = usuario;
            CargarHistorias();
        }

        private async void CargarHistorias()
        {
            HistoriasLayout.Children.Clear();

            var historias = await HistoriaDatabase.ObtenerHistoriasPorUsuario(usuario);
            foreach (var historia in historias)
            {
                var expander = new Expander
                {
                    Header = new Frame
                    {
                        BackgroundColor = Color.FromHex("#E3F2FD"),
                        CornerRadius = 12,
                        Padding = new Thickness(15),
                        HasShadow = true,
                        Content = new Label
                        {
                            Text = $"📅 {historia.FechaCreacion}",
                            FontAttributes = FontAttributes.Bold,
                            FontSize = 18,
                            TextColor = Color.FromHex("#0D47A1")
                        }
                    },
                    Content = new Frame
                    {
                        BackgroundColor = Color.White,
                        CornerRadius = 15,
                        Padding = new Thickness(15),
                        HasShadow = true,
                        Content = new StackLayout
                        {
                            Spacing = 12,
                            Children =
                        {
                                new Image
                                {
                                    Source = ImageSource.FromStream(() => new MemoryStream(historia.Imagen)),
                                    HeightRequest = 250,
                                    Aspect = Aspect.AspectFill
                                },
                                new Label
                                {
                                    Text = historia.Texto,
                                    FontSize = 16,
                                    TextColor = Color.FromHex("#37474F")
                                },
                                new Button
                                {
                                    Text = "🗑 Eliminar",
                                    BackgroundColor = Color.FromHex("#EF5350"),
                                    TextColor = Color.White,
                                    CornerRadius = 10,
                                    HeightRequest = 45,
                                    Command = new Command(async () =>
                                    {
                                        bool confirm = await DisplayAlert("Confirmar", "¿Eliminar esta historia?", "Sí", "No");
                                        if (confirm)
                                        {
                                            await HistoriaDatabase.EliminarHistoria(historia.Id);
                                            CargarHistorias();
                                        }
                                    })
                                }
                            }
                        }
                    }
                };

                HistoriasLayout.Children.Add(expander);
            }
        }
    }
}
