namespace MauiApp1.Views;

public partial class FeedPage : ContentPage
{
    public FeedPage(ViewModels.FeedViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.FeedViewModel viewModel)
        {
            viewModel.LoadPostsCommand.Execute(null);
        }
    }
}
