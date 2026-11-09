using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using System.Text;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class SubjectPage
    {
        [Inject]
        private IAuthService UserService { get; set; } = default!;

        private Subject CurrentSubject;
        private string SubjectName => CurrentSubject.Name;
        private bool SubjectCompleted => CurrentSubject.Completed;
        private string SubjectCredit => CurrentSubject.Credit.ToString();
        private bool? SubjectCanPass => CanPassCurrentSubject();
        private List<Requirement> Requirements => CurrentSubject.Requirements;
        private List<StatisticGroup> StatisticGroup => CurrentSubject.StatisticGroups;


        protected override void OnInitialized()
        {
            CurrentSubject = new();
            CurrentSubject.Name = "Test Subject";
            CurrentSubject.Credit = 5;
            CurrentSubject.Completed = false;

            Requirement req1 = new();
            req1.Name = "req1";
            req1.MaxScore = 100;
            req1.Result = -1;
            Requirement req2 = new();
            req2.Name = "req2";
            req2.MaxScore = 60;
            req2.Result = -1;
            Requirement req3 = new();
            req3.Name = "req3";
            req3.MaxScore = 999;
            req3.Result = 150;
            CurrentSubject.Requirements = new() { req1,req2,req3};
        }

        bool? CanPassCurrentSubject()
        {
            return null;
        }
        void AddRequirement()
        {
            CurrentSubject?.Requirements?.Add(null);
        }
        void FinalizeNewRequirement()
        {

        }
    }
}
