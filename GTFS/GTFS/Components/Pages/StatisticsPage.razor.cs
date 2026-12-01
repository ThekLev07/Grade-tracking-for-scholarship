using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class StatisticsPage : IDisposable
    {
        [Inject]
        private DataStorageService DataStorage { get; set; } = default!;
        [Inject]
        private ToastService ToastService { get; set; } = default!;
        [Inject]
        private NavigationManager NavigationManager { get; set; } = default!;
        [Inject]
        private IRequirementService RequirementService { get; set; } = default!;
        [Inject]
        private ISubjectService SubjectService { get; set; } = default!;
        [Inject]
        Grade_tracking_for_scholarship.Models.Advertising.IAdService Ads { get; set; } = default!;

        public int SelectedCalculationMetric { get; set; }
        public float ProgramAccumulatedAverage => GetProgramAccumulatedAverage();
        public float ProgramCreditIndex => GetProgramCreditIndex();
        public Models.Tables.UniversityProgram SelectedProgram { get; private set; }
        public Semester? SelectedSemester { get; private set; }
        public float SemesterAverage => GetSemesterAverage();
        private const int DISPLAY_PRECISION = 3;
        private float GetSemesterAverage()
        {
            return MathF.Round(SelectedSemester.GetAverage(IntToCalculationMetric(SelectedCalculationMetric)), DISPLAY_PRECISION);
        }

        public float SemesterWeightedAverage => GetSemesterWeightedAverage();

        private float GetSemesterWeightedAverage()
        {
            return MathF.Round(SelectedSemester.GetWeightedAverage(IntToCalculationMetric(SelectedCalculationMetric)), DISPLAY_PRECISION);
        }

        public float SemesterCreditIndex => GetSemesterCreditIndex();

        private float GetSemesterCreditIndex()
        {
            return MathF.Round(SelectedSemester.GetCreditIndex(IntToCalculationMetric(SelectedCalculationMetric)), DISPLAY_PRECISION);
        }

        protected override void OnInitialized()
        {
            SelectedProgram = DataStorage.Programs.FirstOrDefault();
            if(SelectedProgram == null)
            {
                ToastService.ShowError("No program found");
                return;
            }
            SelectedSemester = SelectedProgram?.Semesters?.FirstOrDefault();
            if(SelectedSemester == null)
            {
                ToastService.ShowError("No semester found in program");
                return;
            }
            Ads.TryShowInterstitial();
        }
        private CalculationMetric IntToCalculationMetric(int metric)
        {
            switch (metric)
            {
                case 0:
                    return CalculationMetric.ACTUAL;
                case 1:
                    return CalculationMetric.MIXED;
                case 2:
                    return CalculationMetric.PREDICTED;
                default:
                    return CalculationMetric.MIXED;
            }
        }
        float GetProgramAccumulatedAverage()
        {
            return MathF.Round(SelectedProgram.GetAccumulatedAverage(IntToCalculationMetric(SelectedCalculationMetric)),DISPLAY_PRECISION);
        }
        float GetProgramCreditIndex()
        {
            return MathF.Round(SelectedProgram.GetAccumulatedCreditIndex(IntToCalculationMetric(SelectedCalculationMetric)),DISPLAY_PRECISION);
        }
        public void Dispose()
        {
            DataStorage.OnStateChanged -= StateHasChanged;
        }

        private void OnProgramChanged(ChangeEventArgs args)
        {
            if (Guid.TryParse(args.Value?.ToString(), out var semesterId))
            {
                SelectedProgram = DataStorage.Programs.FirstOrDefault(s => s.Id == semesterId);
                SelectedSemester = SelectedProgram?.Semesters?.FirstOrDefault();
            }
        }

        private void OnSemesterChanged(ChangeEventArgs args)
        {
            if (Guid.TryParse(args.Value?.ToString(), out var semesterId))
            {
                SelectedSemester = SelectedProgram?.Semesters?.FirstOrDefault(s => s.Id == semesterId);
            }
        }
        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            StateHasChanged();
        }
    }
}
