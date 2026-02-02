namespace MauiApp1.Views;

public partial class SubjectsPage : ContentPage
{
    public SubjectsPage(ViewModels.SubjectsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.SubjectsViewModel viewModel)
        {
            viewModel.LoadSubjectsCommand.Execute(null);
        }
    }
}
