using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class SumRequirementGroup : IRequirementGroup
    {
        private float _treshold;
        private List<int> _reqs;
        /// <summary>
        /// Initializes a new instance of the SumRequirementGroup class with the specified requirements and threshold.
        /// </summary>
        /// <param name="treshold">The threshold value for the group. (The sum of all "reqs" scores must be above this value for completion)</param>
        /// <param name="reqs">A list of Requirement Ids.</param>
        public SumRequirementGroup(float treshold, params int[] reqs)
        {
            _treshold = treshold;
            _reqs = reqs.ToList();
        }
        public bool CheckSatisfaction(List<Requirement> allReqs)
        {
            IEnumerable<Requirement> intersect = allReqs.Where(areq => _reqs.Contains(areq.Id));
            return intersect.Sum(req => req.GetResults()) >= _treshold;
        }
    }
    public class IndividualRequirementGroup : IRequirementGroup
    {
        private float _treshold;
        private List<int> _reqs;

        /// <summary>
        /// Initializes a new instance of the IndividualRequirementGroup class with the specified requirements and
        /// threshold.
        /// </summary>
        /// <param name="treshold">The threshold value for the group. (Each of the "reqs" scores must be above this value for completion)</param>
        /// <param name="reqs">A list of Requirement Ids.</param>
        public IndividualRequirementGroup(float treshold, params int[] reqs)
        {
            _reqs = reqs.ToList();
            _treshold = treshold;
        }
        public bool CheckSatisfaction(List<Requirement> allReqs)
        {
            IEnumerable<Requirement> intersect = allReqs.Where(areq => _reqs.Contains(areq.Id));
            return intersect.All(req => req.GetResults() >= _treshold);
        }
    }

}
