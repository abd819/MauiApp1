namespace MauiApp1.Views;

public partial class ResourcesPage : ContentPage
{
    public ResourcesPage(ViewModels.ResourcesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.ResourcesViewModel viewModel)
        {
            viewModel.LoadResourcesCommand.Execute(null);
        }
    }
}
