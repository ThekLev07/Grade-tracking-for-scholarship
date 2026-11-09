
using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Supabase;
using System.Globalization;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Home
    {
        [Inject]
        private Client SupabaseClient { get; set; } = default!;
        [Inject]
        private IProgramService ProgramService { get; set; } = default!;
        [Inject]
        private ISemesterService SemesterService { get; set; } = default!;
        [Inject]
        private ISubjectService SubjectService { get; set; } = default!;
        [Inject]
        private IRequirementService RequirementService { get; set; } = default!;
        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        private string newUsername = string.Empty;
        private bool isLoading = true;
        private bool isLoadingPrograms;
        private string? programsError;
        private List<UniversityProgram> programs = new();
        private string? createError;
        private bool isCreating;

        private string programName = string.Empty;
        private string programUserId = string.Empty;
        private string semesterProgramId = string.Empty;
        private string semesterNumber = string.Empty;
        private string subjectSemesterId = string.Empty;
        private string subjectName = string.Empty;
        private string subjectCreditCount = string.Empty;
        private string requirementSubjectId = string.Empty;
        private string requirementType = RequirementType.TEST.ToString();
        private string requirementName = string.Empty;
        private string requirementMaxScore = string.Empty;
        private string requirementScore = string.Empty;
        private string statisticGroupSubjectId = string.Empty;
        private string statisticGroupType = GroupType.SUM.ToString();
        private string statisticGroupThreshold = string.Empty;
        private string gradeTableSubjectId = string.Empty;
        private string gradeTableValues = string.Empty;

        private int requirementId;
        private float score;
        private Supabase.Gotrue.Session? currentSession;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;

            try
            {
                await SupabaseClient.InitializeAsync();

                if (SupabaseClient.Auth.CurrentUser is not null &&
                    SupabaseClient.Auth.CurrentUser.Id is not null)
                {
                    currentSession = SupabaseClient.Auth.CurrentSession;
                    programUserId = currentSession.User.Id;
                }
                else
                {
                    Navigation.NavigateTo("/login");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Supabase initialization error: {ex.Message}");
                await SupabaseClient.Auth.SignOut();
                Navigation.NavigateTo("/login");
            }
            finally
            {
                isLoading = false;
            }
        }

        private async Task CreateProgram()
        {
            if (currentSession?.User?.Id is null)
            {
                Navigation.NavigateTo("/login");
                return;
            }

            if (!TryParseGuid(programUserId, "User ID") || string.IsNullOrWhiteSpace(programName))
            {
                if (string.IsNullOrWhiteSpace(programName))
                {
                    createError = "Program name is required.";
                }
                return;
            }

            await ExecuteCreate(async () =>
            {
                await ProgramService.CreateProgram(programName, Guid.Parse(programUserId));
                programName = string.Empty;
            });
        }

        private async Task CreateSemester()
        {
            if (!TryParseGuid(semesterProgramId, "Program ID") ||
                !TryParseInt(semesterNumber, "Semester number", out var number))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                Semester s = await SemesterService.CreateSemester(Guid.Parse(semesterProgramId), number);
                semesterNumber = string.Empty;
            });
        }

        private async Task CreateSubject()
        {
            if (!TryParseGuid(subjectSemesterId, "Semester ID") ||
                !TryParseInt(subjectCreditCount, "Credit count", out var creditCount) ||
                string.IsNullOrWhiteSpace(subjectName))
            {
                if (string.IsNullOrWhiteSpace(subjectName))
                {
                    createError = "Subject name is required.";
                }
                return;
            }

            await ExecuteCreate(async () =>
            {
                await SubjectService.CreateSubject(Guid.Parse(subjectSemesterId), subjectName, creditCount);
                subjectName = string.Empty;
                subjectCreditCount = string.Empty;
            });
        }

        private async Task CreateRequirement()
        {
            if (!TryParseGuid(requirementSubjectId, "Subject ID") ||
                !TryParseEnum(requirementType, "Requirement type", out RequirementType type) ||
                !TryParseFloat(requirementMaxScore, "Maximum score", out var maxScore) ||
                !TryParseFloat(requirementScore, "Score", out var scoreValue) ||
                string.IsNullOrWhiteSpace(requirementName))
            {
                if (string.IsNullOrWhiteSpace(requirementName))
                {
                    createError = "Requirement name is required.";
                }
                return;
            }

            await ExecuteCreate(async () =>
            {
                await RequirementService.CreateRequirement(Guid.Parse(requirementSubjectId), type, requirementName, maxScore, scoreValue);
                requirementName = string.Empty;
                requirementMaxScore = string.Empty;
                requirementScore = string.Empty;
            });
        }

        private async Task CreateStatisticGroup()
        {
            if (!TryParseGuid(statisticGroupSubjectId, "Subject ID") ||
                !TryParseEnum(statisticGroupType, "Statistic group type", out GroupType type) ||
                !TryParseFloat(statisticGroupThreshold, "Threshold", out var threshold))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                await RequirementService.CreateStatisticGroup(Guid.Parse(statisticGroupSubjectId), type, threshold);
                statisticGroupThreshold = string.Empty;
            });
        }

        private async Task CreateGradeTable()
        {
            if (!TryParseGuid(gradeTableSubjectId, "Subject ID"))
            {
                return;
            }

            var values = gradeTableValues
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(value => float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
                    ? (float?)result
                    : null)
                .ToList();

            if (values.Count == 0 || values.Any(value => value is null))
            {
                createError = "Grade-table values must be a comma-separated list of numbers.";
                return;
            }

            await ExecuteCreate(async () =>
            {
                await RequirementService.CreateGradeTable(Guid.Parse(gradeTableSubjectId), values.Select(value => value!.Value).ToList());
                gradeTableValues = string.Empty;
            });
        }

        private async Task ExecuteCreate(Func<Task> createAction)
        {
            createError = null;
            isCreating = true;

            try
            {
                await createAction();
                await LoadPrograms();
            }
            catch (Exception ex)
            {
                createError = ex.Message;
            }
            finally
            {
                isCreating = false;
            }
        }

        private bool TryParseGuid(string value, string fieldName)
        {
            if (Guid.TryParse(value, out _))
            {
                return true;
            }

            createError = $"{fieldName} must be a valid GUID.";
            return false;
        }

        private bool TryParseInt(string value, string fieldName, out int result)
        {
            if (int.TryParse(value, out result))
            {
                return true;
            }

            createError = $"{fieldName} must be a whole number.";
            return false;
        }

        private bool TryParseFloat(string value, string fieldName, out float result)
        {
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return true;
            }

            createError = $"{fieldName} must be a number.";
            return false;
        }

        private bool TryParseEnum<TEnum>(string value, string fieldName, out TEnum result)
            where TEnum : struct, Enum
        {
            if (Enum.TryParse(value, true, out result))
            {
                return true;
            }

            createError = $"{fieldName} is invalid.";
            return false;
        }

        private async Task LoadPrograms()
        {
            programsError = null;

            if (!Guid.TryParse(currentSession?.User?.Id, out var userId))
            {
                programsError = "No authenticated user is available.";
                programs = new();
                return;
            }

            isLoadingPrograms = true;

                programs = await ProgramService.GetProgramsForUser(userId);
            try
            {
                Console.WriteLine(userId);
            }
            catch (Exception ex)
            {
                programsError = ex.Message;
                programs = new();
            }
            finally
            {
                isLoadingPrograms = false;
            }
        }
    }
}
