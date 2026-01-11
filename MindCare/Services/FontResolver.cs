using PdfSharpCore.Fonts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MindCare.Services
{
    public class FontResolver : IFontResolver
    {
        private static byte[] _fontData;
        private const string _fontName = "OpenSans";

        public string DefaultFontName => _fontName;

        public byte[] GetFont(string faceName)
        {
            if (_fontData != null) return _fontData;

            var assembly = typeof(FontResolver).GetTypeInfo().Assembly;
            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("OpenSans-Regular.ttf"));

            if (resourceName == null)
                throw new Exception("Fuente no encontrada como recurso incrustado.");

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                _fontData = ms.ToArray();
            }

            return _fontData;
        }


        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            return new FontResolverInfo(_fontName);
        }
    }
}
