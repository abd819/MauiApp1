using System;
using System.ComponentModel;
using System.Windows.Input;
using MauiApp1.Models;
using Microsoft.Maui.Controls;

namespace MauiApp1.ViewModels
{
    [QueryProperty(nameof(Note), "Note")]
    public class NoteDetailsViewModel : INotifyPropertyChanged
    {
        private Note _note;
        
        public Note Note
        {
            get => _note;
            set
            {
                _note = value;
                OnPropertyChanged(nameof(Note));
                OnPropertyChanged(nameof(HasLink));
                OnPropertyChanged(nameof(HasTags));
                OnPropertyChanged(nameof(TagsList));
            }
        }

        public bool HasLink => !string.IsNullOrWhiteSpace(Note?.link);
        public bool HasTags => !string.IsNullOrWhiteSpace(Note?.tags);
        public string TagsList => Note?.tags?.Replace(",", " • ") ?? string.Empty;
        public string FormattedTagsList => Note != null ? string.Join(" • ", Note.TagsList) : string.Empty;

        public ICommand EditNoteCommand { get; }
        public ICommand OpenLinkCommand { get; }
        public ICommand BackCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public NoteDetailsViewModel()
        {
            EditNoteCommand = new Command(async () => await EditNoteAsync());
            OpenLinkCommand = new Command(async () => await OpenLinkAsync());
            BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private void OnPropertyChanged(string name) => 
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private async Task EditNoteAsync()
        {
            if (Note == null) return;
            
            var parameters = new Dictionary<string, object>
            {
                { "Note", Note }
            };
            await Shell.Current.GoToAsync(nameof(Views.EditNotePage), parameters);
        }

        private async Task OpenLinkAsync()
        {
            if (string.IsNullOrWhiteSpace(Note?.link))
                return;

            try
            {
                var uri = new Uri(Note.link);
                await Browser.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Cannot open link: {ex.Message}", "OK");
            }
        }
    }
}
