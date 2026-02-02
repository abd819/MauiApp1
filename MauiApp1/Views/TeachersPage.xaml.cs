namespace MauiApp1.Views;

public partial class TeachersPage : ContentPage
{
    public TeachersPage(ViewModels.TeachersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.TeachersViewModel viewModel)
        {
            viewModel.LoadTeachersCommand.Execute(null);
        }
    }
}
