using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SQLite;
using MauiApp1.Models;

namespace MauiApp1.Services
{
    /// <summary>
    /// SQLite database service for offline note storage
    /// </summary>
    public class LocalDatabaseService
    {
        private SQLiteAsyncConnection _database;
        private readonly string _databasePath;

        public LocalDatabaseService()
        {
            _databasePath = Path.Combine(FileSystem.AppDataDirectory, "dewin_local.db3");
        }

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_databasePath);
            await _database.CreateTableAsync<NoteLocal>();
        }

        public async Task<List<NoteLocal>> GetAllNotesAsync(Guid userId)
        {
            await InitAsync();
            return await _database.Table<NoteLocal>()
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .OrderByDescending(n => n.UpdatedAt)
                .ToListAsync();
        }

        public async Task<NoteLocal> GetNoteAsync(Guid noteId)
        {
            await InitAsync();
            return await _database.Table<NoteLocal>()
                .Where(n => n.Id == noteId)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveNoteAsync(NoteLocal note)
        {
            await InitAsync();
            var existing = await GetNoteAsync(note.Id);
            
            if (existing != null)
            {
                return await _database.UpdateAsync(note);
            }
            else
            {
                return await _database.InsertAsync(note);
            }
        }

        public async Task<int> DeleteNoteAsync(Guid noteId)
        {
            await InitAsync();
            var note = await GetNoteAsync(noteId);
            if (note != null)
            {
                note.IsDeleted = true;
                note.IsSynced = false;
                return await _database.UpdateAsync(note);
            }
            return 0;
        }

        public async Task<List<NoteLocal>> GetUnsyncedNotesAsync(Guid userId)
        {
            await InitAsync();
            return await _database.Table<NoteLocal>()
                .Where(n => n.UserId == userId && !n.IsSynced)
                .ToListAsync();
        }

        public async Task MarkAsSyncedAsync(Guid noteId)
        {
            await InitAsync();
            var note = await GetNoteAsync(noteId);
            if (note != null)
            {
                note.IsSynced = true;
                await _database.UpdateAsync(note);
            }
        }

        public async Task<List<NoteLocal>> GetFavoriteNotesAsync(Guid userId)
        {
            await InitAsync();
            return await _database.Table<NoteLocal>()
                .Where(n => n.UserId == userId && n.IsFavorite && !n.IsDeleted)
                .OrderByDescending(n => n.UpdatedAt)
                .ToListAsync();
        }

        public async Task<List<NoteLocal>> SearchNotesAsync(Guid userId, string query)
        {
            await InitAsync();
            var lowerQuery = query.ToLower();
            var allNotes = await GetAllNotesAsync(userId);
            return allNotes.Where(n => 
                n.Title.ToLower().Contains(lowerQuery) || 
                n.Content.ToLower().Contains(lowerQuery) ||
                n.Tags.ToLower().Contains(lowerQuery)
            ).ToList();
        }

        public async Task<List<NoteLocal>> GetNotesByCategoryAsync(Guid userId, string category)
        {
            await InitAsync();
            return await _database.Table<NoteLocal>()
                .Where(n => n.UserId == userId && n.Category == category && !n.IsDeleted)
                .OrderByDescending(n => n.UpdatedAt)
                .ToListAsync();
        }

        public async Task ClearAllDataAsync()
        {
            await InitAsync();
            await _database.DeleteAllAsync<NoteLocal>();
        }
    }
}
