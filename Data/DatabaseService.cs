using SQLite;
using WordEditor.Models;
using System.IO;
using System.Threading.Tasks;

namespace WordEditor.Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            if (_database == null)
            {
                var databasePath = Path.Combine(FileSystem.AppDataDirectory, "wordeditor.db3");
                _database = new SQLiteAsyncConnection(databasePath);
                await _database.CreateTableAsync<Document>();
            }
            return _database;
        }

        public async Task<List<Document>> GetDocumentsAsync()
        {
            try
            {
                var db = await GetDatabaseAsync();
                return await db.Table<Document>()
                    .OrderByDescending(d => d.LastModified)
                    .ToListAsync();
            }
            catch
            {
                return new List<Document>();
            }
        }

        public async Task<Document?> GetDocumentAsync(int id)
        {
            try
            {
                var db = await GetDatabaseAsync();
                return await db.Table<Document>()
                    .Where(d => d.Id == id)
                    .FirstOrDefaultAsync();
            }
            catch
            {
                return null;
            }
        }

        public async Task<int> SaveDocumentAsync(Document document)
        {
            try
            {
                var db = await GetDatabaseAsync();
                document.LastModified = DateTime.UtcNow;
                
                if (document.Id == 0)
                {
                    document.CreatedAt = DateTime.UtcNow;
                    return await db.InsertAsync(document);
                }
                return await db.UpdateAsync(document);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> DeleteDocumentAsync(Document document)
        {
            try
            {
                var db = await GetDatabaseAsync();
                return await db.DeleteAsync(document);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<List<Document>> SearchDocumentsAsync(string searchTerm)
        {
            try
            {
                var db = await GetDatabaseAsync();
                return await db.Table<Document>()
                    .Where(d => d.Title.Contains(searchTerm))
                    .OrderByDescending(d => d.LastModified)
                    .ToListAsync();
            }
            catch
            {
                return new List<Document>();
            }
        }
    }
}
