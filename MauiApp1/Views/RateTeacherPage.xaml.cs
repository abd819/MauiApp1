namespace MauiApp1.Views;

[QueryProperty(nameof(TeacherId), "teacherId")]
[QueryProperty(nameof(TeacherName), "teacherName")]
public partial class RateTeacherPage : ContentPage
{
    public string TeacherId { get; set; } = "";
    public string TeacherName { get; set; } = "";

    public RateTeacherPage(ViewModels.RateTeacherViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ViewModels.RateTeacherViewModel viewModel)
        {
            viewModel.TeacherId = TeacherId;
            viewModel.TeacherName = Uri.UnescapeDataString(TeacherName);
        }
    }
}
