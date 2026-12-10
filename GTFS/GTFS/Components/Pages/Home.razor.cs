using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Supabase;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Home : IDisposable
    {
        [Inject]
        private DataStorageService DataStorage { get; set; } = default!;
        [Inject]
        private Client supabaseClient { get; set; } = default!;

        private const int DisplayPrecision = 3;
        private const CalculationMetric DashboardMetric = CalculationMetric.ACTUAL;

        private UniversityProgram? LatestProgram { get; set; }
        private Semester? LatestSemester { get; set; }

        private IEnumerable<Subject> LatestSemesterSubjects => LatestSemester?.Subjects ?? Enumerable.Empty<Subject>();

        private IEnumerable<RequirementDisplay> LatestRequirements => LatestSemesterSubjects
            .SelectMany(subject => (subject.Requirements ?? new List<Requirement>()).Select(requirement => new RequirementDisplay(subject, requirement)));

        private int SubjectCount => LatestSemesterSubjects.Count();
        private int CompletedSubjectCount => LatestSemesterSubjects.Count(subject => subject.Completed);
        private int RequirementCount => LatestRequirements.Count();
        private int CompletedRequirementCount => LatestRequirements.Count(item => item.Requirement.Result != -1);
        private int TotalCredits => LatestSemesterSubjects.Sum(subject => subject.Credit);

        private float ProgramAccumulatedAverage => LatestProgram is null
            ? 0
            : MathF.Round(LatestProgram.GetAccumulatedAverage(DashboardMetric), DisplayPrecision);

        private float ProgramCreditIndex => LatestProgram is null
            ? 0
            : MathF.Round(LatestProgram.GetAccumulatedCreditIndex(DashboardMetric), DisplayPrecision);

        private float SemesterAverage => LatestSemester is null
            ? 0
            : MathF.Round(LatestSemester.GetAverage(DashboardMetric), DisplayPrecision);

        private float SemesterWeightedAverage => LatestSemester is null
            ? 0
            : MathF.Round(LatestSemester.GetWeightedAverage(DashboardMetric), DisplayPrecision);

        private float SemesterCreditIndex => LatestSemester is null
            ? 0
            : MathF.Round(LatestSemester.GetCreditIndex(DashboardMetric), DisplayPrecision);

        private string SemesterPeriod => LatestSemester is null
            ? string.Empty
            : $"{LatestSemester.Year} · {(LatestSemester.Fall ? "Fall" : "Spring")}";

        protected override void OnInitialized()
        {

            DataStorage.OnStateChanged += HandleStateChanged;
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            LatestProgram = DataStorage.Programs
                .OrderByDescending(program => program.Id)
                .FirstOrDefault();

            LatestSemester = LatestProgram?.Semesters?
                .OrderByDescending(semester => semester.Id)
                .FirstOrDefault();
        }

        private void HandleStateChanged()
        {
            _ = InvokeAsync(() =>
            {
                RefreshDashboard();
                StateHasChanged();
            });
        }

        private static int GetRequirementCount(Subject subject) => subject.Requirements?.Count ?? 0;

        private static int GetCompletedRequirementCount(Subject subject) =>
            subject.Requirements?.Count(requirement => requirement.Result != -1) ?? 0;

        public void Dispose()
        {
            DataStorage.OnStateChanged -= HandleStateChanged;
        }

        private sealed record RequirementDisplay(Subject Subject, Requirement Requirement);
    }
}