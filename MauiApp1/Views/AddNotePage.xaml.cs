using Microsoft.Maui.Controls;
using MauiApp1.ViewModels;

namespace MauiApp1.Views
{
    [QueryProperty(nameof(SelectedNoteId), "id")]
    public partial class AddNotePage : ContentPage
    {
        private readonly AddNoteViewModel _viewModel;
        private string _selectedNoteId = string.Empty;

        public string SelectedNoteId
        {
            get => _selectedNoteId;
            set => _selectedNoteId = value;
        }

        public AddNotePage(AddNoteViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (!string.IsNullOrEmpty(_selectedNoteId))
            {
                Title = "Modifier la Note";
            }
        }
    }
}