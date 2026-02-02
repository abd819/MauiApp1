namespace MauiApp1.Views;

public partial class EditProfilePage : ContentPage
{
    public EditProfilePage(ViewModels.EditProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.EditProfileViewModel viewModel)
        {
            viewModel.LoadProfileCommand.Execute(null);
        }
    }
}
