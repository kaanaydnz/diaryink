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
    }

    private async Task InitializeAsync()
    {
        await _database.CreateTableAsync<DiaryEntry>();
    }

    public async Task<int> AddEntryAsync(DiaryEntry entry)
    {
        await InitializeAsync();

        return await _database.InsertAsync(entry);
    }

    public async Task<List<DiaryEntry>> GetEntriesAsync()
    {
        await InitializeAsync();

        return await _database.Table<DiaryEntry>()
            .OrderByDescending(entry => entry.Date)
            .ToListAsync();
    }

    public async Task<DiaryEntry?> GetEntryByIdAsync(int id)
    {
        await InitializeAsync();

        return await _database.Table<DiaryEntry>()
            .Where(entry => entry.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> UpdateEntryAsync(DiaryEntry entry)
    {
        await InitializeAsync();

        return await _database.UpdateAsync(entry);
    }

    public async Task<int> DeleteEntryAsync(DiaryEntry entry)
    {
        await InitializeAsync();

        return await _database.DeleteAsync(entry);
    }
}