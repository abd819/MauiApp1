using System.Linq;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using MauiApp1.Models;
using MauiApp1.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.ViewModels
{
    public class NotesViewModel : INotifyPropertyChanged
    {
        private readonly SupabaseService _supabase;
        public ObservableCollection<Note> Notes { get; } = new();
        private bool _isBusy;
        public bool IsBusy { get => _isBusy; set { _isBusy = value; OnPropertyChanged(nameof(IsBusy)); } }
        private string _searchQuery = string.Empty;
        public string SearchQuery 
        { 
            get => _searchQuery; 
            set 
            { 
                _searchQuery = value; 
                OnPropertyChanged(nameof(SearchQuery)); 
                FilterNotes(); 
            } 
        }

        public ObservableCollection<Note> FilteredNotes { get; } = new();
        public ObservableCollection<Note> FavoriteNotes { get; } = new();

        public bool IsEmpty => Notes.Count == 0 && !IsBusy;
        public bool HasNotes => Notes.Count > 0;

        public string UserEmail => _supabase.UserEmail;
        public string UserPhone => _supabase.UserPhone; // Note: Ensure SupabaseService has this

        public ICommand LoadNotesCommand { get; }
        public ICommand LoadFavoritesCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }
        public ICommand OpenAddNoteCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand DeleteNoteCommand { get; }
        public ICommand SelectNoteCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public NotesViewModel(SupabaseService supabase)
        {
            _supabase = supabase;
            LoadNotesCommand = new Command(async () => await LoadAsync());
            LoadFavoritesCommand = new Command(async () => await LoadFavoritesAsync());
            ToggleFavoriteCommand = new Command<Note>(async (note) => await ToggleFavoriteAsync(note));
            OpenAddNoteCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Views.AddNotePage)));
            LogoutCommand = new Command(async () => 
            { 
                await _supabase.SignOutAsync(); 
                if (Application.Current != null)
                {
                    Application.Current.MainPage = new NavigationPage(Application.Current.Handler.MauiContext!.Services.GetRequiredService<Views.LoginPage>());
                }
            });
            DeleteNoteCommand = new Command<Note>(async (note) => await DeleteAsync(note));
            SelectNoteCommand = new Command<Note>(async (note) => await SelectAsync(note));
        }

        public async Task LoadAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrEmpty(_supabase.UserId)) return;

            IsBusy = true;
            try 
            {
                var (success, error, data) = await _supabase.GetNotesAsync();
                if (success)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        Notes.Clear();
                        foreach (var n in data) Notes.Add(n);
                        FilterNotes();
                        OnPropertyChanged(nameof(IsEmpty));
                        OnPropertyChanged(nameof(HasNotes));
                    });
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { IsBusy = false; OnPropertyChanged(nameof(IsEmpty)); OnPropertyChanged(nameof(HasNotes)); }
        }

        public async Task LoadFavoritesAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try 
            {
                var (success, error, data) = await _supabase.GetNotesAsync(); // Or a specific favorites query
                if (success)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        FavoriteNotes.Clear();
                        foreach (var n in data.Where(x => x.is_favorite)) FavoriteNotes.Add(n);
                    });
                }
            }
            finally { IsBusy = false; }
        }

        public async Task ToggleFavoriteAsync(Note note)
        {
            note.is_favorite = !note.is_favorite;
            await _supabase.UpdateNoteAsync(note);
            await LoadAsync();
            await LoadFavoritesAsync();
        }

        private void FilterNotes()
        {
            string query = SearchQuery.ToLower();
            FilteredNotes.Clear();
            var filtered = Notes.Where(n => n.title.ToLower().Contains(query) || n.content.ToLower().Contains(query));
            foreach (var n in filtered) FilteredNotes.Add(n);
        }

        public async Task DeleteAsync(Note note)
        {
            if (note == null) return;
            var success = await _supabase.DeleteNoteAsync(note);
            if (success)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Notes.Remove(note);
                    FilteredNotes.Remove(note);
                    FavoriteNotes.Remove(note);
                    OnPropertyChanged(nameof(IsEmpty));
                    OnPropertyChanged(nameof(HasNotes));
                });
            }
        }

        private async Task SelectAsync(Note note)
        {
            if (note == null) return;
            var parameters = new Dictionary<string, object>
            {
                { "Note", note }
            };
            await Shell.Current.GoToAsync(nameof(Views.NoteDetailsPage), parameters);
        }
    }
}