using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Program : IDisposable
    {
        [Inject]
        private DataStorageService dsService { get; set; } = default!;
        [Inject]
        private ISemesterService semesterService { get; set; } = default!;

        [Parameter]
        public Guid ProgramId { get; set; }

        public UniversityProgram? ProgramData { get; private set; }
        public Semester? SelectedSemester { get; private set; }
        private bool CreatingSubject { get; set; } = false;

        protected override void OnInitialized()
        {
            dsService.OnStateChanged += HandleStateChanged;
            RefreshProgramState();
        }

        protected override void OnParametersSet()
        {
            RefreshProgramState();
        }

        private async void AddSemester()
        {
            await semesterService.CreateSemester(ProgramId);
        }

        private async void AddSubject()
        {
            CreatingSubject = true;
        }


        private void CancelSubjectCreation()
        {
            CreatingSubject = false;
            RefreshProgramState();
        }

        private void RefreshProgramState()
        {
            ProgramData = dsService.Programs.FirstOrDefault(p => p.Id == ProgramId);
            SelectedSemester = ProgramData?.Semesters?
                .OrderByDescending(s => s.Id)
                .FirstOrDefault();
        }

        private void HandleStateChanged()
        {
            _ = InvokeAsync(() =>
            {
                RefreshProgramState();
                StateHasChanged();
            });
        }

        private void OnSemesterChanged(ChangeEventArgs args)
        {
            if (Guid.TryParse(args.Value?.ToString(), out var semesterId))
            {
                SelectedSemester = ProgramData?.Semesters?.FirstOrDefault(s => s.Id == semesterId);
            }
        }

        public void Dispose()
        {
            dsService.OnStateChanged -= HandleStateChanged;
        }
    }
}
