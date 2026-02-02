using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class SubjectsViewModel : BaseViewModel
    {
        private readonly ISubjectService? _subjectService;

        private ObservableCollection<Subject> _subjects = new();
        private string _searchQuery = "";
        private int _selectedYear = 0;
        private bool _isRefreshing;

        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set
            {
                SetProperty(ref _subjects, value);
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasData));
            }
        }

        public bool IsEmpty => !IsBusy && Subjects.Count == 0;
        public bool HasData => Subjects.Count > 0;

        public string SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public int SelectedYear
        {
            get => _selectedYear;
            set => SetProperty(ref _selectedYear, value);
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public ICommand LoadSubjectsCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand FilterByYearCommand { get; }
        public ICommand OpenSubjectCommand { get; }

        public SubjectsViewModel()
        {
            _subjectService = Application.Current?.Handler?.MauiContext?.Services.GetService<ISubjectService>();

            LoadSubjectsCommand = new Command(async () => await LoadSubjectsAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            SearchCommand = new Command(async () => await LoadSubjectsAsync());
            FilterByYearCommand = new Command<string>(async (year) => await FilterByYearAsync(year));
            OpenSubjectCommand = new Command<Subject>(async (subject) => await OpenSubjectAsync(subject));
        }

        private async Task LoadSubjectsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                Subjects.Clear();

                if (_subjectService != null)
                {
                    var result = await _subjectService.GetSubjectsAsync(
                        yearOfStudy: SelectedYear > 0 ? SelectedYear : null,
                        searchQuery: string.IsNullOrEmpty(SearchQuery) ? null : SearchQuery);

                    if (result.Success)
                    {
                        foreach (var subject in result.Data)
                        {
                            Subjects.Add(subject);
                        }
                    }
                }
            }
            finally
            {
                IsBusy = false;
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasData));
            }
        }

        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadSubjectsAsync();
            IsRefreshing = false;
        }

        private async Task FilterByYearAsync(string yearStr)
        {
            if (int.TryParse(yearStr, out int year))
            {
                SelectedYear = year;
                await LoadSubjectsAsync();
            }
        }

        private async Task OpenSubjectAsync(Subject subject)
        {
            if (subject == null) return;
            await Shell.Current.GoToAsync($"SubjectDetailsPage?subjectId={subject.Id}");
        }
    }
}
