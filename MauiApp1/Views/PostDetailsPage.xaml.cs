namespace MauiApp1.Views;

[QueryProperty("PostId", "postId")]
public partial class PostDetailsPage : ContentPage
{
    public string PostId 
    { 
        get => (BindingContext as ViewModels.PostDetailsViewModel)?.PostId ?? string.Empty;
        set 
        {
            if (BindingContext is ViewModels.PostDetailsViewModel viewModel)
            {
                viewModel.PostId = value;
            }
        }
    }

    public PostDetailsPage(ViewModels.PostDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.PostDetailsViewModel viewModel && !string.IsNullOrEmpty(PostId))
        {
            viewModel.LoadPostCommand.Execute(PostId);
        }
    }
}
