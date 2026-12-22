using SQLite;

namespace DiaryInk.Models;

public class DiaryEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string Content { get; set; } = string.Empty;

    [Ignore]
    public string FormattedDate => Date.ToString(
        "MMMM dd, yyyy",
        System.Globalization.CultureInfo.GetCultureInfo("en-US"));
}