using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class SubjectRequirements
    {
        public SubjectRequirements() {
            _requirements = new();
        }
        public List<Exam> ?Exams { get; }
        //public List<Tasks> ? Tasks { get; }

        private List<IRequirementGroup> _requirements;

        public bool AddRequirement(IRequirementGroup req)
        {
            _requirements.Add(req);
            return true;
        }

        public bool RemoveRequirement(IRequirementGroup req)
        {
            _requirements.Remove(req);
            return true;
        }
    }
}
