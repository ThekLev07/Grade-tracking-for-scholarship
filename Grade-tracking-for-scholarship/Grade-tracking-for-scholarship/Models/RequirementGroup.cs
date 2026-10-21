using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class SumRequirementGroup : IRequirementGroup
    {
        private float _treshold;
        private List<IRequirement> _reqs;
        public SumRequirementGroup(List<IRequirement> reqs,float treshold)
        {
            _reqs = reqs;
            _treshold = treshold;
        }
        public bool CheckSatisfaction(List<IRequirement> allReqs)
        {
            IEnumerable<IRequirement> intersect = allReqs.Where(
                areq => _reqs.Select((req,ind) => 
                req.Id).ToList().Contains(areq.Id));
            return intersect.Select((req,ind) => req.GetResults().Item1).Sum() >= _treshold;
        }
    }
    public class IndividualRequirementGroup : IRequirementGroup
    {
        private List<IRequirement> _reqs;
        public IndividualRequirementGroup(List<IRequirement> reqs)
        {
            _reqs = reqs;
        }
        public bool CheckSatisfaction(List<IRequirement> allReqs)
        {
            IEnumerable<IRequirement> intersect = allReqs.Where(
                areq => _reqs.Select((req, ind) =>
                req.Id).ToList().Contains(areq.Id));
            bool sufficient = true;
            foreach (IRequirement req in intersect) {
                IRequirement pair = _reqs.Where(r => r.Id == req.Id).FirstOrDefault(dummyReq);
                sufficient &= req.GetResults().Item1 > pair.GetResults().Item1;
            }
            return sufficient;
        }

        private static IRequirement dummyReq = new Exam(ExamTypes.MIXED, new ScoreResults(0, 0));//Used if no matching IDs are found does not contain valid data
    }

}
