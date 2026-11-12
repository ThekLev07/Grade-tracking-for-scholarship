using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using System.Reactive.Subjects;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class SubjectCreationPage : IDisposable
    {
        [Inject]
        private DataStorageService DataStorage { get; set; } = default!;

        [Parameter]
        public Guid? SubjectId { get; set; }
        [Parameter]
        public Guid? SemesterId { get; set; }

        private string subjectSemesterId = string.Empty;
        private string subjectName = string.Empty;
        private string subjectCreditCount = string.Empty;
        private string? createError;

        protected override void OnInitialized()
        {

        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
