using MindCare.Services;
using MindCare.Views;
using PdfSharpCore.Fonts;
using System;
using System.IO;
using Xamarin.Forms;

namespace MindCare
{
    public partial class App : Application
    {
        public static UserDatabase Database { get; private set; }
        public static ChatDatabase ChatDB { get; private set; }

        public App()
        {
            Device.SetFlags(new[] { "Visual_Experimental" });

            InitializeComponent();
            if (GlobalFontSettings.FontResolver == null)
            {
                GlobalFontSettings.FontResolver = new FontResolver();
            }

            MainPage = new NavigationPage(new LoginPage());
        }
        protected override async void OnStart()
        {
            Database = await UserDatabase.Inicializar();
            string chatDbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "chat.db3");
            ChatDB = new ChatDatabase(chatDbPath);
        }
        protected override void OnSleep()
        {
        }
        protected override void OnResume()
        {
        }
    }
}
