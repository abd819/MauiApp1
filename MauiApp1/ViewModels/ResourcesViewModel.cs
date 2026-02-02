using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.ViewModels
{
    public class ResourcesViewModel : BaseViewModel
    {
        private readonly IResourceService? _resourceService;
        private readonly IFileUploadService? _fileUploadService;

        private ObservableCollection<EducationalResource> _resources = new();
        private string _searchQuery = "";
        private string _selectedType = "";
        private bool _isRefreshing;

        public ObservableCollection<EducationalResource> Resources
        {
            get => _resources;
            set
            {
                SetProperty(ref _resources, value);
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasData));
            }
        }

        public bool IsEmpty => !IsBusy && Resources.Count == 0;
        public bool HasData => Resources.Count > 0;

        public string SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public string SelectedType
        {
            get => _selectedType;
            set => SetProperty(ref _selectedType, value);
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public ICommand LoadResourcesCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand FilterByTypeCommand { get; }
        public ICommand OpenResourceCommand { get; }
        public ICommand DownloadResourceCommand { get; }
        public ICommand UploadResourceCommand { get; }

        public ResourcesViewModel()
        {
            _resourceService = Application.Current?.Handler?.MauiContext?.Services.GetService<IResourceService>();
            _fileUploadService = Application.Current?.Handler?.MauiContext?.Services.GetService<IFileUploadService>();

            LoadResourcesCommand = new Command(async () => await LoadResourcesAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            SearchCommand = new Command(async () => await LoadResourcesAsync());
            FilterByTypeCommand = new Command<string>(async (type) => await FilterByTypeAsync(type));
            OpenResourceCommand = new Command<EducationalResource>(async (resource) => await OpenResourceAsync(resource));
            DownloadResourceCommand = new Command<EducationalResource>(async (resource) => await DownloadResourceAsync(resource));
            UploadResourceCommand = new Command(async () => await UploadResourceAsync());
        }

        private async Task LoadResourcesAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                Resources.Clear();

                if (_resourceService != null)
                {
                    var result = await _resourceService.GetResourcesAsync(
                        resourceType: string.IsNullOrEmpty(SelectedType) ? null : SelectedType,
                        searchQuery: string.IsNullOrEmpty(SearchQuery) ? null : SearchQuery);

                    if (result.Success)
                    {
                        foreach (var resource in result.Data)
                        {
                            Resources.Add(resource);
                        }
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
            await LoadResourcesAsync();
            IsRefreshing = false;
        }

        private async Task FilterByTypeAsync(string type)
        {
            SelectedType = type;
            await LoadResourcesAsync();
        }

        private async Task OpenResourceAsync(EducationalResource resource)
        {
            if (resource == null) return;
            await Shell.Current.GoToAsync($"ResourceDetailsPage?resourceId={resource.Id}");
        }

        private async Task DownloadResourceAsync(EducationalResource resource)
        {
            if (resource == null) return;

            try
            {
                // Increment download count
                if (_resourceService != null)
                {
                    await _resourceService.IncrementDownloadCountAsync(resource.Id);
                }

                // Open file URL
                if (!string.IsNullOrEmpty(resource.FilePath))
                {
                    await Launcher.OpenAsync(new Uri(resource.FilePath));
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("تحميل", "جاري تحميل الملف...", "موافق");
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("خطأ", $"فشل تحميل الملف: {ex.Message}", "موافق");
            }
        }

        private async Task UploadResourceAsync()
        {
            await Shell.Current.GoToAsync("UploadResourcePage");
        }
    }
}
