using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class SelectInstitutionViewModel : BaseViewModel
    {
        private readonly IInstitutionService? _institutionService;
        private readonly IUserProfileService? _userProfileService;

        private ObservableCollection<Institution> _institutions = new();
        private ObservableCollection<Institution> _filteredInstitutions = new();
        private string _searchText = "";
        private Institution? _selectedInstitution;
        private bool _isSaving;

        public ObservableCollection<Institution> Institutions
        {
            get => _institutions;
            set => SetProperty(ref _institutions, value);
        }

        public ObservableCollection<Institution> FilteredInstitutions
        {
            get => _filteredInstitutions;
            set => SetProperty(ref _filteredInstitutions, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                FilterInstitutions();
            }
        }

        public Institution? SelectedInstitution
        {
            get => _selectedInstitution;
            set
            {
                SetProperty(ref _selectedInstitution, value);
                OnPropertyChanged(nameof(CanContinue));
            }
        }

        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        public bool CanContinue => SelectedInstitution != null;

        public ICommand LoadInstitutionsCommand { get; }
        public ICommand SelectInstitutionCommand { get; }
        public ICommand ContinueCommand { get; }
        public ICommand SkipCommand { get; }
        public ICommand BackCommand { get; }

        public SelectInstitutionViewModel()
        {
            _institutionService = Application.Current?.Handler?.MauiContext?.Services.GetService<IInstitutionService>();
            _userProfileService = Application.Current?.Handler?.MauiContext?.Services.GetService<IUserProfileService>();

            LoadInstitutionsCommand = new Command(async () => await LoadInstitutionsAsync());
            SelectInstitutionCommand = new Command<Institution>((i) => SelectInstitution(i));
            ContinueCommand = new Command(async () => await ContinueAsync());
            SkipCommand = new Command(async () => await SkipAsync());
            BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task LoadInstitutionsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                // Demo data - Mauritanian Universities
                Institutions.Clear();
                var universities = new List<Institution>
                {
                    new() { Id = Guid.NewGuid(), Name = "جامعة نواكشوط العصرية", ShortName = "UNA", City = "نواكشوط", Type = "university", StudentCount = 25000 },
                    new() { Id = Guid.NewGuid(), Name = "جامعة نواكشوط - كلية العلوم والتقنية", ShortName = "FST", City = "نواكشوط", Type = "university", StudentCount = 8000 },
                    new() { Id = Guid.NewGuid(), Name = "جامعة نواكشوط - كلية الآداب والعلوم الإنسانية", ShortName = "FLSH", City = "نواكشوط", Type = "university", StudentCount = 12000 },
                    new() { Id = Guid.NewGuid(), Name = "جامعة نواكشوط - كلية العلوم القانونية والاقتصادية", ShortName = "FSJE", City = "نواكشوط", Type = "university", StudentCount = 15000 },
                    new() { Id = Guid.NewGuid(), Name = "جامعة العلوم الإسلامية بلعيون", ShortName = "UISA", City = "لعيون", Type = "university", StudentCount = 5000 },
                    new() { Id = Guid.NewGuid(), Name = "المعهد العالي للدراسات والبحوث الإسلامية", ShortName = "ISERI", City = "نواكشوط", Type = "institute", StudentCount = 3000 },
                    new() { Id = Guid.NewGuid(), Name = "المدرسة العليا متعددة التقنيات", ShortName = "ESP", City = "نواكشوط", Type = "grande_ecole", StudentCount = 2500 },
                    new() { Id = Guid.NewGuid(), Name = "المدرسة الوطنية للإدارة والصحافة والقضاء", ShortName = "ENAJM", City = "نواكشوط", Type = "grande_ecole", StudentCount = 1500 },
                    new() { Id = Guid.NewGuid(), Name = "المعهد العالي للمحاسبة وإدارة المؤسسات", ShortName = "ISCAE", City = "نواكشوط", Type = "institute", StudentCount = 2000 },
                    new() { Id = Guid.NewGuid(), Name = "المعهد العالي للتعليم التكنولوجي", ShortName = "ISET", City = "روصو", Type = "institute", StudentCount = 1800 },
                    new() { Id = Guid.NewGuid(), Name = "كلية الطب بنواكشوط", ShortName = "FM", City = "نواكشوط", Type = "university", StudentCount = 1200 },
                    new() { Id = Guid.NewGuid(), Name = "المدرسة الوطنية العليا للمعادن", ShortName = "ENSM", City = "أكجوجت", Type = "grande_ecole", StudentCount = 800 },
                    new() { Id = Guid.NewGuid(), Name = "المعهد العالي المهني للتعدين", ShortName = "ISPM", City = "ازويرات", Type = "institute", StudentCount = 600 }
                };

                foreach (var uni in universities)
                {
                    Institutions.Add(uni);
                }

                FilteredInstitutions = new ObservableCollection<Institution>(Institutions);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void FilterInstitutions()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredInstitutions = new ObservableCollection<Institution>(Institutions);
            }
            else
            {
                var filtered = Institutions.Where(i =>
                    i.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    i.ShortName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
                    i.City?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true
                ).ToList();

                FilteredInstitutions = new ObservableCollection<Institution>(filtered);
            }
        }

        private void SelectInstitution(Institution institution)
        {
            // Deselect previous
            if (SelectedInstitution != null)
            {
                SelectedInstitution.IsSelected = false;
            }

            // Select new
            institution.IsSelected = true;
            SelectedInstitution = institution;

            // Refresh list to update UI
            FilterInstitutions();
        }

        private async Task ContinueAsync()
        {
            if (SelectedInstitution == null) return;

            try
            {
                IsSaving = true;

                // Save selection (in real app, save to user profile)
                await Task.Delay(300);

                await Application.Current!.MainPage!.DisplayAlert(
                    "تم الاختيار",
                    $"تم اختيار: {SelectedInstitution.Name}",
                    "موافق"
                );

                await Shell.Current.GoToAsync("//MainTabs");
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", ex.Message, "موافق");
            }
            finally
            {
                IsSaving = false;
            }
        }

        private async Task SkipAsync()
        {
            var confirm = await Application.Current!.MainPage!.DisplayAlert(
                "تخطي",
                "يمكنك اختيار الجامعة لاحقاً من الإعدادات. هل تريد المتابعة؟",
                "نعم",
                "إلغاء"
            );

            if (confirm)
            {
                await Shell.Current.GoToAsync("//MainTabs");
            }
        }
    }
}
