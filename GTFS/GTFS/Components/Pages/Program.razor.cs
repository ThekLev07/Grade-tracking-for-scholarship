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

        [Parameter]
        public Guid? SemesterId { get; set; }

        public UniversityProgram? ProgramData { get; private set; }
        public Semester? SelectedSemester { get; private set; }
        private Guid? PreferredSemesterId { get; set; }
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
            RefreshProgramState(resetPreferredToRoute: true);
            Ads.TryShowInterstitial();
        }

        protected override void OnParametersSet()
        {
            RefreshProgramState(resetPreferredToRoute: true);
        }

        private async Task AddSemester()
        {
            var existingIds = ProgramData?.Semesters?.Select(s => s.Id).ToHashSet() ?? new HashSet<Guid>();
            await semesterService.AddSemesterToProgram(ProgramId);

            var updatedProgram = dsService.Programs.FirstOrDefault(p => p.Id == ProgramId);
            var newlyAdded = updatedProgram?.Semesters?.FirstOrDefault(s => !existingIds.Contains(s.Id))
                ?? GetLatestSemester(updatedProgram);

            PreferredSemesterId = newlyAdded?.Id;
            RefreshProgramState(resetPreferredToRoute: false);
        }

        private void AddSubject()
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
                if (PreferredSemesterId == SelectedSemester.Id)
                {
                    PreferredSemesterId = null;
                }
                await semesterService.RemoveSemesterFromProgram(ProgramId, SelectedSemester.Id);
                RefreshProgramState(resetPreferredToRoute: false);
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
            RefreshProgramState(resetPreferredToRoute: false);
        }

        private static Semester? GetLatestSemester(UniversityProgram? program)
        {
            return program?.Semesters?
                .OrderByDescending(s => s.Number)
                .ThenByDescending(s => s.Id)
                .FirstOrDefault();
        }

        private void RefreshProgramState(bool resetPreferredToRoute)
        {
            ProgramData = dsService.Programs.FirstOrDefault(p => p.Id == ProgramId);

            if (resetPreferredToRoute)
            {
                PreferredSemesterId = SemesterId;
            }

            var targetId = PreferredSemesterId ?? SelectedSemester?.Id;
            SelectedSemester = ProgramData?.Semesters?.FirstOrDefault(s => s.Id == targetId)
                ?? GetLatestSemester(ProgramData);

            PreferredSemesterId = SelectedSemester?.Id;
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
                RefreshProgramState(resetPreferredToRoute: false);
                StateHasChanged();
            });
        }

        private void OnSemesterChanged(ChangeEventArgs args)
        {
            if (Guid.TryParse(args.Value?.ToString(), out var semesterId))
            {
                PreferredSemesterId = semesterId;
                SelectedSemester = ProgramData?.Semesters?.FirstOrDefault(s => s.Id == semesterId);
            }
        }

        public void Dispose()
        {
            dsService.OnStateChanged -= HandleStateChanged;
        }
    }
}