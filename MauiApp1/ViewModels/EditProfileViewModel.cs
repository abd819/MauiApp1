using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class EditProfileViewModel : BaseViewModel
    {
        private readonly IUserProfileService? _userProfileService;
        private readonly IFileUploadService? _fileUploadService;
        private readonly SupabaseService? _supabaseService;

        private string _fullName = "";
        private string _bio = "";
        private string _avatarUrl = "";
        private string? _selectedYear;
        private bool _isSaving;

        public string FullName
        {
            get => _fullName;
            set
            {
                SetProperty(ref _fullName, value);
                OnPropertyChanged(nameof(CanSave));
            }
        }

        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
        }

        public string AvatarUrl
        {
            get => _avatarUrl;
            set => SetProperty(ref _avatarUrl, value);
        }

        public string? SelectedYear
        {
            get => _selectedYear;
            set => SetProperty(ref _selectedYear, value);
        }

        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        public bool CanSave => !string.IsNullOrWhiteSpace(FullName);

        public List<string> AcademicYears { get; } = new()
        {
            "السنة الأولى",
            "السنة الثانية",
            "السنة الثالثة",
            "السنة الرابعة",
            "السنة الخامسة",
            "ماستر 1",
            "ماستر 2",
            "دكتوراه",
            "خريج"
        };

        public ICommand LoadProfileCommand { get; }
        public ICommand ChangeAvatarCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public EditProfileViewModel(IUserProfileService userProfileService, IFileUploadService fileUploadService, SupabaseService supabaseService)
        {
            _userProfileService = userProfileService;
            _fileUploadService = fileUploadService;
            _supabaseService = supabaseService;

            LoadProfileCommand = new Command(async () => await LoadProfileAsync());
            ChangeAvatarCommand = new Command(async () => await ChangeAvatarAsync());
            SaveCommand = new Command(async () => await SaveAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task LoadProfileAsync()
        {
            if (_userProfileService == null || _supabaseService == null) return;

            try
            {
                IsBusy = true;

                var userIdStr = _supabaseService.UserId;
                if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var userId))
                {
                    var result = await _userProfileService.GetProfileAsync(userId);
                    if (result.Success && result.Data != null)
                    {
                        var profile = result.Data;
                        FullName = profile.FullName;
                        Bio = profile.Bio ?? "";
                        AvatarUrl = profile.AvatarUrl ?? "default_avatar.png";
                        SelectedYear = MapYearToDisplay(profile.YearOfStudy);
                    }
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SaveAsync()
        {
            if (!CanSave || _userProfileService == null || _supabaseService == null) return;

            try
            {
                IsSaving = true;

                var userIdStr = _supabaseService.UserId;
                if (!string.IsNullOrEmpty(userIdStr) && Guid.TryParse(userIdStr, out var userId))
                {
                    var result = await _userProfileService.GetProfileAsync(userId);
                    if (result.Success && result.Data != null)
                    {
                        var profile = result.Data;
                        profile.FullName = FullName;
                        profile.Bio = Bio;
                        profile.AvatarUrl = AvatarUrl;
                        profile.YearOfStudy = MapDisplayToYear(SelectedYear);

                        var updateResult = await _userProfileService.UpdateProfileAsync(profile);
                        if (updateResult.Success)
                        {
                            await Application.Current!.MainPage!.DisplayAlert("نجاح", "تم حفظ التغييرات بنجاح!", "موافق");
                            await Shell.Current.GoToAsync("..");
                        }
                        else
                        {
                            await Application.Current!.MainPage!.DisplayAlert("خطأ", updateResult.Error, "موافق");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل حفظ التغييرات: {ex.Message}", "موافق");
            }
            finally
            {
                IsSaving = false;
            }
        }

        private string? MapYearToDisplay(int? year) => year switch
        {
            1 => "السنة الأولى",
            2 => "السنة الثانية",
            3 => "السنة الثالثة",
            4 => "السنة الرابعة",
            5 => "السنة الخامسة",
            6 => "ماستر 1",
            7 => "ماستر 2",
            8 => "دكتوراه",
            9 => "خريج",
            _ => null
        };

        private int? MapDisplayToYear(string? display) => display switch
        {
            "السنة الأولى" => 1,
            "السنة الثانية" => 2,
            "السنة الثالثة" => 3,
            "السنة الرابعة" => 4,
            "السنة الخامسة" => 5,
            "ماستر 1" => 6,
            "ماستر 2" => 7,
            "دكتوراه" => 8,
            "خريج" => 9,
            _ => null
        };

        private async Task ChangeAvatarAsync()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "اختر صورة الملف الشخصي",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null && _fileUploadService != null)
                {
                    using (var stream = await result.OpenReadAsync())
                    {
                        var uploadResult = await _fileUploadService.UploadAvatarAsync(stream, result.FileName);
                        if (uploadResult.Success)
                        {
                            AvatarUrl = uploadResult.Url;
                            await Application.Current!.MainPage!.DisplayAlert("نجاح", "تم تحديث الصورة بنجاح.", "موافق");
                        }
                        else
                        {
                            await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل رفع الصورة: {uploadResult.Error}", "موافق");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل اختيار الصورة: {ex.Message}", "موافق");
            }
        }
    }
}
