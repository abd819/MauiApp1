using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class PostDetailsViewModel : BaseViewModel
    {
        private readonly IPostService? _postService;
        private readonly ICommentService? _commentService;
        private readonly IReactionService? _reactionService;
        private readonly SupabaseService? _supabaseService;

        private Post? _post;
        private ObservableCollection<Comment> _comments = new();
        private string _commentText = "";

        private string _postId = string.Empty;
        public string PostId
        {
            get => _postId;
            set
            {
                if (SetProperty(ref _postId, value) && !string.IsNullOrEmpty(value))
                {
                    _ = LoadPostAsync(value);
                }
            }
        }

        public Post? Post
        {
            get => _post;
            set => SetProperty(ref _post, value);
        }

        public ObservableCollection<Comment> Comments
        {
            get => _comments;
            set => SetProperty(ref _comments, value);
        }

        public string CommentText
        {
            get => _commentText;
            set => SetProperty(ref _commentText, value);
        }

        public ICommand LoadPostCommand { get; }
        public ICommand ReactCommand { get; }
        public ICommand SendCommentCommand { get; }
        public ICommand ReplyCommand { get; }

        public PostDetailsViewModel(IPostService postService, ICommentService commentService, IReactionService reactionService, SupabaseService supabaseService)
        {
            _postService = postService;
            _commentService = commentService;
            _reactionService = reactionService;
            _supabaseService = supabaseService;

            LoadPostCommand = new Command<string>(async (postId) => await LoadPostAsync(postId));
            ReactCommand = new Command<string>(async (type) => await ReactAsync(type));
            SendCommentCommand = new Command(async () => await SendCommentAsync());
            ReplyCommand = new Command<Comment>(async (comment) => await ReplyAsync(comment));
        }

        private async Task LoadPostAsync(string postIdStr)
        {
            if (!Guid.TryParse(postIdStr, out Guid postId)) return;

            try
            {
                IsBusy = true;

                if (_postService != null)
                {
                    var result = await _postService.GetPostByIdAsync(postId);
                    if (result.Success)
                    {
                        Post = result.Data;
                        await _postService.IncrementViewCountAsync(postId);
                    }

                    if (_commentService != null)
                    {
                        var commentsResult = await _commentService.GetCommentsAsync(postId);
                        if (commentsResult.Success)
                        {
                            Comments.Clear();
                            foreach (var comment in commentsResult.Data)
                            {
                                Comments.Add(comment);
                            }
                        }
                    }
                }
                else
                {
                    // Demo data
                    Post = new Post
                    {
                        Id = postId,
                        Title = "تجربتي مع مادة الخوارزميات",
                        Content = "السلام عليكم، أريد أن أشارككم تجربتي مع مادة الخوارزميات هذا الفصل. كانت مادة صعبة لكن مع المثابرة والتدريب المستمر تمكنت من الحصول على علامة جيدة. أنصحكم بالتركيز على حل التمارين والامتحانات السابقة.",
                        PostType = "experience",
                        Category = "subjects",
                        CreatedAt = DateTime.UtcNow.AddHours(-2),
                        CommentsCount = 3,
                        ReactionsCount = 42,
                        ViewCount = 230
                    };

                    Comments.Clear();
                    Comments.Add(new Comment
                    {
                        Id = Guid.NewGuid(),
                        Content = "شكراً على المشاركة! هل يمكنك إخبارنا عن أفضل مصادر للمراجعة؟",
                        CreatedAt = DateTime.UtcNow.AddHours(-1)
                    });
                    Comments.Add(new Comment
                    {
                        Id = Guid.NewGuid(),
                        Content = "أوافقك الرأي، حل الامتحانات السابقة مهم جداً",
                        CreatedAt = DateTime.UtcNow.AddMinutes(-30)
                    });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ReactAsync(string reactionType)
        {
            if (Post == null) return;

            if (_reactionService != null && _supabaseService != null)
            {
                var userIdStr = _supabaseService.UserId;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                {
                    await Application.Current!.MainPage!.DisplayAlert("Information", "Veuillez vous connecter pour réagir.", "OK");
                    return;
                }

                await _reactionService.ToggleReactionAsync(userId, reactionType, postId: Post.Id);
                // Reload to update counts
                await LoadPostAsync(Post.Id.ToString());
            }
            else
            {
                await Application.Current!.MainPage!.DisplayAlert("تم", $"تم التفاعل: {reactionType}", "موافق");
            }
        }

        private async Task SendCommentAsync()
        {
            if (string.IsNullOrWhiteSpace(CommentText) || Post == null) return;

            try
            {
                IsBusy = true;

                if (_commentService != null && _supabaseService != null)
                {
                    var userIdStr = _supabaseService.UserId;
                    if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                    {
                        await Application.Current!.MainPage!.DisplayAlert("خطأ", "يجب عليك تسجيل الدخول أولاً", "موافق");
                        return;
                    }

                    var comment = new Comment
                    {
                        PostId = Post.Id,
                        UserId = userId,
                        Content = CommentText
                    };

                    var result = await _commentService.CreateCommentAsync(comment);
                    if (result.Success)
                    {
                        CommentText = "";
                        await LoadPostAsync(Post.Id.ToString());
                    }
                }
                else
                {
                    Comments.Add(new Comment
                    {
                        Id = Guid.NewGuid(),
                        Content = CommentText,
                        CreatedAt = DateTime.UtcNow
                    });
                    CommentText = "";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ReplyAsync(Comment comment)
        {
            var reply = await Application.Current!.MainPage!.DisplayPromptAsync(
                "رد",
                $"الرد على: {comment.Content}",
                "إرسال",
                "إلغاء",
                "اكتب ردك...");

            if (!string.IsNullOrWhiteSpace(reply) && _commentService != null && Post != null)
            {
                var replyComment = new Comment
                {
                    PostId = Post.Id,
                    ParentCommentId = comment.Id,
                    Content = reply
                };

                var result = await _commentService.CreateCommentAsync(replyComment);
                if (result.Success)
                {
                    await LoadPostAsync(Post.Id.ToString());
                }
            }
        }
    }
}
