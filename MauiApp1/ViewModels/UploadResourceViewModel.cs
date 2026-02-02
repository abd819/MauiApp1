using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class UploadResourceViewModel : BaseViewModel
    {
        private readonly IResourceService? _resourceService;
        private readonly IFileUploadService? _fileUploadService;
        private readonly SupabaseService? _supabaseService;

        private string? _filePath;
        private string _fileName = "";
        private string _fileSize = "";
        private string _fileIcon = "📄";
        private string _resourceType = "lesson";
        private string _resourceTitle = "";
        private string _description = "";
        private string? _selectedSubject;
        private string? _academicYear;
        private string? _semester;
        private bool _isUploading;
        private double _uploadProgress;

        public string? FilePath
        {
            get => _filePath;
            set
            {
                SetProperty(ref _filePath, value);
                OnPropertyChanged(nameof(HasFile));
                OnPropertyChanged(nameof(HasNoFile));
                OnPropertyChanged(nameof(CanUpload));
            }
        }

        public string FileName
        {
            get => _fileName;
            set => SetProperty(ref _fileName, value);
        }

        public string FileSize
        {
            get => _fileSize;
            set => SetProperty(ref _fileSize, value);
        }

        public string FileIcon
        {
            get => _fileIcon;
            set => SetProperty(ref _fileIcon, value);
        }

        public string ResourceType
        {
            get => _resourceType;
            set
            {
                SetProperty(ref _resourceType, value);
                OnPropertyChanged(nameof(LessonButtonColor));
                OnPropertyChanged(nameof(ExamButtonColor));
                OnPropertyChanged(nameof(SummaryButtonColor));
                OnPropertyChanged(nameof(ExerciseButtonColor));
                OnPropertyChanged(nameof(ProjectButtonColor));
            }
        }

        public string ResourceTitle
        {
            get => _resourceTitle;
            set
            {
                SetProperty(ref _resourceTitle, value);
                OnPropertyChanged(nameof(CanUpload));
            }
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string? SelectedSubject
        {
            get => _selectedSubject;
            set => SetProperty(ref _selectedSubject, value);
        }

        public string? AcademicYear
        {
            get => _academicYear;
            set => SetProperty(ref _academicYear, value);
        }

        public string? Semester
        {
            get => _semester;
            set => SetProperty(ref _semester, value);
        }

        public bool IsUploading
        {
            get => _isUploading;
            set => SetProperty(ref _isUploading, value);
        }

        public double UploadProgress
        {
            get => _uploadProgress;
            set => SetProperty(ref _uploadProgress, value);
        }

        public bool HasFile => !string.IsNullOrEmpty(FilePath);
        public bool HasNoFile => string.IsNullOrEmpty(FilePath);
        public bool CanUpload => HasFile && !string.IsNullOrWhiteSpace(ResourceTitle);

        // Button colors based on selection
        public Color LessonButtonColor => ResourceType == "lesson" ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#333333");
        public Color ExamButtonColor => ResourceType == "exam" ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#333333");
        public Color SummaryButtonColor => ResourceType == "summary" ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#333333");
        public Color ExerciseButtonColor => ResourceType == "exercise" ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#333333");
        public Color ProjectButtonColor => ResourceType == "project" ? Color.FromArgb("#6C5CE7") : Color.FromArgb("#333333");

        public ICommand SelectFileCommand { get; }
        public ICommand ClearFileCommand { get; }
        public ICommand SetTypeCommand { get; }
        public ICommand UploadCommand { get; }
        public ICommand CancelCommand { get; }

        public UploadResourceViewModel(IResourceService resourceService, IFileUploadService fileUploadService, SupabaseService supabaseService)
        {
            _resourceService = resourceService;
            _fileUploadService = fileUploadService;
            _supabaseService = supabaseService;

            SelectFileCommand = new Command(async () => await SelectFileAsync());
            ClearFileCommand = new Command(ClearFile);
            SetTypeCommand = new Command<string>((type) => ResourceType = type);
            UploadCommand = new Command(async () => await UploadAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task SelectFileAsync()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "اختر ملفاً للرفع",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                        { DevicePlatform.Android, new[] { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/vnd.ms-powerpoint", "application/vnd.openxmlformats-officedocument.presentationml.presentation", "image/*" } },
                        { DevicePlatform.iOS, new[] { "public.pdf", "public.doc", "public.image" } },
                        { DevicePlatform.WinUI, new[] { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".jpg", ".png" } }
                    })
                });

                if (result != null)
                {
                    FilePath = result.FullPath;
                    FileName = result.FileName;

                    var fileInfo = new FileInfo(result.FullPath);
                    FileSize = FormatFileSize(fileInfo.Length);
                    FileIcon = GetFileIcon(result.FileName);
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل اختيار الملف: {ex.Message}", "موافق");
            }
        }

        private void ClearFile()
        {
            FilePath = null;
            FileName = "";
            FileSize = "";
            FileIcon = "📄";
        }

        private async Task UploadAsync()
        {
            if (!CanUpload || string.IsNullOrEmpty(FilePath)) return;

            try
            {
                IsUploading = true;
                UploadProgress = 0;

                var userIdStr = _supabaseService?.UserId;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                {
                    await Application.Current!.MainPage!.DisplayAlert("خطأ", "يجب عليك تسجيل الدخول أولاً", "موافق");
                    return;
                }

                if (_fileUploadService == null || _resourceService == null)
                {
                    await Application.Current!.MainPage!.DisplayAlert("خطأ", "خدمة الرفع غير متوفرة", "موافق");
                    return;
                }

                // 1. Upload file to storage
                string remoteUrl = "";
                var fileInfo = new FileInfo(FilePath);
                using (var stream = File.OpenRead(FilePath))
                {
                    var uploadResult = await _fileUploadService.UploadResourceAsync(
                        stream, 
                        FileName, 
                        GetMimeType(FileName), 
                        fileInfo.Length);
                        
                    if (!uploadResult.Success)
                    {
                        await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل رفع الملف: {uploadResult.Error}", "موافق");
                        return;
                    }
                    remoteUrl = uploadResult.Url ?? "";
                }

                // 2. Save resource record in DB
                var resource = new EducationalResource
                {
                    UserId = userId,
                    Title = ResourceTitle,
                    Description = Description,
                    ResourceType = ResourceType,
                    FilePath = remoteUrl,
                    FileName = FileName,
                    FileSize = fileInfo.Length,
                    FileType = Path.GetExtension(FileName).TrimStart('.').ToLower(),
                    AcademicYear = AcademicYear,
                    Semester = Semester,
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _resourceService.CreateResourceAsync(resource);
                if (result.Success)
                {
                    await Application.Current!.MainPage!.DisplayAlert("نجاح", "تم رفع الملف بنجاح!", "موافق");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("خطأ", result.Error, "موافق");
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", $"حدث خطأ أثناء الرفع: {ex.Message}", "موافق");
            }
            finally
            {
                IsUploading = false;
            }
        }

        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double size = bytes;
            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }
            return $"{size:0.##} {sizes[order]}";
        }

        private static string GetFileIcon(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return ext switch
            {
                ".pdf" => "📕",
                ".doc" or ".docx" => "📘",
                ".ppt" or ".pptx" => "📙",
                ".xls" or ".xlsx" => "📗",
                ".jpg" or ".jpeg" or ".png" => "🖼️",
                _ => "📄"
            };
        }

        private static string GetMimeType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                ".7z" => "application/x-7z-compressed",
                _ => "application/octet-stream"
            };
        }
    }
}
