using Microsoft.Extensions.Logging;
using MauiApp1.Services;
using MauiApp1.Services.Interfaces;
using MauiApp1.Views;
using MauiApp1.ViewModels;
using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace MauiApp1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Add configuration
            var assembly = typeof(App).GetTypeInfo().Assembly;
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Register SQLite initialization
            SQLitePCL.Batteries_V2.Init();

            // ========================================
            // CORE SERVICES
            // ========================================
            builder.Services.AddSingleton<LocalDatabaseService>();
            builder.Services.AddSingleton<SupabaseService>();

            // ========================================
            // FEATURE SERVICES
            // ========================================
            builder.Services.AddSingleton<IPostService, PostService>();
            builder.Services.AddSingleton<ICommentService, CommentService>();
            builder.Services.AddSingleton<IReactionService, ReactionService>();
            builder.Services.AddSingleton<ITeacherService, TeacherService>();
            builder.Services.AddSingleton<ISubjectService, SubjectService>();
            builder.Services.AddSingleton<IResourceService, ResourceService>();
            builder.Services.AddSingleton<INotificationService, NotificationAppService>();
            builder.Services.AddSingleton<IBookmarkService, BookmarkService>();
            builder.Services.AddSingleton<IUserProfileService, UserProfileService>();
            builder.Services.AddSingleton<IInstitutionService, InstitutionService>();
            builder.Services.AddSingleton<IFileUploadService, FileUploadService>();

            // ========================================
            // VIEWMODELS
            // ========================================
            // Feed
            builder.Services.AddTransient<FeedViewModel>();
            builder.Services.AddTransient<CreatePostViewModel>();
            builder.Services.AddTransient<PostDetailsViewModel>();

            // Teachers
            builder.Services.AddTransient<TeachersViewModel>();
            builder.Services.AddTransient<TeacherDetailsViewModel>();
            builder.Services.AddTransient<RateTeacherViewModel>();

            // Subjects
            builder.Services.AddTransient<SubjectsViewModel>();
            builder.Services.AddTransient<SubjectDetailsViewModel>();

            // Resources
            builder.Services.AddTransient<ResourcesViewModel>();
            builder.Services.AddTransient<UploadResourceViewModel>();

            // Profile & User
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<EditProfileViewModel>();
            builder.Services.AddTransient<NotificationsViewModel>();
            builder.Services.AddTransient<BookmarksViewModel>();
            builder.Services.AddTransient<SelectInstitutionViewModel>();
            builder.Services.AddTransient<SearchViewModel>();

            // Legacy (Notes)
            builder.Services.AddTransient<NotesViewModel>();
            builder.Services.AddTransient<AddNoteViewModel>();
            builder.Services.AddTransient<EditNoteViewModel>();
            builder.Services.AddTransient<AuthViewModel>();
            builder.Services.AddTransient<NoteDetailsViewModel>();

            // ========================================
            // MAIN TAB PAGES
            // ========================================
            builder.Services.AddTransient<FeedPage>();
            builder.Services.AddTransient<TeachersPage>();
            builder.Services.AddTransient<SubjectsPage>();
            builder.Services.AddTransient<ResourcesPage>();
            builder.Services.AddTransient<ProfilePage>();

            // ========================================
            // DETAIL PAGES
            // ========================================
            // Post
            builder.Services.AddTransient<CreatePostPage>();
            builder.Services.AddTransient<PostDetailsPage>();

            // Teacher
            builder.Services.AddTransient<TeacherDetailsPage>();
            builder.Services.AddTransient<RateTeacherPage>();

            // Subject
            builder.Services.AddTransient<SubjectDetailsPage>();

            // Resource
            builder.Services.AddTransient<UploadResourcePage>();
            builder.Services.AddTransient<ResourceDetailsPage>();

            // Profile & Notifications
            builder.Services.AddTransient<NotificationsPage>();
            builder.Services.AddTransient<EditProfilePage>();
            builder.Services.AddTransient<UserProfilePage>();
            builder.Services.AddTransient<SelectInstitutionPage>();
            builder.Services.AddTransient<BookmarksPage>();

            // Search
            builder.Services.AddTransient<SearchPage>();

            // Language
            builder.Services.AddTransient<LanguageSelectionPage>();

            // ========================================
            // LEGACY PAGES (Notes)
            // ========================================
            builder.Services.AddTransient<NotesPage>();
            builder.Services.AddTransient<AddNotePage>();
            builder.Services.AddTransient<EditNotePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<FavoritesPage>();
            builder.Services.AddTransient<NoteDetailsPage>();
            builder.Services.AddTransient<LoadingPage>();

            // ========================================
            // SHELL
            // ========================================
            builder.Services.AddSingleton<AppShell>();

            return builder.Build();
        }
    }
}
