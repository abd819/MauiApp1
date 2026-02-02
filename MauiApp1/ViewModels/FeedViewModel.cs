using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class FeedViewModel : BaseViewModel
    {
        private readonly IPostService? _postService;
        private readonly IReactionService? _reactionService;
        private readonly IBookmarkService? _bookmarkService;
        private readonly SupabaseService? _supabaseService;

        private ObservableCollection<Post> _posts = new();
        private string _selectedCategory = "";
        private bool _isRefreshing;
        private int _currentPage = 1;
        private bool _hasMorePosts = true;

        public ObservableCollection<Post> Posts
        {
            get => _posts;
            set
            {
                SetProperty(ref _posts, value);
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasData));
            }
        }

        public bool IsEmpty => !IsBusy && Posts.Count == 0;
        public bool HasData => Posts.Count > 0;

        public string SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public ICommand LoadPostsCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand LoadMoreCommand { get; }
        public ICommand FilterByCategoryCommand { get; }
        public ICommand OpenPostCommand { get; }
        public ICommand CreatePostCommand { get; }
        public ICommand ReactCommand { get; }
        public ICommand OpenNotificationsCommand { get; }
        public ICommand OpenSearchCommand { get; }

        public FeedViewModel(IPostService postService, IReactionService reactionService, IBookmarkService bookmarkService, SupabaseService supabaseService)
        {
            _postService = postService;
            _reactionService = reactionService;
            _bookmarkService = bookmarkService;
            _supabaseService = supabaseService;

            LoadPostsCommand = new Command(async () => await LoadPostsAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            LoadMoreCommand = new Command(async () => await LoadMoreAsync());
            FilterByCategoryCommand = new Command<string>(async (category) => await FilterByCategoryAsync(category));
            OpenPostCommand = new Command<Post>(async (post) => await OpenPostAsync(post));
            CreatePostCommand = new Command(async () => await CreatePostAsync());
            ReactCommand = new Command<Post>(async (post) => await ReactToPostAsync(post));
            OpenNotificationsCommand = new Command(async () => await Shell.Current.GoToAsync("NotificationsPage"));
            OpenSearchCommand = new Command(async () => await Shell.Current.GoToAsync("SearchPage"));
        }

        private async Task LoadPostsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                _currentPage = 1;
                _hasMorePosts = true;

                Posts.Clear();

                if (_postService != null)
                {
                    var result = await _postService.GetFeedAsync(
                        category: string.IsNullOrEmpty(SelectedCategory) ? null : SelectedCategory,
                        page: _currentPage);

                    if (result.Success)
                    {
                        foreach (var post in result.Data)
                        {
                            Posts.Add(post);
                        }
                        _hasMorePosts = result.Data.Count >= 20;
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
            await LoadPostsAsync();
            IsRefreshing = false;
        }

        private async Task LoadMoreAsync()
        {
            if (IsBusy || !_hasMorePosts) return;

            try
            {
                IsBusy = true;
                _currentPage++;

                if (_postService != null)
                {
                    var result = await _postService.GetFeedAsync(
                        category: string.IsNullOrEmpty(SelectedCategory) ? null : SelectedCategory,
                        page: _currentPage);

                    if (result.Success)
                    {
                        foreach (var post in result.Data)
                        {
                            Posts.Add(post);
                        }
                        _hasMorePosts = result.Data.Count >= 20;
                    }
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task FilterByCategoryAsync(string category)
        {
            SelectedCategory = category;
            await LoadPostsAsync();
        }

        private async Task OpenPostAsync(Post post)
        {
            if (post == null) return;
            await Shell.Current.GoToAsync($"PostDetailsPage?postId={post.Id}");
        }

        private async Task CreatePostAsync()
        {
            await Shell.Current.GoToAsync("CreatePostPage");
        }

        private async Task ReactToPostAsync(Post post)
        {
            if (post == null || _reactionService == null || _supabaseService == null) return;

            // Toggle like reaction
            var userIdStr = _supabaseService.UserId;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            {
                await Shell.Current.DisplayAlert("Information", "Veuillez vous connecter pour réagir.", "OK");
                return;
            }

            await _reactionService.ToggleReactionAsync(userId, ReactionTypes.Like, postId: post.Id);
            await LoadPostsAsync();
        }
    }
}
