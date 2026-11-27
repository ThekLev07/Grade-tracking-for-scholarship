using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Services
{
    public enum ToastLevel
    {
        Error,
        Warning,
        Success
    }

    public record ToastMessage(Guid Id, string Message, ToastLevel Level);

    public class ToastService
    {
        private readonly List<ToastMessage> _toasts = new();
        public IReadOnlyList<ToastMessage> Toasts => _toasts;

        public event Action? OnChange;

        public void ShowError(string message, int durationMs = 5000)
            => Show(message, ToastLevel.Error, durationMs);
        public void ShowWarning(string message, int durationMs = 5000)
    => Show(message, ToastLevel.Warning, durationMs);
        public void ShowSuccess(string message, int durationMs = 3000)
            => Show(message, ToastLevel.Success, durationMs);

        public void Show(string message, ToastLevel level = ToastLevel.Error, int durationMs = 5000)
        {
            if (string.IsNullOrWhiteSpace(message) || message == "") return;

            var toast = new ToastMessage(Guid.NewGuid(), message, level);
            _toasts.Add(toast);
            OnChange?.Invoke();

            if (durationMs > 0)
            {
                _ = AutoDismissAsync(toast.Id, durationMs);
            }
        }

        public void Dismiss(Guid id)
        {
            var item = _toasts.FirstOrDefault(t => t.Id == id);
            if (item is not null)
            {
                _toasts.Remove(item);
                OnChange?.Invoke();
            }
        }

        private async Task AutoDismissAsync(Guid id, int durationMs)
        {
            await Task.Delay(durationMs);
            Dismiss(id);
        }
    }
}