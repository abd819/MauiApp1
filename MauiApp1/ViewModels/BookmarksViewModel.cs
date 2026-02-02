using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.ViewModels
{
    public class BookmarksViewModel : BaseViewModel
    {
        private readonly IBookmarkService? _bookmarkService;

        private ObservableCollection<Post> _bookmarkedPosts = new();
        private ObservableCollection<EducationalResource> _bookmarkedResources = new();
        private bool _isRefreshing;
        private int _selectedTabIndex;

        public ObservableCollection<Post> BookmarkedPosts
        {
            get => _bookmarkedPosts;
            set => SetProperty(ref _bookmarkedPosts, value);
        }

        public ObservableCollection<EducationalResource> BookmarkedResources
        {
            get => _bookmarkedResources;
            set => SetProperty(ref _bookmarkedResources, value);
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                SetProperty(ref _selectedTabIndex, value);
                OnPropertyChanged(nameof(PostsTabColor));
                OnPropertyChanged(nameof(ResourcesTabColor));
                OnPropertyChanged(nameof(ShowPosts));
                OnPropertyChanged(nameof(ShowResources));
            }
        }

        public Color PostsTabColor => SelectedTabIndex == 0 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color ResourcesTabColor => SelectedTabIndex == 1 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public bool ShowPosts => SelectedTabIndex == 0;
        public bool ShowResources => SelectedTabIndex == 1;

        public ICommand LoadBookmarksCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SelectTabCommand { get; }
        public ICommand OpenPostCommand { get; }
        public ICommand OpenResourceCommand { get; }
        public ICommand RemovePostBookmarkCommand { get; }
        public ICommand RemoveResourceBookmarkCommand { get; }
        public ICommand BackCommand { get; }

        public BookmarksViewModel()
        {
            _bookmarkService = Application.Current?.Handler?.MauiContext?.Services.GetService<IBookmarkService>();

            LoadBookmarksCommand = new Command(async () => await LoadBookmarksAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            SelectTabCommand = new Command<string>((index) => SelectedTabIndex = int.Parse(index));
            OpenPostCommand = new Command<Post>(async (p) => await OpenPostAsync(p));
            OpenResourceCommand = new Command<EducationalResource>(async (r) => await OpenResourceAsync(r));
            RemovePostBookmarkCommand = new Command<Post>(async (p) => await RemovePostBookmarkAsync(p));
            RemoveResourceBookmarkCommand = new Command<EducationalResource>(async (r) => await RemoveResourceBookmarkAsync(r));
            BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task LoadBookmarksAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                // Demo data - Posts
                BookmarkedPosts.Clear();
                BookmarkedPosts.Add(new Post
                {
                    Id = Guid.NewGuid(),
                    Title = "نصائح للنجاح في مادة الرياضيات",
                    Content = "إليكم بعض النصائح المهمة للتحضير لامتحان الرياضيات...",
                    Category = "tips",
                    CommentsCount = 45,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    Author = new UserProfile { FullName = "سارة أحمد" }
                });
                BookmarkedPosts.Add(new Post
                {
                    Id = Guid.NewGuid(),
                    Title = "تجربتي مع الأستاذ محمد في مادة الخوارزميات",
                    Content = "الأستاذ ممتاز جداً ويشرح بطريقة سلسة...",
                    Category = "experience",
                    CommentsCount = 23,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    Author = new UserProfile { FullName = "خالد عمر" }
                });
                BookmarkedPosts.Add(new Post
                {
                    Id = Guid.NewGuid(),
                    Title = "سؤال عن مشروع قواعد البيانات",
                    Content = "هل يمكن استخدام MongoDB بدلاً من PostgreSQL؟",
                    Category = "question",
                    CommentsCount = 18,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    Author = new UserProfile { FullName = "ليلى محمد" }
                });

                // Demo data - Resources
                BookmarkedResources.Clear();
                BookmarkedResources.Add(new EducationalResource
                {
                    Id = Guid.NewGuid(),
                    Title = "ملخص مادة الخوارزميات",
                    Description = "ملخص شامل لجميع المحاضرات",
                    ResourceType = "summary",
                    FileType = "pdf",
                    FileSize = 2500000,
                    DownloadCount = 156,
                    CreatedAt = DateTime.UtcNow.AddSeconds(-2)
                });
                BookmarkedResources.Add(new EducationalResource
                {
                    Id = Guid.NewGuid(),
                    Title = "نماذج امتحانات قواعد البيانات",
                    Description = "امتحانات السنوات السابقة مع الحلول",
                    ResourceType = "exam",
                    FileType = "pdf",
                    FileSize = 5000000,
                    DownloadCount = 234,
                    CreatedAt = DateTime.UtcNow.AddSeconds(-10)
                });
                BookmarkedResources.Add(new EducationalResource
                {
                    Id = Guid.NewGuid(),
                    Title = "محاضرات البرمجة الكائنية",
                    Description = "جميع محاضرات الفصل الأول",
                    ResourceType = "lesson",
                    FileType = "pptx",
                    FileSize = 15000000,
                    DownloadCount = 89,
                    CreatedAt = DateTime.UtcNow.AddSeconds(-15)
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadBookmarksAsync();
            IsRefreshing = false;
        }

        private async Task OpenPostAsync(Post post)
        {
            if (post == null) return;
            await Shell.Current.GoToAsync($"PostDetailsPage?postId={post.Id}");
        }

        private async Task OpenResourceAsync(EducationalResource resource)
        {
            if (resource == null) return;
            await Shell.Current.GoToAsync($"ResourceDetailsPage?resourceId={resource.Id}");
        }

        private async Task RemovePostBookmarkAsync(Post post)
        {
            if (post == null) return;

            var confirm = await Application.Current!.MainPage!.DisplayAlert(
                "إزالة من المحفوظات",
                "هل تريد إزالة هذا المنشور من المحفوظات؟",
                "نعم",
                "إلغاء"
            );

            if (confirm)
            {
                BookmarkedPosts.Remove(post);
            }
        }

        private async Task RemoveResourceBookmarkAsync(EducationalResource resource)
        {
            if (resource == null) return;

            var confirm = await Application.Current!.MainPage!.DisplayAlert(
                "إزالة من المحفوظات",
                "هل تريد إزالة هذا الملف من المحفوظات؟",
                "نعم",
                "إلغاء"
            );

            if (confirm)
            {
                BookmarkedResources.Remove(resource);
            }
        }
    }
}
