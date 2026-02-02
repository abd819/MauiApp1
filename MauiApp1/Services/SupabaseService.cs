using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Supabase;
using MauiApp1.Models;
using System.Net.Http;
using Microsoft.Extensions.Configuration;

namespace MauiApp1.Services
{
    public sealed class SupabaseService
    {
        // Configuration will be injected
        private readonly string _supabaseUrl;
        private readonly string _supabaseAnonKey;
        private readonly LocalDatabaseService _localDb;

        private Client _client;
        private bool _isInitialized;

        public SupabaseService(LocalDatabaseService localDb, IConfiguration configuration)
        {
            _localDb = localDb;
            _supabaseUrl = configuration["Supabase:Url"] ?? "https://wwnzkvovtlqrmnnqkgjj.supabase.co";
            _supabaseAnonKey = configuration["Supabase:AnonKey"] ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Ind3bnprdm92dGxxcm1ubnFrZ2pqIiwicm9sZSI6ImFub24iLCJpYXQiOjE3Njk5NTA2OTIsImV4cCI6MjA4NTUyNjY5Mn0.siZLfgyWZfRxayIEfdNB0dcY4Z7WWb7tygjnd8IiEQo";


            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };
            _client = new Client(_supabaseUrl, _supabaseAnonKey, options);
        }

        public Client Client => _client;

        public string UserId => _client.Auth.CurrentSession?.User?.Id ?? string.Empty;
        public string UserEmail => _client.Auth.CurrentSession?.User?.Email ?? "Non connecté";
        public string UserPhone => _client.Auth.CurrentSession?.User?.UserMetadata?.ContainsKey("phone_number") == true 
            ? _client.Auth.CurrentSession.User.UserMetadata["phone_number"].ToString() 
            : "Non renseigné";

        public async Task InitializeAsync(int timeoutMs = 5000)
        {
            if (_isInitialized) return;
            
            using var cts = new CancellationTokenSource(timeoutMs);
            try 
            { 
                // Using Task.Run to ensure SDK initialization doesn't block the caller's thread context
                await Task.Run(async () => await _client.InitializeAsync(), cts.Token);
                _isInitialized = true; 
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Supabase initialization timed out.");
            }
            catch (Exception ex) 
            { 
                Console.WriteLine($"Supabase init warning: {ex.Message}"); 
            }
        }

        private async Task EnsureInitializedAsync() { if (!_isInitialized) await InitializeAsync(); }

        public async Task<bool> IsAuthenticatedAsync() { await EnsureInitializedAsync(); return _client.Auth.CurrentSession != null; }

        public async Task<(bool Success, string Error)> SignInAsync(string email, string password)
        {
            await EnsureInitializedAsync();
            try
            {
                var session = await _client.Auth.SignIn(email, password);
                if (session?.User != null) return (true, string.Empty);
                return (false, "Identifiants invalides.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task<(bool Success, string Error)> SignUpAsync(string email, string password, string phone)
        {
            await EnsureInitializedAsync();
            try
            {
                var options = new Supabase.Gotrue.SignUpOptions 
                { 
                    Data = new Dictionary<string, object> { { "phone_number", phone } } 
                };
                var response = await _client.Auth.SignUp(email, password, options);
                
                if (response != null && response.User != null)
                {
                    return (true, string.Empty);
                }
                return (false, "L'inscription a échoué.");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public async Task SignOutAsync() { try { await _client.Auth.SignOut(); } catch (Exception ex) { Console.WriteLine($"Logout error: {ex.Message}"); } }

        public async Task<(bool Success, string Error, List<Note> Data)> GetNotesAsync()
        {
            await EnsureInitializedAsync();
            try
            {
                if (string.IsNullOrEmpty(UserId)) 
                {
                    // Try to get from local DB if no user
                    return (false, "User not authenticated.", new List<Note>());
                }

                var userId = Guid.Parse(UserId);
                
                // Try to fetch from server first
                try
                {
                    var response = await _client.From<Note>().Get();
                    var notes = response.Models;
                    
                    // Save to local database for offline access
                    foreach (var note in notes)
                    {
                        await _localDb.SaveNoteAsync(NoteLocal.FromNote(note));
                    }
                    
                    return (true, string.Empty, notes);
                }
                catch (HttpRequestException)
                {
                    // No internet - get from local DB
                    var localNotes = await _localDb.GetAllNotesAsync(userId);
                    var notes = localNotes.Select(n => n.ToNote()).ToList();
                    return (true, "Offline mode - showing local data", notes);
                }
            }
            catch (Exception ex) 
            { 
                // Fallback to local DB on any error
                try
                {
                    if (!string.IsNullOrEmpty(UserId))
                    {
                        var userId = Guid.Parse(UserId);
                        var localNotes = await _localDb.GetAllNotesAsync(userId);
                        var notes = localNotes.Select(n => n.ToNote()).ToList();
                        return (true, "Offline mode", notes);
                    }
                }
                catch { }
                
                return (false, ex.Message, new List<Note>()); 
            }
        }

        public async Task<(bool Success, string Error, Note? Created)> CreateNoteAsync(Note note)
        {
            await EnsureInitializedAsync();
            try
            {
                if (string.IsNullOrEmpty(UserId)) return (false, "User not authenticated.", null);
                note.user_id = Guid.Parse(UserId);
                note.created_at = DateTime.UtcNow;
                note.updated_at = DateTime.UtcNow;
                
                // Save locally first
                var localNote = NoteLocal.FromNote(note);
                localNote.IsSynced = false;
                await _localDb.SaveNoteAsync(localNote);
                
                // Try to save to server
                try
                {
                    var response = await _client.From<Note>().Insert(note);
                    if (response.Model != null)
                    {
                        // Mark as synced
                        await _localDb.MarkAsSyncedAsync(response.Model.id);
                        return (true, string.Empty, response.Model);
                    }
                    return (false, "Failed to create note on server", note);
                }
                catch (HttpRequestException)
                {
                    // Offline - note saved locally
                    return (true, "Saved offline - will sync when online", note);
                }
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public async Task<bool> UpdateNoteAsync(Note note) 
        { 
            try 
            { 
                note.updated_at = DateTime.UtcNow;
                
                // Update locally first
                var localNote = NoteLocal.FromNote(note);
                localNote.IsSynced = false;
                await _localDb.SaveNoteAsync(localNote);
                
                // Try to update on server
                try
                {
                    var response = await _client.From<Note>().Update(note); 
                    if (response.Model != null)
                    {
                        await _localDb.MarkAsSyncedAsync(note.id);
                        return true;
                    }
                    return false;
                }
                catch (HttpRequestException)
                {
                    // Offline - updated locally
                    return true;
                }
            } 
            catch { return false; } 
        }
        
        public async Task<bool> DeleteNoteAsync(Note note) 
        { 
            try 
            { 
                // Delete locally first
                await _localDb.DeleteNoteAsync(note.id);
                
                // Try to delete from server
                try
                {
                    await _client.From<Note>().Delete(note); 
                    return true;
                }
                catch (HttpRequestException)
                {
                    // Offline - deleted locally
                    return true;
                }
            } 
            catch { return false; } 
        }
        
        // Sync unsynced notes when coming back online
        public async Task<int> SyncOfflineNotesAsync()
        {
            if (string.IsNullOrEmpty(UserId)) return 0;
            
            try
            {
                var userId = Guid.Parse(UserId);
                var unsyncedNotes = await _localDb.GetUnsyncedNotesAsync(userId);
                int syncedCount = 0;
                
                foreach (var localNote in unsyncedNotes)
                {
                    try
                    {
                        var note = localNote.ToNote();
                        
                        if (localNote.IsDeleted)
                        {
                            await _client.From<Note>().Delete(note);
                        }
                        else
                        {
                            // Try update first, if fails then insert
                            var response = await _client.From<Note>().Update(note);
                            if (response.Model == null)
                            {
                                await _client.From<Note>().Insert(note);
                            }
                        }
                        
                        await _localDb.MarkAsSyncedAsync(localNote.Id);
                        syncedCount++;
                    }
                    catch
                    {
                        // Skip this note and continue
                        continue;
                    }
                }
                
                return syncedCount;
            }
            catch
            {
                return 0;
            }
        }
    }
}