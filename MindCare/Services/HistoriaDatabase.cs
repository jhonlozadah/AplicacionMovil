using MindCare.Models;
using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class HistoriaDatabase
    {
        private static SQLiteAsyncConnection database;

        public static async Task<SQLiteAsyncConnection> Inicializar()
        {
            if (database != null)
                return database;

            var ruta = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "historias.db3");
            database = new SQLiteAsyncConnection(ruta);
            await database.CreateTableAsync<HistoriaGenerada>();

            return database;
        }

        public static async Task GuardarHistoria(HistoriaGenerada historia)
        {
            var db = await Inicializar();
            await db.InsertAsync(historia);
        }

        public static async Task<List<HistoriaGenerada>> ObtenerHistoriasPorUsuario(string usuario)
        {
            var db = await Inicializar();
            return await db.Table<HistoriaGenerada>().Where(h => h.Usuario == usuario).OrderByDescending(h => h.Id).ToListAsync();
        }

        public static async Task EliminarHistoria(int id)
        {
            var db = await Inicializar();
            await db.DeleteAsync<HistoriaGenerada>(id);
        }
    }
}
