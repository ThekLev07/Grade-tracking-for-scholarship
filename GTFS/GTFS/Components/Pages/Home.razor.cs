
using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Supabase;
using System.Globalization;
using Grade_tracking_for_scholarship;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Home
    {
        [Inject]
        private Client SupabaseClient { get; set; } = default!;
        [Inject]
        private IProgramService ProgramService { get; set; } = default!;
        [Inject]
        private DataStorageService dsService { get; set; } = default!;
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

            if (!Parser.TryParseGuid(programUserId, "User ID", out Guid guid, out createError) || Parser.IsNullOrWhiteSpace(programName, "Program name",out createError))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                await ProgramService.CreateProgram(programName, guid);
                programName = string.Empty;
            });
        }

        private async Task CreateSemester()
        {

            if (!Parser.TryParseGuid(semesterProgramId, "Program ID", out Guid guid, out createError) ||
                !Parser.TryParseInt(semesterNumber, "Semester number", out int number, out createError))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                //Semester s = await SemesterService.CreateSemester(guid, number);
                semesterNumber = string.Empty;
            });
        }

        private async Task CreateSubject()
        {
            if (!Parser.TryParseGuid(semesterProgramId, "Program ID", out Guid guid, out createError) ||
                !Parser.TryParseNatural(subjectCreditCount, "Credit count", out var creditCount, out createError) ||
                Parser.IsNullOrWhiteSpace(subjectName, "Subject name",out createError))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                await SubjectService.AddSubjectToSemester(Guid.Parse(subjectSemesterId), subjectName, creditCount);
                subjectName = string.Empty;
                subjectCreditCount = string.Empty;
            });
        }

        private async Task CreateRequirement()
        {
            if (!Parser.TryParseGuid(requirementSubjectId, "Subject ID",out Guid guid, out createError) ||
                !Parser.TryParseEnum(requirementType, "Requirement type", out RequirementType type, out createError) ||
                !Parser.TryParseFloat(requirementMaxScore, "Maximum score", out var maxScore, out createError) ||
                !Parser.TryParseFloat(requirementScore, "Score", out var scoreValue, out createError) ||
                Parser.IsNullOrWhiteSpace(requirementName, "Requirement name", out createError))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                await RequirementService.AddRequirementToSubject(guid, type, requirementName, maxScore, scoreValue);
                requirementName = string.Empty;
                requirementMaxScore = string.Empty;
                requirementScore = string.Empty;
            });
        }

        private async Task CreateStatisticGroup()
        {
            if (!Parser.TryParseGuid(statisticGroupSubjectId, "Subject ID", out Guid guid,out createError) ||
                !Parser.TryParseEnum(statisticGroupType, "Statistic group type", out GroupType type, out createError) ||
                !Parser.TryParseFloat(statisticGroupThreshold, "Threshold", out var threshold, out createError))
            {
                return;
            }

            await ExecuteCreate(async () =>
            {
                await RequirementService.CreateStatisticGroup(guid, type, threshold);
                statisticGroupThreshold = string.Empty;
            });
        }

        private async Task CreateGradeTable()
        {
            if (!Parser.TryParseGuid(gradeTableSubjectId, "Subject ID",out Guid guid, out createError))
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
                await RequirementService.CreateGradeTable(guid, values.Select(value => value!.Value).ToList());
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

                //await dsService.LoadTemplateProgramsAsync(userId);
                //programs = await dsService.GetTemplatePrograms();
                programs = dsService.Programs;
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
