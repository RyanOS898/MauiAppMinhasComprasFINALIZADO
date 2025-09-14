using MauiAppMinhasCompras.Models;
using SQLite;

namespace MauiAppMinhasCompras.Helpers
{
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Produto>().Wait();
        }

        public Task<int> Insert(Produto p)
        {
            return _conn.InsertAsync(p);
        }

        // Melhor usar UpdateAsync ao invés de query manual
        public Task<int> Update(Produto p)
        {
            return _conn.UpdateAsync(p);
        }

        public Task<int> Delete(int id)
        {
            return _conn.Table<Produto>().DeleteAsync(i => i.Id == id);
        }

        public Task<List<Produto>> GetAll()
        {
            return _conn.Table<Produto>().ToListAsync();
        }

        public Task<List<Produto>> Search(string q)
        {
            string sql = $"SELECT * FROM Produto WHERE Descricao LIKE '%{q}%'";
            return _conn.QueryAsync<Produto>(sql);
        }

        // ✅ NOVO MÉTODO para usar no Relatório
        public async Task<List<Produto>> GetProdutos()
        {
            // Traz todos os produtos ordenados pela data de cadastro (mais recentes primeiro)
            var lista = await _conn.Table<Produto>()
                                   .OrderByDescending(p => p.DataCadastro)
                                   .ToListAsync();
            return lista;
        }
    }
}

