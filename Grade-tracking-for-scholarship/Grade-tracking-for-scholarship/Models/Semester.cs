using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class Semester
    {
        public Semester(uint year, bool fall, UInt16 number)
        {
            Year = year;
            Fall = fall;
            Number = number;
            Subjects = new List<Subject>();
        }

        public uint Year { get;}
        public bool Fall { get;} //Whether Sprig or Fall of Selected Year
        public UInt16 Number { get; }
        public List<Subject> Subjects { get;}

        public bool AddNewSubject(Subject s)
        {
            if (!Subjects.Contains(s))
            {
                Subjects.Add(s);
                return true;
            }
            return false;
        }

        public bool RemoveSubject(Subject s)
        {
            if (Subjects.Contains(s))
            {
                Subjects.Remove(s);
                return true;
            }
            return false;
        }

        public float GetCreditIndex()
        {
            throw new NotImplementedException();
        }

        public float GetWeightedAverage()
        {
            throw new NotImplementedException();
        }

        public float GetNormalAverage()
        {
            throw new NotImplementedException();
        }

    }
}
