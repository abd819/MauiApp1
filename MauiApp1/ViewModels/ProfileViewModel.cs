using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;
using MauiApp1.Views;

namespace MauiApp1.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly IUserProfileService? _userProfileService;
        private readonly IPostService? _postService;
        private readonly SupabaseService? _supabaseService;

        private UserProfile? _currentUser;
        private ObservableCollection<Post> _userPosts = new();
        private int _postsCount;
        private int _followersCount;
        private int _followingCount;
        private bool _isRefreshing;
        private int _selectedTabIndex;

        public UserProfile? CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public ObservableCollection<Post> UserPosts
        {
            get => _userPosts;
            set => SetProperty(ref _userPosts, value);
        }

        public int PostsCount
        {
            get => _postsCount;
            set => SetProperty(ref _postsCount, value);
        }

        public int FollowersCount
        {
            get => _followersCount;
            set => SetProperty(ref _followersCount, value);
        }

        public int FollowingCount
        {
            get => _followingCount;
            set => SetProperty(ref _followingCount, value);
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
                OnPropertyChanged(nameof(SavedTabColor));
                OnPropertyChanged(nameof(LikedTabColor));
            }
        }

        public Color PostsTabColor => SelectedTabIndex == 0 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color SavedTabColor => SelectedTabIndex == 1 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");
        public Color LikedTabColor => SelectedTabIndex == 2 ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#666666");

        public ICommand LoadProfileCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand EditProfileCommand { get; }
        public ICommand NotificationsCommand { get; }
        public ICommand BookmarksCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand SelectTabCommand { get; }
        public ICommand OpenPostCommand { get; }

        public ProfileViewModel(IUserProfileService userProfileService, IPostService postService, SupabaseService supabaseService)
        {
            _userProfileService = userProfileService;
            _postService = postService;
            _supabaseService = supabaseService;

            LoadProfileCommand = new Command(async () => await LoadProfileAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            EditProfileCommand = new Command(async () => await Shell.Current.GoToAsync("EditProfilePage"));
            NotificationsCommand = new Command(async () => await Shell.Current.GoToAsync("NotificationsPage"));
            BookmarksCommand = new Command(async () => await Shell.Current.GoToAsync("BookmarksPage"));
            SettingsCommand = new Command(async () => await ShowSettingsAsync());
            LogoutCommand = new Command(async () => await LogoutAsync());
            SelectTabCommand = new Command<string>((index) => SelectedTabIndex = int.Parse(index));
            OpenPostCommand = new Command<Post>(async (p) => await OpenPostAsync(p));
        }

        private async Task LoadProfileAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                // Load user profile from service
                if (_userProfileService != null && _supabaseService != null)
                {
                    var userIdStr = _supabaseService.UserId;
                    if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var userId))
                    {
                        var result = await _userProfileService.GetProfileAsync(userId);
                        if (result.Success && result.Data != null)
                        {
                            CurrentUser = result.Data;
                        }
                    }
                }

                // Load user's posts
                UserPosts.Clear();
                if (_postService != null && CurrentUser != null)
                {
                    var posts = await _postService.GetUserPostsAsync(CurrentUser.Id);
                    foreach (var post in posts)
                    {
                        UserPosts.Add(post);
                    }
                    PostsCount = posts.Count;
                }

                // Load followers/following count
                if (_userProfileService != null && CurrentUser != null)
                {
                    var followers = await _userProfileService.GetFollowersAsync(CurrentUser.Id);
                    var following = await _userProfileService.GetFollowingAsync(CurrentUser.Id);
                    FollowersCount = followers.Count;
                    FollowingCount = following.Count;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadProfileAsync();
            IsRefreshing = false;
        }

        private async Task ShowSettingsAsync()
        {
            var action = await Application.Current!.MainPage!.DisplayActionSheet(
                "الإعدادات",
                "إلغاء",
                null,
                "تغيير الجامعة",
                "إعدادات الإشعارات",
                "الوضع الليلي",
                "اللغة",
                "عن التطبيق"
            );

            switch (action)
            {
                case "تغيير الجامعة":
                    await Shell.Current.GoToAsync("SelectInstitutionPage");
                    break;
                case "اللغة":
                    await Shell.Current.GoToAsync("LanguageSelectionPage");
                    break;
                case "عن التطبيق":
                    await Application.Current.MainPage.DisplayAlert(
                        "عن التطبيق",
                        "منصة DEWIN التعليمية\nالإصدار 1.0.0\n\nمنصة تفاعلية للطلاب الجامعيين",
                        "موافق"
                    );
                    break;
            }
        }

        private async Task LogoutAsync()
        {
            var confirm = await Application.Current!.MainPage!.DisplayAlert(
                "تسجيل الخروج",
                "هل أنت متأكد من تسجيل الخروج؟",
                "نعم",
                "إلغاء"
            );

            if (confirm)
            {
                if (_supabaseService != null)
                {
                    await _supabaseService.SignOutAsync();
                }
                
                // Set MainPage to Login Screen
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    var loginPage = Application.Current!.Handler.MauiContext!.Services.GetRequiredService<LoginPage>();
                    Application.Current.MainPage = new NavigationPage(loginPage);
                });
            }
        }

        private async Task OpenPostAsync(Post post)
        {
            if (post == null) return;
            await Shell.Current.GoToAsync($"PostDetailsPage?postId={post.Id}");
        }
    }
}
