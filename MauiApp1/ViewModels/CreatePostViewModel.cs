using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class CreatePostViewModel : BaseViewModel
    {
        private readonly IPostService? _postService;
        private readonly IFileUploadService? _fileUploadService;
        private readonly SupabaseService? _supabaseService;

        private string _postTitle = "";
        private string _postContent = "";
        private string _selectedPostType = "نقاش";
        private string _selectedCategory = "عام";
        private bool _isAnonymous;
        private string? _imagePath;

        public string PostTitle
        {
            get => _postTitle;
            set => SetProperty(ref _postTitle, value);
        }

        public string PostContent
        {
            get => _postContent;
            set => SetProperty(ref _postContent, value);
        }

        public string SelectedPostType
        {
            get => _selectedPostType;
            set => SetProperty(ref _selectedPostType, value);
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public bool IsAnonymous
        {
            get => _isAnonymous;
            set => SetProperty(ref _isAnonymous, value);
        }

        public string? ImagePath
        {
            get => _imagePath;
            set
            {
                SetProperty(ref _imagePath, value);
                OnPropertyChanged(nameof(HasImage));
            }
        }

        public bool HasImage => !string.IsNullOrEmpty(ImagePath);

        public ICommand PublishCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand AttachFileCommand { get; }
        public ICommand RemoveImageCommand { get; }

        public CreatePostViewModel(IPostService postService, IFileUploadService fileUploadService, SupabaseService supabaseService)
        {
            _postService = postService;
            _fileUploadService = fileUploadService;
            _supabaseService = supabaseService;

            PublishCommand = new Command(async () => await PublishAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            AddImageCommand = new Command(async () => await AddImageAsync());
            AttachFileCommand = new Command(async () => await AttachFileAsync());
            RemoveImageCommand = new Command(() => ImagePath = null);
        }

        private async Task PublishAsync()
        {
            if (string.IsNullOrWhiteSpace(PostTitle))
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", "الرجاء إدخال عنوان للمنشور", "موافق");
                return;
            }

            if (string.IsNullOrWhiteSpace(PostContent))
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", "الرجاء إدخال محتوى للمنشور", "موافق");
                return;
            }

            try
            {
                IsBusy = true;

                var userIdStr = _supabaseService?.UserId;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                {
                    await Application.Current!.MainPage!.DisplayAlert("خطأ", "يجب عليك تسجيل الدخول أولاً", "موافق");
                    return;
                }

                var post = new Post
                {
                    UserId = userId,
                    Title = PostTitle,
                    Content = PostContent,
                    PostType = MapPostType(SelectedPostType),
                    Category = MapCategory(SelectedCategory),
                    IsAnonymous = IsAnonymous,
                    ImageUrl = ImagePath,
                    IsApproved = true
                };

                if (_postService != null)
                {
                    var result = await _postService.CreatePostAsync(post);
                    if (result.Success)
                    {
                        await Application.Current!.MainPage!.DisplayAlert("نجاح", "تم نشر المنشور بنجاح", "موافق");
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        await Application.Current!.MainPage!.DisplayAlert("خطأ", result.Error, "موافق");
                    }
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("نجاح", "تم نشر المنشور بنجاح (Demo)", "موافق");
                    await Shell.Current.GoToAsync("..");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddImageAsync()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "اختر صورة"
                });

                if (result != null)
                {
                    ImagePath = result.FullPath;

                    // Upload image if service available
                    if (_fileUploadService != null)
                    {
                        using var stream = await result.OpenReadAsync();
                        var uploadResult = await _fileUploadService.UploadPostImageAsync(stream, result.FileName);
                        if (uploadResult.Success)
                        {
                            ImagePath = uploadResult.Url;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل اختيار الصورة: {ex.Message}", "موافق");
            }
        }

        private async Task AttachFileAsync()
        {
            await Application.Current!.MainPage!.DisplayAlert("قريباً", "ميزة إرفاق الملفات قادمة قريباً", "موافق");
        }

        private static string MapPostType(string displayType) => displayType switch
        {
            "تجربة" => "experience",
            "سؤال" => "question",
            "نقاش" => "discussion",
            "نصيحة" => "tip",
            "تقييم" => "review",
            _ => "discussion"
        };

        private static string MapCategory(string displayCategory) => displayCategory switch
        {
            "عام" => "general",
            "الأساتذة" => "teachers",
            "المواد" => "subjects",
            "الامتحانات" => "exams",
            "الحياة الجامعية" => "campus_life",
            _ => "general"
        };
    }
}
