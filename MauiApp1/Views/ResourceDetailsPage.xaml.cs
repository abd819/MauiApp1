namespace MauiApp1.Views;

[QueryProperty(nameof(ResourceId), "resourceId")]
public partial class ResourceDetailsPage : ContentPage
{
    public string ResourceId { get; set; } = "";

    public ResourceDetailsPage(ViewModels.ResourcesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
