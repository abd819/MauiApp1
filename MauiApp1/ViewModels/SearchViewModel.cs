using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.ViewModels
{
    public class SearchViewModel : BaseViewModel
    {
        private string _searchText = "";
        private int _selectedTabIndex;
        private ObservableCollection<Post> _posts = new();
        private ObservableCollection<Teacher> _teachers = new();
        private ObservableCollection<Subject> _subjects = new();
        private ObservableCollection<EducationalResource> _resources = new();
        private ObservableCollection<UserProfile> _users = new();
        private bool _hasSearched;

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                OnPropertyChanged(nameof(CanSearch));
            }
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                SetProperty(ref _selectedTabIndex, value);
                OnPropertyChanged(nameof(AllTabColor));
                OnPropertyChanged(nameof(PostsTabColor));
                OnPropertyChanged(nameof(TeachersTabColor));
                OnPropertyChanged(nameof(SubjectsTabColor));
                OnPropertyChanged(nameof(ResourcesTabColor));
                OnPropertyChanged(nameof(UsersTabColor));
                OnPropertyChanged(nameof(ShowAll));
                OnPropertyChanged(nameof(ShowPosts));
                OnPropertyChanged(nameof(ShowTeachers));
                OnPropertyChanged(nameof(ShowSubjects));
                OnPropertyChanged(nameof(ShowResources));
                OnPropertyChanged(nameof(ShowUsers));
            }
        }

        public ObservableCollection<Post> Posts
        {
            get => _posts;
            set => SetProperty(ref _posts, value);
        }

        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set => SetProperty(ref _teachers, value);
        }

        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set => SetProperty(ref _subjects, value);
        }

        public ObservableCollection<EducationalResource> Resources
        {
            get => _resources;
            set => SetProperty(ref _resources, value);
        }

        public ObservableCollection<UserProfile> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public bool HasSearched
        {
            get => _hasSearched;
            set => SetProperty(ref _hasSearched, value);
        }

        public bool CanSearch => !string.IsNullOrWhiteSpace(SearchText);

        // Tab colors
        public Color AllTabColor => SelectedTabIndex == 0 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color PostsTabColor => SelectedTabIndex == 1 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color TeachersTabColor => SelectedTabIndex == 2 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color SubjectsTabColor => SelectedTabIndex == 3 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color ResourcesTabColor => SelectedTabIndex == 4 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color UsersTabColor => SelectedTabIndex == 5 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");

        // Show filters
        public bool ShowAll => SelectedTabIndex == 0;
        public bool ShowPosts => SelectedTabIndex == 0 || SelectedTabIndex == 1;
        public bool ShowTeachers => SelectedTabIndex == 0 || SelectedTabIndex == 2;
        public bool ShowSubjects => SelectedTabIndex == 0 || SelectedTabIndex == 3;
        public bool ShowResources => SelectedTabIndex == 0 || SelectedTabIndex == 4;
        public bool ShowUsers => SelectedTabIndex == 0 || SelectedTabIndex == 5;

        public bool HasResults => Posts.Any() || Teachers.Any() || Subjects.Any() || Resources.Any() || Users.Any();

        public ICommand SearchCommand { get; }
        public ICommand SelectTabCommand { get; }
        public ICommand OpenPostCommand { get; }
        public ICommand OpenTeacherCommand { get; }
        public ICommand OpenSubjectCommand { get; }
        public ICommand OpenResourceCommand { get; }
        public ICommand OpenUserCommand { get; }
        public ICommand BackCommand { get; }

        public SearchViewModel()
        {
            SearchCommand = new Command(async () => await SearchAsync());
            SelectTabCommand = new Command<string>((index) => SelectedTabIndex = int.Parse(index));
            OpenPostCommand = new Command<Post>(async (p) => await Shell.Current.GoToAsync($"PostDetailsPage?postId={p.Id}"));
            OpenTeacherCommand = new Command<Teacher>(async (t) => await Shell.Current.GoToAsync($"TeacherDetailsPage?teacherId={t.Id}"));
            OpenSubjectCommand = new Command<Subject>(async (s) => await Shell.Current.GoToAsync($"SubjectDetailsPage?subjectId={s.Id}"));
            OpenResourceCommand = new Command<EducationalResource>(async (r) => await Shell.Current.GoToAsync($"ResourceDetailsPage?resourceId={r.Id}"));
            OpenUserCommand = new Command<UserProfile>(async (u) => await Shell.Current.GoToAsync($"UserProfilePage?userId={u.Id}"));
            BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task SearchAsync()
        {
            if (!CanSearch) return;

            try
            {
                IsBusy = true;
                HasSearched = true;

                // Clear previous results
                Posts.Clear();
                Teachers.Clear();
                Subjects.Clear();
                Resources.Clear();
                Users.Clear();

                // Simulate search delay
                await Task.Delay(300);

                var query = SearchText.ToLower();

                // Demo search results
                if (query.Contains("خوارز") || query.Contains("algo"))
                {
                    Posts.Add(new Post
                    {
                        Id = Guid.NewGuid(),
                        Title = "تجربتي مع مادة الخوارزميات",
                        Content = "مادة صعبة لكن ممتعة جداً...",
                        Category = "experience",
                        CreatedAt = DateTime.UtcNow.AddDays(-3)
                    });
                    Subjects.Add(new Subject
                    {
                        Id = Guid.NewGuid(),
                        Name = "الخوارزميات وهياكل البيانات",
                        Code = "CS201",
                        Semester = "الفصل الأول"
                    });
                    Resources.Add(new EducationalResource
                    {
                        Id = Guid.NewGuid(),
                        Title = "ملخص الخوارزميات",
                        ResourceType = "summary",
                        FileType = "pdf"
                    });
                }

                if (query.Contains("محمد") || query.Contains("أستاذ"))
                {
                    Teachers.Add(new Teacher
                    {
                        Id = Guid.NewGuid(),
                        FullName = "د. محمد أحمد",
                        Department = "قسم علوم الحاسوب",
                        AverageRating = 4.5m
                    });
                    Users.Add(new UserProfile
                    {
                        Id = Guid.NewGuid(),
                        FullName = "محمد علي",
                        AcademicYear = "السنة الثالثة"
                    });
                }

                if (query.Contains("قواعد") || query.Contains("data"))
                {
                    Subjects.Add(new Subject
                    {
                        Id = Guid.NewGuid(),
                        Name = "قواعد البيانات",
                        Code = "CS301",
                        Semester = "الفصل الثاني"
                    });
                    Resources.Add(new EducationalResource
                    {
                        Id = Guid.NewGuid(),
                        Title = "نماذج امتحانات قواعد البيانات",
                        ResourceType = "exam",
                        FileType = "pdf"
                    });
                }

                // Add some generic results if query is long enough
                if (query.Length >= 2)
                {
                    Posts.Add(new Post
                    {
                        Id = Guid.NewGuid(),
                        Title = $"نتيجة بحث عن: {SearchText}",
                        Content = "هذا منشور تجريبي يظهر نتائج البحث...",
                        Category = "general",
                        CreatedAt = DateTime.UtcNow.AddHours(-5)
                    });
                }

                OnPropertyChanged(nameof(HasResults));
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
