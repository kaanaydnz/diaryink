using SQLite;
using DiaryInk.Models;

namespace DiaryInk.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "diaryink.db3");

        _database = new SQLiteAsyncConnection(databasePath);
        _database.CreateTableAsync<DiaryEntry>().Wait();
    }
}