using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using System;

namespace MindCare.Droid.Receivers
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    public class AlarmReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            string titulo = intent.GetStringExtra("titulo") ?? "Recordatorio";
            string mensaje = intent.GetStringExtra("mensaje") ?? "Es hora de hacer algo importante";

            // Crea un intent para abrir MainActivity y lanzar el test
            Intent activityIntent = new Intent(context, typeof(MainActivity));
            activityIntent.PutExtra("AbrirTest", true); // identificador para lanzar el test
            activityIntent.SetFlags(ActivityFlags.ClearTop | ActivityFlags.NewTask);

            PendingIntent pendingIntent = PendingIntent.GetActivity(
                context, 0, activityIntent,
                PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent
            );

            var builder = new NotificationCompat.Builder(context, "default_channel")
                .SetContentTitle(titulo)
                .SetContentText(mensaje)
                .SetSmallIcon(Resource.Drawable.logo) // usa un ícono válido
                .SetPriority((int)NotificationPriority.High)
                .SetContentIntent(pendingIntent)
                .SetAutoCancel(true);

            NotificationManagerCompat.From(context).Notify(1001, builder.Build());
        }
    }
}
