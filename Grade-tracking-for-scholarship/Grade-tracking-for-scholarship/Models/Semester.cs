using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class Semester
    {
        /// <summary>
        /// Creates a new semester
        /// </summary>
        /// <param name="year">Year of the Semester i.e. 2026/27/1 would be year=2026 fall=false, 2026/27/2 would be year=2026 fall=true</param>
        /// <param name="fall">Whether it is a fall semester i.e. 2026/27/1 would be year=2026 fall=false, 2026/27/2 would be year=2026 fall=true</param>
        /// <param name="number">Number of the Semester</param>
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
