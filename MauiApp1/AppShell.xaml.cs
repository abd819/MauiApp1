using Microsoft.Maui.Controls;
using MauiApp1.Services;
using MauiApp1.Views;

namespace MauiApp1
{
    public partial class AppShell : Shell
    {
        private readonly SupabaseService _supabase;

        public AppShell(SupabaseService supabase)
        {
            _supabase = supabase;
            InitializeComponent();

            // Register all routes used by Shell navigation
            RegisterRoutes();
        }

        private void RegisterRoutes()
        {
            // Auth pages
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));

            // Post pages
            Routing.RegisterRoute(nameof(CreatePostPage), typeof(CreatePostPage));
            Routing.RegisterRoute(nameof(PostDetailsPage), typeof(PostDetailsPage));

            // Teacher pages
            Routing.RegisterRoute(nameof(TeacherDetailsPage), typeof(TeacherDetailsPage));
            Routing.RegisterRoute(nameof(RateTeacherPage), typeof(RateTeacherPage));

            // Subject pages
            Routing.RegisterRoute(nameof(SubjectDetailsPage), typeof(SubjectDetailsPage));

            // Resource pages
            Routing.RegisterRoute(nameof(UploadResourcePage), typeof(UploadResourcePage));
            Routing.RegisterRoute(nameof(ResourceDetailsPage), typeof(ResourceDetailsPage));

            // Profile & User pages
            Routing.RegisterRoute(nameof(NotificationsPage), typeof(NotificationsPage));
            Routing.RegisterRoute(nameof(EditProfilePage), typeof(EditProfilePage));
            Routing.RegisterRoute(nameof(UserProfilePage), typeof(UserProfilePage));
            Routing.RegisterRoute(nameof(SelectInstitutionPage), typeof(SelectInstitutionPage));
            Routing.RegisterRoute(nameof(BookmarksPage), typeof(BookmarksPage));

            // Search
            Routing.RegisterRoute(nameof(SearchPage), typeof(SearchPage));

            // Language
            Routing.RegisterRoute(nameof(LanguageSelectionPage), typeof(LanguageSelectionPage));

            // Legacy Notes pages
            Routing.RegisterRoute(nameof(AddNotePage), typeof(AddNotePage));
            Routing.RegisterRoute(nameof(NotesPage), typeof(NotesPage));
            Routing.RegisterRoute(nameof(NoteDetailsPage), typeof(NoteDetailsPage));
            Routing.RegisterRoute(nameof(EditNotePage), typeof(EditNotePage));
        }
    }
}