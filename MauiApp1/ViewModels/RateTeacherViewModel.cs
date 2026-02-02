using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class RateTeacherViewModel : BaseViewModel
    {
        private readonly ITeacherService? _teacherService;
        private readonly SupabaseService? _supabaseService;

        private string _teacherId = "";
        private string _teacherName = "";
        private int _overallRating = 0;
        private double _teachingQuality = 0;
        private double _accessibilityRating = 0;
        private double _gradingRating = 0;
        private string _subjectName = "";
        private string _reviewText = "";
        private bool _isAnonymous = true;

        public string TeacherId
        {
            get => _teacherId;
            set => SetProperty(ref _teacherId, value);
        }

        public string TeacherName
        {
            get => _teacherName;
            set => SetProperty(ref _teacherName, value);
        }

        public int OverallRating
        {
            get => _overallRating;
            set
            {
                SetProperty(ref _overallRating, value);
                OnPropertyChanged(nameof(Star1Opacity));
                OnPropertyChanged(nameof(Star2Opacity));
                OnPropertyChanged(nameof(Star3Opacity));
                OnPropertyChanged(nameof(Star4Opacity));
                OnPropertyChanged(nameof(Star5Opacity));
                OnPropertyChanged(nameof(RatingText));
            }
        }

        public double TeachingQuality
        {
            get => _teachingQuality;
            set => SetProperty(ref _teachingQuality, Math.Round(value, 1));
        }

        public double AccessibilityRating
        {
            get => _accessibilityRating;
            set => SetProperty(ref _accessibilityRating, Math.Round(value, 1));
        }

        public double GradingRating
        {
            get => _gradingRating;
            set => SetProperty(ref _gradingRating, Math.Round(value, 1));
        }

        public string SubjectName
        {
            get => _subjectName;
            set => SetProperty(ref _subjectName, value);
        }

        public string ReviewText
        {
            get => _reviewText;
            set => SetProperty(ref _reviewText, value);
        }

        public bool IsAnonymous
        {
            get => _isAnonymous;
            set => SetProperty(ref _isAnonymous, value);
        }

        // Star opacities
        public double Star1Opacity => OverallRating >= 1 ? 1.0 : 0.3;
        public double Star2Opacity => OverallRating >= 2 ? 1.0 : 0.3;
        public double Star3Opacity => OverallRating >= 3 ? 1.0 : 0.3;
        public double Star4Opacity => OverallRating >= 4 ? 1.0 : 0.3;
        public double Star5Opacity => OverallRating >= 5 ? 1.0 : 0.3;

        public string RatingText => OverallRating switch
        {
            1 => "سيء",
            2 => "مقبول",
            3 => "جيد",
            4 => "جيد جداً",
            5 => "ممتاز",
            _ => "اضغط على النجوم للتقييم"
        };

        public ICommand SetRatingCommand { get; }
        public ICommand SubmitCommand { get; }
        public ICommand CancelCommand { get; }

        public RateTeacherViewModel(ITeacherService teacherService, SupabaseService supabaseService)
        {
            _teacherService = teacherService;
            _supabaseService = supabaseService;

            SetRatingCommand = new Command<string>((rating) => SetRating(rating));
            SubmitCommand = new Command(async () => await SubmitAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private void SetRating(string ratingStr)
        {
            if (int.TryParse(ratingStr, out int rating))
            {
                OverallRating = rating;
            }
        }

        private async Task SubmitAsync()
        {
            if (OverallRating == 0)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", "الرجاء اختيار تقييم عام", "موافق");
                return;
            }

            try
            {
                IsBusy = true;

                if (_teacherService != null && _supabaseService != null && Guid.TryParse(TeacherId, out Guid teacherGuid))
                {
                    var userIdStr = _supabaseService.UserId;
                    if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                    {
                        await Application.Current!.MainPage!.DisplayAlert("خطأ", "يجب عليك تسجيل الدخول أولاً", "موافق");
                        return;
                    }

                    var rating = new TeacherRating
                    {
                        TeacherId = teacherGuid,
                        UserId = userId,
                        OverallRating = OverallRating,
                        TeachingQuality = TeachingQuality > 0 ? (int)TeachingQuality : null,
                        Accessibility = AccessibilityRating > 0 ? (int)AccessibilityRating : null,
                        GradingFairness = GradingRating > 0 ? (int)GradingRating : null,
                        SubjectName = SubjectName,
                        Review = ReviewText,
                        IsAnonymous = IsAnonymous,
                        CreatedAt = DateTime.UtcNow
                    };

                    var result = await _teacherService.AddOrUpdateRatingAsync(rating);
                    if (result.Success)
                    {
                        await Application.Current!.MainPage!.DisplayAlert("شكراً", "تم إرسال تقييمك بنجاح!", "موافق");
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        await Application.Current!.MainPage!.DisplayAlert("خطأ", result.Error, "موافق");
                    }
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("خطأ", "فشل المحاولة. يرجى التأكد من اختيار أستاذ.", "موافق");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
