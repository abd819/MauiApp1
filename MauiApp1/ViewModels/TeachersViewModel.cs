using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class TeachersViewModel : BaseViewModel
    {
        private readonly ITeacherService? _teacherService;

        private ObservableCollection<Teacher> _teachers = new();
        private string _searchQuery = "";
        private bool _isRefreshing;
        private int _currentPage = 1;
        private bool _hasMore = true;

        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set
            {
                SetProperty(ref _teachers, value);
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasData));
            }
        }

        public bool IsEmpty => !IsBusy && Teachers.Count == 0;
        public bool HasData => Teachers.Count > 0;

        public string SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public ICommand LoadTeachersCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand LoadMoreCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand OpenTeacherCommand { get; }
        public ICommand AddTeacherCommand { get; }

        public TeachersViewModel(ITeacherService teacherService)
        {
            _teacherService = teacherService;

            LoadTeachersCommand = new Command(async () => await LoadTeachersAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            LoadMoreCommand = new Command(async () => await LoadMoreAsync());
            SearchCommand = new Command(async () => await SearchAsync());
            OpenTeacherCommand = new Command<Teacher>(async (teacher) => await OpenTeacherAsync(teacher));
            AddTeacherCommand = new Command(async () => await AddTeacherAsync());
        }

        private async Task LoadTeachersAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                _currentPage = 1;
                _hasMore = true;

                Teachers.Clear();

                if (_teacherService != null)
                {
                    var result = await _teacherService.GetTeachersAsync(
                        searchQuery: string.IsNullOrEmpty(SearchQuery) ? null : SearchQuery,
                        page: _currentPage);

                    if (result.Success)
                    {
                        foreach (var teacher in result.Data)
                        {
                            Teachers.Add(teacher);
                        }
                        _hasMore = result.Data.Count >= 20;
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
            await LoadTeachersAsync();
            IsRefreshing = false;
        }

        private async Task LoadMoreAsync()
        {
            if (IsBusy || !_hasMore) return;

            try
            {
                IsBusy = true;
                _currentPage++;

                if (_teacherService != null)
                {
                    var result = await _teacherService.GetTeachersAsync(
                        searchQuery: string.IsNullOrEmpty(SearchQuery) ? null : SearchQuery,
                        page: _currentPage);

                    if (result.Success)
                    {
                        foreach (var teacher in result.Data)
                        {
                            Teachers.Add(teacher);
                        }
                        _hasMore = result.Data.Count >= 20;
                    }
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SearchAsync()
        {
            await LoadTeachersAsync();
        }

        private async Task OpenTeacherAsync(Teacher teacher)
        {
            if (teacher == null) return;
            await Shell.Current.GoToAsync($"TeacherDetailsPage?teacherId={teacher.Id}");
        }

        private async Task AddTeacherAsync()
        {
            // Show dialog to add new teacher
            var name = await Application.Current!.MainPage!.DisplayPromptAsync(
                "إضافة أستاذ",
                "أدخل اسم الأستاذ:",
                "إضافة",
                "إلغاء",
                "اسم الأستاذ");

            if (!string.IsNullOrWhiteSpace(name) && _teacherService != null)
            {
                var newTeacher = new Teacher
                {
                    FullName = name,
                    Department = "غير محدد"
                };

                var result = await _teacherService.CreateTeacherAsync(newTeacher);
                if (result.Success)
                {
                    await LoadTeachersAsync();
                }
            }
        }
    }
}
