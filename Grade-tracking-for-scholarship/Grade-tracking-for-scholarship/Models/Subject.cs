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
        }

        public Subject(string name, int creditCount, SubjectRequirements subReq):this(name, creditCount)
        {
            Requirements = subReq;
        }

        public string Name { get; }
        public int Id { get; }
        public int Credit { get; }
        public SubjectRequirements ?Requirements { get; private set; }
        public bool Completed { get; set; }

        public bool AddRequirement(SubjectRequirements requirement)
        {
            Requirements = requirement;
            return true;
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
