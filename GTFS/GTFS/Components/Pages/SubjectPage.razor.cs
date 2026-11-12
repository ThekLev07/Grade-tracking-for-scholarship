using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class SubjectPage : IDisposable
    {
        [Inject]
        private DataStorageService DataStorage { get; set; } = default!;
        [Inject]
        private NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        private ISubjectService SubjectService { get; set; } = default!;

        [Parameter]
        public Guid? SubjectId { get; set; }

        private Subject? CurrentSubject { get; set; }
        private Semester? CurrentSemester { get; set; }
        private List<SubjectContext> AvailableSubjects { get; set; } = new();
        private bool CreatingRequirement { get; set; } = false;
        private bool CreatingStatisticGroup { get; set; } = false;
        private bool EditingSubject { get; set; } = false;
        private string SubjectName { get; set; } = string.Empty;
        public Subject? SubjectData { get; private set; }

        private sealed record SubjectContext(Subject Subject, Semester Semester);

        protected override void OnInitialized()
        {
            DataStorage.OnStateChanged += HandleStateChanged;
            RefreshSubjectState();
        }

        protected override void OnParametersSet()
        {
            RefreshSubjectState();
        }

        private void ReturnToProgram()
        {
            if (CurrentSemester is not null)
            {
                Guid programId = CurrentSemester.ProgramId;
                System.Diagnostics.Debug.WriteLine($"Navigating to program: {programId}");
                NavigationManager.NavigateTo($"/programs/{programId}");
            }
        }

        private void RefreshSubjectState()
        {
            AvailableSubjects = DataStorage.Programs
                .SelectMany(program => program.Semesters ?? Enumerable.Empty<Semester>())
                .SelectMany(semester => (semester.Subjects ?? Enumerable.Empty<Subject>())
                    .Select(subject => new SubjectContext(subject, semester)))
                .OrderByDescending(context => context.Subject.Id)
                .ToList();

            var selectedSubject = SubjectId.HasValue
                ? AvailableSubjects.FirstOrDefault(context => context.Subject.Id == SubjectId.Value)
                : AvailableSubjects.FirstOrDefault();
            CurrentSubject = selectedSubject?.Subject;
            CurrentSemester = selectedSubject?.Semester;
            System.Diagnostics.Debug.WriteLine($"Selected subject: {CurrentSubject?.Id}, Semester: {CurrentSemester?.Id}, Program: {CurrentSemester?.ProgramId}");
            SubjectId = CurrentSubject?.Id;
            SubjectData = DataStorage.GetAllSubjects().FirstOrDefault(p => p.Id == SubjectId);
            
            SubjectName = SubjectData?.Name ?? string.Empty;

        }

        private void HandleStateChanged()
        {
            _ = InvokeAsync(() =>
            {
                RefreshSubjectState();
                StateHasChanged();
            });
        }

        private IEnumerable<Subject> SubjectsInCurrentSemester =>
            CurrentSemester?.Subjects ?? Enumerable.Empty<Subject>();

        private void OnSubjectChanged(ChangeEventArgs args)
        {
            if (!Guid.TryParse(args.Value?.ToString(), out var subjectId))
            {
                return;
            }

            var selectedSubject = AvailableSubjects.FirstOrDefault(
                context => context.Semester.Id == CurrentSemester?.Id && context.Subject.Id == subjectId);

            if (selectedSubject is not null)
            {
                CurrentSubject = selectedSubject.Subject;
            }
        }

        private void AddStatisticGroup()
        {
            CreatingStatisticGroup = true;
        }

        private void AddRequirement()
        {
            CreatingRequirement = true;
        }

        private void CancelStatisticGroupCreation()
        {
            CreatingStatisticGroup = false;
            RefreshSubjectState();
        }

        private void CancelRequirementCreation()
        {
            CreatingRequirement = false;
            RefreshSubjectState();
        }
        private async Task ToggleEditSubject()
        {
            if (EditingSubject)
            {
                SubjectData!.Name = SubjectName;
                await SubjectService.ModifySubject(SubjectData.Id, SubjectName);
            }
            EditingSubject = !EditingSubject;
        }
        private async void DeleteSubject()
        {
            if (SubjectData is not null)
            {
                await SubjectService.DeleteSubject(SubjectData.Id,SubjectData.SemesterId);
                NavigationManager.NavigateTo("/");
            }
        }

        public void Dispose()
        {
            DataStorage.OnStateChanged -= HandleStateChanged;
        }
    }
}
