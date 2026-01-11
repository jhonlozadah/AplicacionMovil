using Android.App;
using MindCare.Droid.Receivers;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using MindCare.Droid;
using MindCare.Droid.Service;
using MindCare.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;
[assembly: Dependency(typeof(ProgramarNotificacionService))]
namespace MindCare.Droid
{
    public class ProgramarNotificacionService : IProgramarNotificacionService
    {
        public void ProgramarEnMilisegundos(int milisegundos)
        {
            var intent = new Intent(Android.App.Application.Context, typeof(AlarmReceiver));
            intent.PutExtra("titulo", "Test disponible");
            intent.PutExtra("mensaje", "Ya puedes realizar el test nuevamente.");

            var pendingIntent = PendingIntent.GetBroadcast(
                Android.App.Application.Context, 0, intent, PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable
            );

            var triggerTime = Java.Lang.JavaSystem.CurrentTimeMillis() + milisegundos;

            var alarmManager = (AlarmManager)Android.App.Application.Context.GetSystemService(Context.AlarmService);
            alarmManager.SetExact(AlarmType.RtcWakeup, triggerTime, pendingIntent);
        }
    }
}