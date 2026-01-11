using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Models
{
    public class Pregunta
    {
        public int Id { get; set; }
        public string Texto { get; set; }
        public List<string> Alternativas { get; set; }
        public List<int> Puntos { get; set; }
    }
}
