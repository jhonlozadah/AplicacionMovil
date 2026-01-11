using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using MindCare.Droid;
using MindCare.Services;
using MindCare.Views;
using Xamarin.Forms;

[assembly: Dependency(typeof(NotificationService))]

namespace MindCare.Droid
{
    public class NotificationService : INotificationService
    {
        const string channelId = "test_channel_id";
        const string channelName = "Test Disponible";

        public void ShowNotification(string title, string message)
        {
            var context = Android.App.Application.Context;

            // Crear canal de notificación (solo una vez)
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var notificationManager = (NotificationManager)context.GetSystemService(Context.NotificationService);
                var channel = new NotificationChannel(channelId, channelName, NotificationImportance.Default)
                {
                    Description = "Canal para notificaciones del test"
                };
                notificationManager.CreateNotificationChannel(channel);
            }

            // Crear notificación
            var builder = new NotificationCompat.Builder(context, channelId)
                .SetContentTitle(title)
                .SetContentText(message)
                .SetSmallIcon(Resource.Drawable.logo) // Asegúrate de tener un ícono llamado logo.png en Resources/drawable
                .SetPriority((int)NotificationPriority.High)
                .SetAutoCancel(true);

            // Mostrar notificación
            var notificationManagerCompat = NotificationManagerCompat.From(context);
            notificationManagerCompat.Notify(1000, builder.Build());
        }
    }
}
