namespace MauiApp1.Views;

public partial class UploadResourcePage : ContentPage
{
    public UploadResourcePage(ViewModels.UploadResourceViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
