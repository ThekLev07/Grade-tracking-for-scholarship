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

        [Parameter]
        public Guid? SubjectId { get; set; }

        private Subject CurrentSubject { get; set; }
        private Semester CurrentSemester { get; set; }
        private List<Subject> AvailableSubjects { get; set; } = new();
        private bool CreatingRequirement { get; set; } = false;
        private bool CreatingStatisticGroup { get; set; } = false;
        private bool CreatingGradeTable { get; set; } = false;
        private bool EditingSubject { get; set; } = false;
        private string SubjectName { get; set; } = string.Empty;
        private string SubjectCode { get; set; } = string.Empty;
        private string SubjectCredit { get; set; } = string.Empty;
        private List<string> GradeList { get; set; } = new();
        protected override void OnInitialized()
        {
            Ads.PreloadInterstitial();
            DataStorage.OnStateChanged += StateHasChanged;
        }

        protected override void OnParametersSet()
        {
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
            if (CurrentSubject.GradeTable != null)
            {
                for(int i = 0; i < CurrentSubject.GradeTable.ValueList.Count; i++)
                {
                    GradeList.Add(CurrentSubject.GradeTable.ValueList[i].ToString());
                }

            }
            SubjectName = CurrentSubject.Name;
            SubjectCredit = CurrentSubject.Credit.ToString();
        }



        private void ReturnToProgram()
        {
            if (CurrentSemester is not null)
            {
                Guid programId = CurrentSemester.ProgramId;
                NavigationManager.NavigateTo($"/programs/{programId}");
            }
        }

        private IEnumerable<Subject> SubjectsInCurrentSemester =>
            CurrentSemester?.Subjects ?? Enumerable.Empty<Subject>();

        private void OnSubjectChanged(ChangeEventArgs args)
        {
            Parser.TryParseGuid(args.Value.ToString(),"",out Guid subjectId);
            NavigationManager.NavigateTo($"/subjectPage/{subjectId}");
        }

        private void ToggleCompletion(ChangeEventArgs args)
        {
            if (CurrentSubject is not null)
            {
                SubjectService.ToggleCompletion(CurrentSubject.Id);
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

        private void AddGradeTable()
        {
            CreatingGradeTable = true;
        }

        private void CancelStatisticGroupCreation()
        {
            CreatingStatisticGroup = false;
        }

        private void CancelRequirementCreation()
        {
            CreatingRequirement = false;
        }

        private void CancelGradeTableCreation()
        {
            CreatingGradeTable = false;
        }
        private async Task ToggleEditSubject()
        {
            if (EditingSubject)
            {
                CurrentSubject.Name = SubjectName;
                Parser.TryParseInt(SubjectCredit,"",out int newCredit);
                await SubjectService.ModifySubject(CurrentSubject.Id, SubjectName,newCredit);
                List<float> newGradeList = new();
                foreach (var grade in GradeList)
                {
                    Parser.TryParseFloat(grade, "", out float newGrade);
                    newGradeList.Add(newGrade);
                }
                if (CurrentSubject.GradeTable != null)
                {
                    await RequirementService.ModifyGradeTable(CurrentSubject.Id, newGradeList);
                }

            }
            EditingSubject = !EditingSubject;
        }
        private async void DeleteSubject()
        {
            if (CurrentSubject is not null)
            {
                await SubjectService.DeleteSubject(CurrentSubject.Id, CurrentSubject.SemesterId);
                NavigationManager.NavigateTo("/");
            }
        }

        public void Dispose()
        {
            DataStorage.OnStateChanged -= StateHasChanged;
        }
    }
}
