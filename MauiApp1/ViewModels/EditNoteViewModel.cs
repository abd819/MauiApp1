using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using MauiApp1.Models;
using MauiApp1.Services;

namespace MauiApp1.ViewModels
{
    [QueryProperty(nameof(Note), "Note")]
    public class EditNoteViewModel : INotifyPropertyChanged
    {
        private readonly SupabaseService _supabase;
        private Note _note;
        private string _title = string.Empty;
        private string _content = string.Empty;
        private string _link = string.Empty;
        private string _tags = string.Empty;
        private string _selectedCategory = "General";
        private string _selectedColor = "#1E1E1E";
        private bool _isBusy;
        private string _error = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public Note Note
        {
            get => _note;
            set
            {
                _note = value;
                if (_note != null)
                {
                    Title = _note.title;
                    Content = _note.content;
                    Link = _note.link;
                    Tags = _note.tags;
                    SelectedCategory = _note.category;
                    SelectedColor = _note.color;
                }
                OnPropertyChanged(nameof(Note));
            }
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(nameof(Title)); }
        }

        public string Content
        {
            get => _content;
            set { _content = value; OnPropertyChanged(nameof(Content)); }
        }

        public string Link
        {
            get => _link;
            set
            {
                _link = value;
                OnPropertyChanged(nameof(Link));
                OnPropertyChanged(nameof(HasLink));
            }
        }

        public string Tags
        {
            get => _tags;
            set { _tags = value; OnPropertyChanged(nameof(Tags)); }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(nameof(SelectedCategory)); }
        }

        public string SelectedColor
        {
            get => _selectedColor;
            set { _selectedColor = value; OnPropertyChanged(nameof(SelectedColor)); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(nameof(IsBusy)); }
        }

        public string Error
        {
            get => _error;
            set { _error = value; OnPropertyChanged(nameof(Error)); }
        }

        public bool HasLink => !string.IsNullOrWhiteSpace(Link);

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
        public ICommand OpenLinkCommand { get; }

        public EditNoteViewModel(SupabaseService supabase)
        {
            _supabase = supabase;
            SaveCommand = new Command(async () => await SaveAsync(), () => !IsBusy);
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            OpenLinkCommand = new Command(async () => await OpenLinkAsync());
        }

        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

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
                if (_note != null)
                {
                    _note.title = Title;
                    _note.content = Content ?? string.Empty;
                    _note.link = Link ?? string.Empty;
                    _note.tags = Tags ?? string.Empty;
                    _note.category = SelectedCategory;
                    _note.color = SelectedColor;
                    _note.updated_at = DateTime.UtcNow;

                    var success = await _supabase.UpdateNoteAsync(_note);

                    if (success)
                    {
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        Error = "Failed to update note. Please try again.";
                    }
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

        private async Task OpenLinkAsync()
        {
            if (string.IsNullOrWhiteSpace(Link))
                return;

            try
            {
                var uri = new Uri(Link);
                await Browser.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Cannot open link: {ex.Message}", "OK");
            }
        }
    }
}
