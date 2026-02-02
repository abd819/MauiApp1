namespace MauiApp1.Views;

[QueryProperty(nameof(SubjectId), "subjectId")]
public partial class SubjectDetailsPage : ContentPage
{
    public string SubjectId { get; set; } = "";

    public SubjectDetailsPage(ViewModels.SubjectDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
