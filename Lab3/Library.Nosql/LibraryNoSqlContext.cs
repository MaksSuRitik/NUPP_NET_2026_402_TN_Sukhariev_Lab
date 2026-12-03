using Library.Infrastructure.Models;
using LiteDB;

namespace Library.Nosql
{
    // Контекст документо-орієнтованої нереляційної БД LiteDB (BSON-документи)
    public class LibraryNoSqlContext : IDisposable
    {
        private readonly LiteDatabase _database;
        private readonly string _dbPath;

        public LibraryNoSqlContext() : this(FindSolutionDbPath())
        {
        }

        public LibraryNoSqlContext(string dbPath)
        {
            _dbPath = dbPath;
            var mapper = CreateMapper();
            _database = new LiteDatabase(new ConnectionString
            {
                Filename = _dbPath,
                Connection = ConnectionType.Direct
            }, mapper);
        }

        public string DbPath => _dbPath;

        public LiteDatabase Database => _database;

        public ILiteCollection<T> GetCollection<T>(string? collectionName = null) where T : class
        {
            string name = collectionName ?? ResolveCollectionName(typeof(T));
            return _database.GetCollection<T>(name);
        }

        public IEnumerable<string> GetCollectionNames()
        {
            return _database.GetCollectionNames().OrderBy(n => n).ToList();
        }

        public List<BsonDocument> GetRawDocuments(string collectionName)
        {
            return _database.GetCollection(collectionName).FindAll().ToList();
        }

        public void ClearAllCollections()
        {
            foreach (var name in _database.GetCollectionNames().ToList())
            {
                _database.DropCollection(name);
            }
        }

        public void Checkpoint()
        {
            _database.Checkpoint();
        }

        private static string ResolveCollectionName(Type type)
        {
            return type.Name switch
            {
                nameof(AuthorModel) => "authors",
                nameof(PrintedBookModel) => "printed_books",
                nameof(EBookModel) => "ebooks",
                nameof(ReaderModel) => "readers",
                nameof(LibraryCardModel) => "library_cards",
                nameof(BookModel) => "books",
                _ => type.Name.ToLowerInvariant()
            };
        }

        private static BsonMapper CreateMapper()
        {
            var mapper = new BsonMapper();

            // У NoSQL зберігаємо документи без циклічних посилань:
            // у ReaderModel вкладаються LibraryCard і Books як піддокументи.
            mapper.Entity<AuthorModel>().Ignore(a => a.Books);
            mapper.Entity<BookModel>().Ignore(b => b.Author).Ignore(b => b.Readers);
            mapper.Entity<PrintedBookModel>().Ignore(b => b.Author).Ignore(b => b.Readers);
            mapper.Entity<EBookModel>().Ignore(b => b.Author).Ignore(b => b.Readers);
            mapper.Entity<LibraryCardModel>().Ignore(c => c.Reader);

            return mapper;
        }

        private static string FindSolutionDbPath()
        {
            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Library.sln")))
                {
                    return Path.Combine(dir.FullName, "library_nosql.db");
                }
                dir = dir.Parent;
            }

            DirectoryInfo? cwd = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (cwd != null)
            {
                if (File.Exists(Path.Combine(cwd.FullName, "Library.sln")))
                {
                    return Path.Combine(cwd.FullName, "library_nosql.db");
                }
                cwd = cwd.Parent;
            }

            return Path.Combine(Directory.GetCurrentDirectory(), "library_nosql.db");
        }

        public void Dispose()
        {
            _database.Checkpoint();
            _database.Dispose();
        }
    }
}
