using MauiApp1.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1.Views
{
    public partial class EditNotePage : ContentPage
    {
        public EditNotePage(EditNoteViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
