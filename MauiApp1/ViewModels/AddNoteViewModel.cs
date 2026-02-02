using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using MauiApp1.Models;
using MauiApp1.Services;

namespace MauiApp1.ViewModels
{
    public class AddNoteViewModel : INotifyPropertyChanged
    {
        private readonly SupabaseService _supabase;
        private string _title = string.Empty;
        private string _content = string.Empty;
        private string _link = string.Empty;
        private string _tags = string.Empty;
        private string _selectedCategory = "General";
        private string _selectedColor = "#1E1E1E";
        private bool _isBusy;
        private string _error = string.Empty;

        public string Title { get => _title; set { _title = value; OnPropertyChanged(nameof(Title)); } }
        public string Content { get => _content; set { _content = value; OnPropertyChanged(nameof(Content)); } }
        public string Link { get => _link; set { _link = value; OnPropertyChanged(nameof(Link)); } }
        public string Tags { get => _tags; set { _tags = value; OnPropertyChanged(nameof(Tags)); } }
        public string SelectedCategory { get => _selectedCategory; set { _selectedCategory = value; OnPropertyChanged(nameof(SelectedCategory)); } }
        public string SelectedColor { get => _selectedColor; set { _selectedColor = value; OnPropertyChanged(nameof(SelectedColor)); } }
        public bool IsBusy { get => _isBusy; set { _isBusy = value; OnPropertyChanged(nameof(IsBusy)); } }
        public string Error { get => _error; set { _error = value; OnPropertyChanged(nameof(Error)); } }

        public ObservableCollection<string> Categories { get; } = new()
        {
            "General",
            "Work",
            "Personal",
            "Ideas",
            "Tasks",
            "Study",
            "Projects",
            "Travel",
            "Health",
            "Finance"
        };

        public ObservableCollection<string> AvailableColors { get; } = new()
        {
            "#1E1E1E", // Dark Gray
            "#C62828", // Red
            "#AD1457", // Pink
            "#6A1B9A", // Purple
            "#4527A0", // Deep Purple
            "#283593", // Indigo
            "#1565C0", // Blue
            "#0277BD", // Light Blue
            "#00838F", // Cyan
            "#00695C", // Teal
            "#2E7D32", // Green
            "#558B2F", // Light Green
            "#9E9D24", // Lime
            "#F9A825", // Yellow
            "#FF8F00", // Amber
            "#E65100", // Orange
            "#D84315", // Deep Orange
            "#4E342E"  // Brown
        };

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public AddNoteViewModel(SupabaseService supabase)
        {
            _supabase = supabase;
            SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task SaveAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(Title))
            {
                Error = "Title is required.";
                return;
            }

            IsBusy = true;
            Error = string.Empty;

            try 
            {
                var note = new Note
                {
                    title = Title,
                    content = Content ?? string.Empty,
                    link = Link ?? string.Empty,
                    tags = Tags ?? string.Empty,
                    category = SelectedCategory,
                    color = SelectedColor,
                    created_at = DateTime.UtcNow,
                    updated_at = DateTime.UtcNow
                };

                // Save to database (online or offline)
                var (success, err, created) = await _supabase.CreateNoteAsync(note);

                if (success && created != null)
                {
                    // Navigation back to list after success
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    // Surface real Supabase failure
                    Error = string.IsNullOrEmpty(err) ? "Failed to save note." : err;
                }
            }
            catch (Exception ex)
            {
                Error = $"Save Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
