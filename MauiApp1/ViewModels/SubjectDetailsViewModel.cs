using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.ViewModels
{
    public class SubjectDetailsViewModel : BaseViewModel
    {
        private readonly ISubjectService? _subjectService;
        private readonly IResourceService? _resourceService;
        private readonly IPostService? _postService;

        private Subject? _subject;
        private ObservableCollection<EducationalResource> _resources = new();
        private ObservableCollection<Post> _relatedPosts = new();
        private ObservableCollection<Teacher> _teachers = new();

        public Subject? Subject
        {
            get => _subject;
            set
            {
                SetProperty(ref _subject, value);
                OnPropertyChanged(nameof(HasDescription));
            }
        }

        public ObservableCollection<EducationalResource> Resources
        {
            get => _resources;
            set => SetProperty(ref _resources, value);
        }

        public ObservableCollection<Post> RelatedPosts
        {
            get => _relatedPosts;
            set => SetProperty(ref _relatedPosts, value);
        }

        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set => SetProperty(ref _teachers, value);
        }

        public bool HasDescription => !string.IsNullOrEmpty(Subject?.Description);
        public int ResourcesCount => Resources.Count;

        public ICommand LoadSubjectCommand { get; }
        public ICommand ViewAllPostsCommand { get; }

        public SubjectDetailsViewModel()
        {
            _subjectService = Application.Current?.Handler?.MauiContext?.Services.GetService<ISubjectService>();
            _resourceService = Application.Current?.Handler?.MauiContext?.Services.GetService<IResourceService>();
            _postService = Application.Current?.Handler?.MauiContext?.Services.GetService<IPostService>();

            LoadSubjectCommand = new Command<string>(async (id) => await LoadSubjectAsync(id));
            ViewAllPostsCommand = new Command(async () => await ViewAllPostsAsync());
        }

        public async Task LoadSubjectAsync(string subjectIdStr)
        {
            if (!Guid.TryParse(subjectIdStr, out Guid subjectId)) return;

            try
            {
                IsBusy = true;

                // Demo data
                Subject = new Subject
                {
                    Id = subjectId,
                    Name = "الخوارزميات وهياكل البيانات",
                    Code = "CS201",
                    Department = "علوم الحاسوب",
                    Credits = 4,
                    YearOfStudy = 2,
                    DifficultyRating = 4.2m,
                    Description = "مادة تدرس أساسيات الخوارزميات وتحليلها، وهياكل البيانات المختلفة مثل المصفوفات والقوائم والأشجار والرسوم البيانية."
                };

                Resources.Clear();
                Resources.Add(new EducationalResource { Title = "ملخص الفصل الأول", ResourceType = "summary", FileType = "pdf", FileSize = 2500000 });
                Resources.Add(new EducationalResource { Title = "امتحان 2024", ResourceType = "exam", FileType = "pdf", FileSize = 1200000 });
                Resources.Add(new EducationalResource { Title = "تمارين محلولة", ResourceType = "exercise", FileType = "docx", FileSize = 800000 });

                RelatedPosts.Clear();
                RelatedPosts.Add(new Post { Title = "تجربتي مع مادة الخوارزميات", PostType = "experience", Content = "السلام عليكم، أريد مشاركتكم تجربتي...", CreatedAt = DateTime.UtcNow.AddDays(-2), CommentsCount = 15 });
                RelatedPosts.Add(new Post { Title = "نصائح للنجاح", PostType = "tip", Content = "إليكم بعض النصائح المهمة...", CreatedAt = DateTime.UtcNow.AddDays(-5), CommentsCount = 8 });

                Teachers.Clear();
                Teachers.Add(new Teacher { FullName = "د. محمد أحمد", AverageRating = 4.5m });
                Teachers.Add(new Teacher { FullName = "أ. فاطمة علي", AverageRating = 4.8m });
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ViewAllPostsAsync()
        {
            if (Subject == null) return;
            await Shell.Current.GoToAsync($"..?filterSubjectId={Subject.Id}");
        }
    }
}
