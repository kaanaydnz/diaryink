# DiaryInk

DiaryInk is a simple diary application built with .NET MAUI. It allows users to write, edit, delete, and organize their daily entries. All entries are stored locally on the device using SQLite.

## Features

- **Create Entries:** Add new diary entries with a title, date, and content.
- **View Entries:** See all saved entries on the home page.
- **Edit Entries:** Update the title, date, or content of an existing entry.
- **Delete Entries:** Remove entries with a confirmation message.
- **Search Entries:** Search through entry titles, content, and dates.
- **Sort Entries:** Sort entries by date, from newest to oldest or oldest to newest.
- **Local Storage:** Save diary entries on the device using SQLite.

## Pages

### Home Page
The home page displays all saved diary entries. Users can search for entries, change the sorting order, and navigate to the add or edit pages.

### Add Entry Page
Users can create a new diary entry by entering a title, selecting a date, and writing their thoughts.

### Edit Entry Page
Users can update or delete an existing diary entry. A confirmation message is shown before deleting an entry.

## Technologies

- C#
- .NET MAUI
- XAML
- SQLite

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/kaanaydnz/diaryink.git
   ```

2. Open the project folder:

   ```bash
   cd diaryink
   ```

3. Restore the required packages:

   ```bash
   dotnet restore
   ```

4. Build and run the application using Visual Studio or the .NET CLI.

## Project Structure

```text
DiaryInk/
├── Models/
│   └── DiaryEntry.cs
├── Services/
│   └── DatabaseService.cs
├── Views/
│   ├── HomePage.xaml
│   ├── AddEntryPage.xaml
│   └── EditEntryPage.xaml
├── Resources/
├── App.xaml
└── AppShell.xaml
```
