namespace MauiApp1.Views;

public partial class NotificationsPage : ContentPage
{
    public NotificationsPage(ViewModels.NotificationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.NotificationsViewModel viewModel)
        {
            viewModel.LoadNotificationsCommand.Execute(null);
        }
    }
}
