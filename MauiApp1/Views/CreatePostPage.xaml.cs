namespace MauiApp1.Views;

public partial class CreatePostPage : ContentPage
{
    public CreatePostPage(ViewModels.CreatePostViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
