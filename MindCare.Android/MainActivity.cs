using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using MindCare.Services;
using PdfSharpCore.Fonts;
using System;

namespace MindCare.Droid
{
    [Activity(Label = "MindCare", Icon = "@mipmap/icon", Theme = "@style/MainTheme", MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                               ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);


            GlobalFontSettings.FontResolver = new FontResolver();
            LoadApplication(new App());

            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channel = new NotificationChannel("default_channel", "Notificaciones", NotificationImportance.High)
                {
                    Description = "Canal para notificaciones de test"
                };
                var notificationManager = (NotificationManager)GetSystemService(NotificationService);
                notificationManager.CreateNotificationChannel(channel);
            }

            if (CheckSelfPermission(Android.Manifest.Permission.RecordAudio) != Permission.Granted)
            {
                RequestPermissions(new string[] { Android.Manifest.Permission.RecordAudio }, 1);
            }
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions,
            [GeneratedEnum] Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == 1)
            {
                if (grantResults.Length > 0 && grantResults[0] == Permission.Granted)
                    Console.WriteLine("🎤 Permiso de micrófono concedido");
                else
                    Console.WriteLine("🚫 Permiso de micrófono denegado");
            }

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}
