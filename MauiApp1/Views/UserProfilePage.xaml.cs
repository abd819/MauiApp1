namespace MauiApp1.Views;

[QueryProperty(nameof(UserId), "userId")]
public partial class UserProfilePage : ContentPage
{
    public string UserId { get; set; } = "";

    public UserProfilePage()
    {
        InitializeComponent();
    }
}
