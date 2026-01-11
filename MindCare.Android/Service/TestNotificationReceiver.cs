using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.Core.App;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MindCare.Droid.Service
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    public class TestNotificationReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            ShowNotification(context);
        }

        private void ShowNotification(Context context)
        {
            var notificationManager = NotificationManagerCompat.From(context);

            var builder = new NotificationCompat.Builder(context, "test_channel")
                .SetContentTitle("Test disponible")
                .SetContentText("Ya puedes volver a realizar el test.")
                .SetSmallIcon(Resource.Drawable.logo)
                .SetPriority((int)NotificationPriority.High)
                .SetAutoCancel(true);

            notificationManager.Notify(1001, builder.Build());
        }
    }
}