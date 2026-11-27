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
        [Inject]
        private IProgramService ProgramService { get; set; } = default!;
        [Inject]
        private NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        Grade_tracking_for_scholarship.Models.Advertising.IAdService Ads { get; set; } = default!;

        [Parameter]
        public Guid ProgramId { get; set; }

        public UniversityProgram? ProgramData { get; private set; }
        public Semester? SelectedSemester { get; private set; }
        private bool CreatingSubject { get; set; } = false;
        private bool SelectingSemesterTemplate { get; set; } = false;
        private bool SelectingSubjectTemplate { get; set; } = false;
        private bool EditingProgram { get; set; } = false;
        private string ProgramName { get; set; } = string.Empty;
        private string OriginalProgramName { get; set; } = string.Empty;
        private bool ProgramDeleteConfirmationRequested { get; set; }
        private bool SemesterDeleteConfirmationRequested { get; set; }

        protected override void OnInitialized()
        {
            dsService.OnStateChanged += HandleStateChanged;
            RefreshProgramState();
            Ads.TryShowInterstitial();
        }

        protected override void OnParametersSet()
        {
            RefreshProgramState();
        }

        private async void AddSemester()
        {
            await semesterService.AddSemesterToProgram(ProgramId);
        }

        private async void AddSubject()
        {
            CreatingSubject = true;
        }

        private void ToggleSemesterTemplateSelector()
        {
            SelectingSemesterTemplate = !SelectingSemesterTemplate;
        }

        private void ToggleSubjectTemplateSelector()
        {
            SelectingSubjectTemplate = !SelectingSubjectTemplate;
        }

        private void RequestProgramDelete()
        {
            ProgramDeleteConfirmationRequested = true;
        }

        private void CancelDeleteConfirmation()
        {
            ProgramDeleteConfirmationRequested = false;
        }

        private async Task ConfirmProgramDelete()
        {
            ProgramDeleteConfirmationRequested = false;
            await DeleteProgram();
        }

        private async Task DeleteProgram()
        {
            if (ProgramData is not null)
            {
                await ProgramService.DeleteProgram(ProgramData.Id);
                NavigationManager.NavigateTo("/");
            }
        }

        private void RequestSemesterDelete()
        {
            SemesterDeleteConfirmationRequested = true;
        }

        private void CancelSemesterDelete()
        {
            SemesterDeleteConfirmationRequested = false;
        }

        private async Task ConfirmSemesterDelete()
        {
            SemesterDeleteConfirmationRequested = false;
            await DeleteSemester();
        }

        private async Task DeleteSemester()
        {
            if (SelectedSemester is not null)
            {
                await semesterService.RemoveSemesterFromProgram(ProgramId, SelectedSemester.Id);
                RefreshProgramState();
            }
        }

        private async Task ToggleEditProgram()
        {
            if (!EditingProgram)
            {
                OriginalProgramName = ProgramName;
                EditingProgram = true;
                return;
            }

            if (!string.IsNullOrWhiteSpace(ProgramName))
            {
                ProgramData!.Name = ProgramName;
                await ProgramService.ModifyProgram(ProgramData.Id, ProgramName);
            }
            EditingProgram = false;
        }

        private void CancelEditProgram()
        {
            ProgramName = OriginalProgramName;
            EditingProgram = false;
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
            ProgramName = ProgramData?.Name ?? string.Empty;
            EditingProgram = false;
            ProgramDeleteConfirmationRequested = false;
            SemesterDeleteConfirmationRequested = false;
            SelectingSemesterTemplate = false;
            SelectingSubjectTemplate = false;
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
