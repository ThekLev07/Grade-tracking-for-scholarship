using Grade_tracking_for_scholarship.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Services
{
    public class RequirementService : IRequirementService
    {
        public Guid CreateRequirement(RequirementType type, string name)
        {
            throw new NotImplementedException();
        }

        public bool DeleteRequirement(Guid requirementId)
        {
            throw new NotImplementedException();
        }

        public bool ModifyRequirement(Guid requirementId, RequirementType? type, string? name, float? maxScore, float? score, bool? isCompleted)
        {
            throw new NotImplementedException();
        }
    }
}
