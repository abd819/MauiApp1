using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class TeacherDetailsViewModel : BaseViewModel
    {
        private readonly ITeacherService? _teacherService;
        private readonly IPostService? _postService;

        private Teacher? _teacher;
        private ObservableCollection<TeacherRating> _ratings = new();
        private ObservableCollection<Post> _relatedPosts = new();
        private int _postsCount;
        private decimal _teachingQuality;
        private decimal _accessibility;
        private decimal _gradingFairness;

        public Teacher? Teacher
        {
            get => _teacher;
            set => SetProperty(ref _teacher, value);
        }

        public ObservableCollection<TeacherRating> Ratings
        {
            get => _ratings;
            set => SetProperty(ref _ratings, value);
        }

        public ObservableCollection<Post> RelatedPosts
        {
            get => _relatedPosts;
            set => SetProperty(ref _relatedPosts, value);
        }

        public int PostsCount
        {
            get => _postsCount;
            set => SetProperty(ref _postsCount, value);
        }

        public decimal TeachingQuality
        {
            get => _teachingQuality;
            set
            {
                SetProperty(ref _teachingQuality, value);
                OnPropertyChanged(nameof(TeachingQualityProgress));
            }
        }

        public decimal Accessibility
        {
            get => _accessibility;
            set
            {
                SetProperty(ref _accessibility, value);
                OnPropertyChanged(nameof(AccessibilityProgress));
            }
        }

        public decimal GradingFairness
        {
            get => _gradingFairness;
            set
            {
                SetProperty(ref _gradingFairness, value);
                OnPropertyChanged(nameof(GradingFairnessProgress));
            }
        }

        public double TeachingQualityProgress => (double)TeachingQuality / 5.0;
        public double AccessibilityProgress => (double)Accessibility / 5.0;
        public double GradingFairnessProgress => (double)GradingFairness / 5.0;

        public ICommand LoadTeacherCommand { get; }
        public ICommand RateTeacherCommand { get; }
        public ICommand ViewAllPostsCommand { get; }

        public TeacherDetailsViewModel()
        {
            _teacherService = Application.Current?.Handler?.MauiContext?.Services.GetService<ITeacherService>();
            _postService = Application.Current?.Handler?.MauiContext?.Services.GetService<IPostService>();

            LoadTeacherCommand = new Command<string>(async (id) => await LoadTeacherAsync(id));
            RateTeacherCommand = new Command(async () => await RateTeacherAsync());
            ViewAllPostsCommand = new Command(async () => await ViewAllPostsAsync());
        }

        private async Task LoadTeacherAsync(string teacherIdStr)
        {
            if (!Guid.TryParse(teacherIdStr, out Guid teacherId)) return;

            try
            {
                IsBusy = true;

                if (_teacherService != null)
                {
                    var result = await _teacherService.GetTeacherByIdAsync(teacherId);
                    if (result.Success && result.Data != null)
                    {
                        Teacher = result.Data;

                        // Load ratings
                        var ratingsData = await _teacherService.GetTeacherRatingsAsync(teacherId);
                        Ratings.Clear();
                        foreach (var rating in ratingsData)
                        {
                            Ratings.Add(rating);
                        }

                        // Calculate averages
                        if (ratingsData.Count > 0)
                        {
                            TeachingQuality = (decimal)ratingsData.Where(r => r.TeachingQuality.HasValue).Average(r => r.TeachingQuality ?? 0);
                            Accessibility = (decimal)ratingsData.Where(r => r.Accessibility.HasValue).Average(r => r.Accessibility ?? 0);
                            GradingFairness = (decimal)ratingsData.Where(r => r.GradingFairness.HasValue).Average(r => r.GradingFairness ?? 0);
                        }
                    }

                    // Load related posts
                    if (_postService != null)
                    {
                        var posts = await _postService.GetPostsByTeacherAsync(teacherId);
                        PostsCount = posts.Count;
                        RelatedPosts.Clear();
                        foreach (var post in posts.Take(3))
                        {
                            RelatedPosts.Add(post);
                        }
                    }
                }
                else
                {
                    // Demo data
                    Teacher = new Teacher
                    {
                        Id = teacherId,
                        FullName = "د. محمد أحمد",
                        Department = "علوم الحاسوب",
                        Subjects = new[] { "الخوارزميات", "هياكل البيانات", "البرمجة" },
                        AverageRating = 4.5m,
                        TotalRatings = 45,
                        IsVerified = true
                    };

                    TeachingQuality = 4.6m;
                    Accessibility = 4.2m;
                    GradingFairness = 4.3m;
                    PostsCount = 12;

                    Ratings.Clear();
                    Ratings.Add(new TeacherRating
                    {
                        OverallRating = 5,
                        Review = "أستاذ ممتاز، شرحه واضح ومفهوم. أنصح الجميع بالدراسة معه.",
                        SubjectName = "الخوارزميات",
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    });
                    Ratings.Add(new TeacherRating
                    {
                        OverallRating = 4,
                        Review = "جيد جداً في الشرح لكن الامتحانات صعبة بعض الشيء.",
                        SubjectName = "هياكل البيانات",
                        CreatedAt = DateTime.UtcNow.AddDays(-10)
                    });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RateTeacherAsync()
        {
            if (Teacher == null) return;
            await Shell.Current.GoToAsync($"RateTeacherPage?teacherId={Teacher.Id}&teacherName={Teacher.FullName}");
        }

        private async Task ViewAllPostsAsync()
        {
            if (Teacher == null) return;
            // Navigate to filtered posts
            await Shell.Current.GoToAsync($"..?filterTeacherId={Teacher.Id}");
        }
    }
}
