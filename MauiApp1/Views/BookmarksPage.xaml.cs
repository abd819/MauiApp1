namespace MauiApp1.Views;

public partial class BookmarksPage : ContentPage
{
    public BookmarksPage(ViewModels.BookmarksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.BookmarksViewModel viewModel)
        {
            viewModel.LoadBookmarksCommand.Execute(null);
        }
    }
}
