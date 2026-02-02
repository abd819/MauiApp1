using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiApp1.Models;
using MauiApp1.Services.Interfaces;

namespace MauiApp1.ViewModels
{
    public class NotificationsViewModel : BaseViewModel
    {
        private readonly INotificationService? _notificationService;

        private ObservableCollection<Notification> _notifications = new();
        private bool _isRefreshing;

        public ObservableCollection<Notification> Notifications
        {
            get => _notifications;
            set => SetProperty(ref _notifications, value);
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public bool HasUnread => Notifications.Any(n => !n.IsRead);

        public ICommand LoadNotificationsCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand MarkAllReadCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand DeleteCommand { get; }

        public NotificationsViewModel()
        {
            _notificationService = Application.Current?.Handler?.MauiContext?.Services.GetService<INotificationService>();

            LoadNotificationsCommand = new Command(async () => await LoadNotificationsAsync());
            RefreshCommand = new Command(async () => await RefreshAsync());
            MarkAllReadCommand = new Command(async () => await MarkAllReadAsync());
            OpenCommand = new Command<Notification>(async (n) => await OpenNotificationAsync(n));
            DeleteCommand = new Command<Notification>(async (n) => await DeleteNotificationAsync(n));
        }

        private async Task LoadNotificationsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                // Demo data
                Notifications.Clear();
                Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    Title = "تعليق جديد",
                    Body = "علق أحمد على منشورك: \"شكراً على المشاركة!\"",
                    NotificationType = "comment",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-5)
                });
                Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    Title = "إعجاب جديد",
                    Body = "أعجب 5 أشخاص بمنشورك",
                    NotificationType = "reaction",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                });
                Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    Title = "متابع جديد",
                    Body = "بدأ محمد بمتابعتك",
                    NotificationType = "follow",
                    IsRead = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-3)
                });
                Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    Title = "ملف جديد",
                    Body = "تم رفع ملخص جديد في مادة الخوارزميات",
                    NotificationType = "resource",
                    IsRead = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                });
                Notifications.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    Title = "إعلان",
                    Body = "تم تحديث التطبيق بميزات جديدة!",
                    NotificationType = "announcement",
                    IsRead = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                });

                OnPropertyChanged(nameof(HasUnread));
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadNotificationsAsync();
            IsRefreshing = false;
        }

        private async Task MarkAllReadAsync()
        {
            foreach (var notification in Notifications)
            {
                notification.IsRead = true;
            }
            OnPropertyChanged(nameof(HasUnread));

            // Refresh UI
            var temp = Notifications.ToList();
            Notifications.Clear();
            foreach (var n in temp)
            {
                Notifications.Add(n);
            }

            await Task.CompletedTask;
        }

        private async Task OpenNotificationAsync(Notification notification)
        {
            if (notification == null) return;

            // Mark as read
            notification.IsRead = true;
            OnPropertyChanged(nameof(HasUnread));

            // Navigate based on type
            switch (notification.NotificationType)
            {
                case "comment":
                case "reaction":
                    if (notification.ReferenceId.HasValue)
                        await Shell.Current.GoToAsync($"PostDetailsPage?postId={notification.ReferenceId}");
                    break;
                case "follow":
                    if (notification.SenderId.HasValue)
                        await Shell.Current.GoToAsync($"UserProfilePage?userId={notification.SenderId}");
                    break;
                case "resource":
                    if (notification.ReferenceId.HasValue)
                        await Shell.Current.GoToAsync($"ResourceDetailsPage?resourceId={notification.ReferenceId}");
                    break;
            }
        }

        private async Task DeleteNotificationAsync(Notification notification)
        {
            if (notification == null) return;

            Notifications.Remove(notification);
            OnPropertyChanged(nameof(HasUnread));

            await Task.CompletedTask;
        }
    }
}
