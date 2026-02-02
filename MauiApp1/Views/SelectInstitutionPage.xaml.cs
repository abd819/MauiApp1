namespace MauiApp1.Views;

public partial class SelectInstitutionPage : ContentPage
{
    public SelectInstitutionPage(ViewModels.SelectInstitutionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.SelectInstitutionViewModel viewModel)
        {
            viewModel.LoadInstitutionsCommand.Execute(null);
        }
    }
}
