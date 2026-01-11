using Android.OS;
using MindCare.Droid;
using System.IO;
using MindCare.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(PdfSaver_Android))]

namespace MindCare.Droid
{
    public class PdfSaver_Android : IPdfSaver
    {
        public string GuardarPdf(string fileName, byte[] pdfBytes)
        {
            string path = Environment.GetExternalStoragePublicDirectory(Environment.DirectoryDownloads).AbsolutePath;
            string fullPath = Path.Combine(path, fileName);

            File.WriteAllBytes(fullPath, pdfBytes);
            return fullPath;
        }
    }
}