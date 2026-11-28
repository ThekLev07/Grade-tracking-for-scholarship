using Grade_tracking_for_scholarship.Models.Payment;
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
        private IRequirementService RequirementService { get; set; } = default!;
        [Inject]
        private ISubjectService SubjectService { get; set; } = default!;
        [Inject]
        private PurchaseService _purchaseService { get; set; } = default!;
        [Inject]
        Grade_tracking_for_scholarship.Models.Advertising.IAdService Ads { get; set; } = default!;

        [Parameter]
        public Guid? SubjectId { get; set; }

        private Subject CurrentSubject { get; set; }
        private Semester CurrentSemester { get; set; }
        private List<Subject> AvailableSubjects { get; set; } = new();
        private bool CreatingRequirement { get; set; } = false;
        private bool CreatingStatisticGroup { get; set; } = false;
        private bool CreatingGradeTable { get; set; } = false;
        private bool SelectingSubjectTemplate { get; set; } = false;
        private bool EditingSubject { get; set; } = false;
        private string SubjectName { get; set; } = string.Empty;
        private string SubjectCode { get; set; } = string.Empty;
        private string SubjectCredit { get; set; } = string.Empty;
        private List<string> GradeList { get; set; } = new();
        private string OriginalSubjectName { get; set; } = string.Empty;
        private string OriginalSubjectCredit { get; set; } = string.Empty;
        private List<string> OriginalGradeList { get; set; } = new();

        List<string> Errors = new();

        protected override void OnInitialized()
        {
            DataStorage.OnStateChanged += StateHasChanged;
            Ads.TryShowInterstitial();

        }

        protected override void OnParametersSet()
        {
            GradeList.Clear();
            OriginalGradeList.Clear();
            EditingSubject = false;
            DeleteConfirmationRequested = false;
            CreatingRequirement = false;
            CreatingStatisticGroup = false;
            CreatingGradeTable = false;
            SelectingSubjectTemplate = false;
            List<Subject> allSub = DataStorage.GetAllSubjects();
            if (SubjectId is null)
            {
                SubjectId = allSub.Select(s => s.Id).OrderDescending().First();
            }
            CurrentSubject = allSub.Find(s => s.Id == SubjectId);
            if (CurrentSubject == null)
            {
                throw new Exception("No subject with this ID");
            }
            AvailableSubjects = allSub.FindAll(s => s.SemesterId == CurrentSubject!.SemesterId);
            CurrentSemester = DataStorage.GetAllSemesters().Find(s => s.Id == CurrentSubject.SemesterId);
            if (CurrentSemester is null)
            {
                throw new Exception("Semester is null");
            }
            LoadGradeList();
            SubjectName = CurrentSubject.Name;
            SubjectCredit = CurrentSubject.Credit.ToString();
        }

        // A grade table holds at most this many thresholds (grades 2-5).
        private const int MaxGradeThresholds = 4;

        // Rebuild the editable grade list from the subject's current grade table, padded with
        // empty slots so every threshold is editable, not only the ones that already have a value.
        // Called on parameter set AND when editing starts, because the grade table can be
        // created or deleted on this page after OnParametersSet ran.
        private void LoadGradeList()
        {
            GradeList.Clear();
            if (CurrentSubject?.GradeTable != null)
            {
                foreach (float value in CurrentSubject.GradeTable.ValueList.Take(MaxGradeThresholds))
                {
                    GradeList.Add(value.ToString());
                }
                while (GradeList.Count < MaxGradeThresholds)
                {
                    GradeList.Add(string.Empty);
                }
            }
        }



        private void ReturnToProgram()
        {
            if (CurrentSemester is not null)
            {
                Guid programId = CurrentSemester.ProgramId;
                Guid semesterId = CurrentSemester.Id;
                NavigationManager.NavigateTo($"/programs/{programId}/{semesterId}");
            }
        }

        private IEnumerable<Subject> SubjectsInCurrentSemester =>
            CurrentSemester?.Subjects ?? Enumerable.Empty<Subject>();

        private void OnSubjectChanged(ChangeEventArgs args)
        {
            Parser.TryParseGuid(args.Value.ToString(),"Subject ID",out Guid subjectId);
            NavigationManager.NavigateTo($"/subjectPage/{subjectId}");
        }

        private void ToggleCompletion(ChangeEventArgs args)
        {
            if (CurrentSubject is not null)
            {
                SubjectService.ToggleCompletion(CurrentSubject.Id);
            }
        }

        private void ToggleStatGroupCreation()
        {
            CreatingStatisticGroup = !CreatingStatisticGroup;
        }

        private void ToggleRequirementCreation()
        {
            CreatingRequirement = !CreatingRequirement;
        }

        private void ToggleGradeTableCreation()
        {
            CreatingGradeTable = !CreatingGradeTable;
        }

        private void ToggleSubjectTemplateSelector()
        {
            SelectingSubjectTemplate = !SelectingSubjectTemplate;
        }

        private async Task ToggleEditSubject()
        {
            Errors = new();
            if (!EditingSubject)
            {
                OriginalSubjectName = SubjectName;
                OriginalSubjectCredit = SubjectCredit;
                LoadGradeList();
                OriginalGradeList = new(GradeList);
                EditingSubject = true;
                return;
            }

            if (Parser.IsNullOrWhiteSpace(SubjectName,"Subject name", out string subjectNameError) | !Parser.TryParseNatural(SubjectCredit,"Credit number", out int newCredit, out string creditError))
            {
                Errors.Add(subjectNameError);
                Errors.Add(creditError);
                return;
            }

            CurrentSubject.Name = SubjectName;
            await SubjectService.ModifySubject(CurrentSubject.Id, SubjectName, newCredit);
            List<float> newGradeList = new();
            foreach (var grade in GradeList)
            {
                if(grade == "")
                {
                    continue;
                }
                if ( Parser.TryParseFloat(grade,"Grade", out float newGrade))
                {
                    newGradeList.Add(newGrade);
                }
            }
            if (CurrentSubject.GradeTable != null)
            {
                if (newGradeList.Count == 0)
                {
                    // Every grade was cleared: remove the grade table from the database too.
                    await RequirementService.RemoveGradeTableFromSubject(CurrentSubject.Id, CurrentSubject.GradeTable.Id);
                }
                else
                {
                    await RequirementService.ModifyGradeTable(CurrentSubject.Id, newGradeList);
                }
            }

            EditingSubject = false;
        }

        private void CancelEdit()
        {
            SubjectName = OriginalSubjectName;
            SubjectCredit = OriginalSubjectCredit;
            GradeList = new(OriginalGradeList);
            EditingSubject = false;
        }

        private async Task DeleteSubject()
        {
            if (CurrentSubject is not null)
            {
                await SubjectService.RemoveSubjectFromSemester(CurrentSubject.SemesterId, CurrentSubject.Id);
                NavigationManager.NavigateTo("/");
            }
        }

        public void Dispose()
        {
            DataStorage.OnStateChanged -= StateHasChanged;
        }

        private bool DeleteConfirmationRequested;

        private void RequestDeleteSubject()
        {
            DeleteConfirmationRequested = true;
        }

        private void CancelDeleteSubject()
        {
            DeleteConfirmationRequested = false;
        }

        private async Task ConfirmDeleteSubject()
        {
            DeleteConfirmationRequested = false;
            await DeleteSubject();
        }

        
        private async void RemoveAds_Clicked()
        {
            bool success = await _purchaseService.PurchaseRemoveAdsAsync();

            if (success)
            {
                System.Diagnostics.Debug.WriteLine("Purchase was completed");
            }
            else
            {
                Errors.Add("Purchase was not completed");
                System.Diagnostics.Debug.WriteLine("Purchase was not completed");
            }
        }
    }
}
