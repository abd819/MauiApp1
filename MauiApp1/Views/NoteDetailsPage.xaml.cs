using MauiApp1.ViewModels;

namespace MauiApp1.Views
{
    public partial class NoteDetailsPage : ContentPage
    {
        public NoteDetailsPage(NoteDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
