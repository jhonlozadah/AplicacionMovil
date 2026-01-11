using MindCare.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MindCare.Services
{
    public static class ResultadosService
    {
        private static string rutaArchivo =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "resultados.json");

        public static List<ResultadoTest> ObtenerResultados()
        {
            if (!File.Exists(rutaArchivo)) return new List<ResultadoTest>();

            var json = File.ReadAllText(rutaArchivo);
            var lista = JsonConvert.DeserializeObject<List<ResultadoTest>>(json);

            return lista?.Where(r => r != null && !string.IsNullOrEmpty(r.Estado)).ToList() ?? new List<ResultadoTest>();
        }


        public static void GuardarResultado(ResultadoTest resultado)
        {
            if (resultado == null || string.IsNullOrEmpty(resultado.Estado)) return;


            var resultados = ObtenerResultados();
            resultados.Add(resultado);

            if (resultados.Count > 7)
                resultados = resultados.OrderByDescending(r => r.Fecha).Take(7).ToList();

            var json = JsonConvert.SerializeObject(resultados, Formatting.Indented);
            File.WriteAllText(rutaArchivo, json);
        }

        public static void ReiniciarResultados()
        {
            if (File.Exists(rutaArchivo))
                File.Delete(rutaArchivo);
        }
    }
}
