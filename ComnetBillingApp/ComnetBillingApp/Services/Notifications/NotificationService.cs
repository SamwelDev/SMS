using ComnetBillingApp.Shared.ViewModels.SiteUpdate;
using System.Collections.Concurrent;

namespace ComnetBillingApp.Services.Notifications
{
    public class NotificationService
    {
        public event Action? OnChange;
        private readonly ConcurrentDictionary<string, Notification> _notifications = new();
        private int _unreadCount = 0;
        private readonly int _maxNotifications = 100;

        public IReadOnlyCollection<Notification> Notifications =>
            _notifications.Values.OrderByDescending(n => n.Timestamp).ToList().AsReadOnly();

        public int UnreadCount => _unreadCount;

        public void AddNotification(Notification notification)
        {
            var id = Guid.NewGuid().ToString();
            notification.Id = id;

            _notifications.TryAdd(id, notification);
            Interlocked.Increment(ref _unreadCount);

            // Maintain max notification limit
            if (_notifications.Count > _maxNotifications)
            {
                var oldest = _notifications.Values.OrderBy(n => n.Timestamp).First();
                _notifications.TryRemove(oldest.Id!, out _);
            }

            OnChange?.Invoke();
        }

        public void MarkAsRead(string? notificationId = null)
        {
            if (notificationId == null)
            {
                // Mark all as read
                _unreadCount = 0;
            }
            else if (_notifications.TryGetValue(notificationId, out var notification))
            {
                if (!notification.IsRead)
                {
                    notification.IsRead = true;
                    Interlocked.Decrement(ref _unreadCount);
                }
            }
            OnChange?.Invoke();
        }

        public void ClearNotifications()
        {
            _notifications.Clear();
            _unreadCount = 0;
            OnChange?.Invoke();
        }
    }
}