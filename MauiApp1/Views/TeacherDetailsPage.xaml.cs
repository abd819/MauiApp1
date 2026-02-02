namespace MauiApp1.Views;

[QueryProperty(nameof(TeacherId), "teacherId")]
public partial class TeacherDetailsPage : ContentPage
{
    public string TeacherId { get; set; } = "";

    public TeacherDetailsPage(ViewModels.TeacherDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.TeacherDetailsViewModel viewModel && !string.IsNullOrEmpty(TeacherId))
        {
            viewModel.LoadTeacherCommand.Execute(TeacherId);
        }
    }
}
