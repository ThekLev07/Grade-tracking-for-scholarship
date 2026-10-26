using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class Subject
    {
        public Subject(string name, int creditCount)
        {
            Name = name;
            Id = name.GetHashCode();
            Completed = false;
            Credit = creditCount;
            _requirementGroups = new List<IRequirementGroup>();
            _requirements = new List<Requirement>();
        }

        public Subject(string name, int creditCount, List<IRequirementGroup> subReq):this(name, creditCount)
        {
            _requirementGroups = subReq;
        }

        public string Name { get; }
        public int Id { get; }
        public int Credit { get; }
        public bool Completed { get; set; }
        private List<IRequirementGroup> _requirementGroups;
        private List<Requirement> _requirements;
        public GradingTable GradingTable { get; private set; }

        public bool SetGradingTable(params float[] treshold)
        {
            GradingTable = new GradingTable(treshold.ToList());
            return true;
        }

        public List<IRequirementGroup> GetRequirementGroups()
        {
            return _requirementGroups;
        }

        public List<Requirement> GetRequirements()
        {
            return _requirements;
        }
        public bool AddRequirementGroup(params IRequirementGroup[] req)
        {
            _requirementGroups.AddRange(req);
            return true;
        }

        public bool RemoveRequirementGroup(params IRequirementGroup[] req)
        {
            foreach (IRequirementGroup r in req)
            {
                _requirementGroups.Remove(r);
            }
            return true;
        }

        public bool AddRequirement(params Requirement[] req)
        {
            _requirements.AddRange(req); 
            return true;
        }

        public bool RemoveRequirement(params Requirement[] req)
        {
            foreach (Requirement r in _requirements)
            {
                _requirements.Remove(r);
            }
            return true;
        }

        public bool AddScoreForRequirement(int reqId, float score)
        {
            Requirement r = _requirements.Where(req => req.Id == reqId).First();
            r.AddResult(score);
            return true;
        }

        public bool CheckSatisfaction()
        {
            bool canPass = true;
            foreach (IRequirementGroup r in _requirementGroups)
            {
                canPass &= r.CheckSatisfaction(_requirements);
            }
            return canPass;
        }
        public static bool operator== (Subject l, Subject r)
        {
            return l.Id == r.Id;
        }

        public static bool operator!= (Subject l, Subject r)
        {
            return l.Id != r.Id;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Subject sub)
            {
                return Id == sub.Id;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
