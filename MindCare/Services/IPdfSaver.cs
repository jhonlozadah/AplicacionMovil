using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Services
{
    public interface IPdfSaver
    {
        string GuardarPdf(string fileName, byte[] pdfBytes);
    }
}
