//using Grade_tracking_for_scholarship.Models.Tables;

//namespace Grade_tracking_for_scholarship.Models
//{
//    public struct ProgramTemplate
//    {
//        public Guid Id { get; set; }
//        public string Name { get; set; }
//        public DateTime CreatedAt { get; set; }
//        public List<SemesterTemplate> Semesters { get; set; }

//        public ProgramTemplate(Guid id, string name, DateTime createdAt, List<SemesterTemplate> semesters)
//        {
//            Id = id;
//            Name = name;
//            CreatedAt = createdAt;
//            Semesters = semesters;
//        }
//    }

//    public struct SemesterTemplate
//    {
//        public Guid Id { get; set; }
//        public int Number { get; set; }
//        public DateTime CreatedAt { get; set; }
//        public List<SubjectTemplate> Subjects { get; set; }
//        public SemesterTemplate(Guid id, int number, DateTime createdAt, List<SubjectTemplate> subjects)
//        {
//            Id = id;
//            Number = number;
//            CreatedAt = createdAt;
//            Subjects = subjects;
//        }
//    }

//    public struct SubjectTemplate
//    {
//        public Guid Id { get; set; }
//        public string Name { get; set; }
//        public int CreditCount { get; set; }
//        public DateTime CreatedAt { get; set; }
//        public GradeTable GradeTable { get; set; }
//        public List<RequirementGroup> RequirementGroups { get; set; }
//        public List<RequirementTemplate> Requirements { get; set; }

//        public SubjectTemplate(Guid id, string name, DateTime createdAt, int creditCount, List<RequirementTemplate> requirements, List<RequirementGroup> requirementGroups)
//        {
//            Id = id;
//            Name = name;
//            CreatedAt = createdAt;
//            CreditCount = creditCount;
//            Requirements = requirements;
//            RequirementGroups = requirementGroups;
//        }
//    }

//    public struct RequirementTemplate
//    {
//        public Guid Id { get; set; }
//        public string Name { get; set; }
//        public DateTime CreatedAt { get; set; }
//        public RequirementType Type { get; set; }

//        public RequirementTemplate(Guid id, string name, DateTime createdAt, int order, RequirementType type)
//        {
//            Id = id;
//            Name = name;
//            CreatedAt = createdAt;
//            Type = type;
//        }
//    }

//    public struct GradeTable
//    {
//        public Guid Id { get; set; }
//        public List<float> GradeTresholds { get; set; }

//        public GradeTable(Guid id, List<float> gradeTresholds)
//        {
//            Id = id;
//            GradeTresholds = gradeTresholds;
//        }
//    }

//    public struct  RequirementGroup
//    {
//        public Guid Id { get; set; }
//        public List<Guid> RequirementIds { get; set; }
//        public float Treshold { get; set; }
//        public GroupType Type { get; set; }

//        public RequirementGroup(Guid id, List<Guid> requirementIds, float treshold, GroupType type)
//        {
//            Id = id;
//            RequirementIds = requirementIds;
//            Treshold = treshold;
//            if (type == GroupType.GRADETABLE)
//            {
//                throw new ArgumentException("GRADETABLE type is not allowed for RequirementGroup");
//            }
//            Type = type;
//        }
//    }
//}
