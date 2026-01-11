using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.Core.Content;
using MindCare.Droid.Services;
using MindCare.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;

[assembly: Dependency(typeof(ShareService))]
namespace MindCare.Droid.Services
{
    public class ShareService : IShareService
    {
        public void CompartirArchivo(string rutaArchivo)
        {
            var context = Android.App.Application.Context;
            var file = new Java.IO.File(rutaArchivo);
            file.SetReadable(true, false);

            var uri = FileProvider.GetUriForFile(context, context.PackageName + ".fileprovider", file);

            Intent intent = new Intent(Intent.ActionSend);
            intent.SetType("application/pdf");
            intent.PutExtra(Intent.ExtraStream, uri);
            intent.AddFlags(ActivityFlags.GrantReadUriPermission);

            Intent chooserIntent = Intent.CreateChooser(intent, "Compartir informe");
            chooserIntent.SetFlags(ActivityFlags.NewTask);
            context.StartActivity(chooserIntent);
        }
    }
}