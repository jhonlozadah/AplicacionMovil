using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Models
{
    public class HistoriaGenerada
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Texto { get; set; }
        public byte[] Imagen { get; set; }
        public string FechaCreacion { get; set; }
    }
}
