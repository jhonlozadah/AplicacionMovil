using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MindCare.Droid.Service
{
    public static class ScheduledNotificationService
    {
        public static void ProgramarNotificacionTest(Context context, int minutos)
        {
            var intent = new Intent(context, typeof(TestNotificationReceiver));
            var pendingIntent = PendingIntent.GetBroadcast(context, 1001, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

            var triggerTime = Java.Lang.JavaSystem.CurrentTimeMillis() + minutos * 60 * 1000;

            var alarmManager = (AlarmManager)context.GetSystemService(Context.AlarmService);
            alarmManager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerTime, pendingIntent);
        }
    }
}