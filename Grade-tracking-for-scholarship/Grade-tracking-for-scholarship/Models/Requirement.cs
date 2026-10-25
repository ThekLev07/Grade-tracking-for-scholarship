using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public enum RequirementTypes
    {
        ORAL,
        WRITTEN,
        MIXED,
        TEST,
        TASK
    }

    public class Requirement : IEquatable<Requirement>
    {
        public Requirement(RequirementTypes examType, string name, int id = -1)
        {
            Name = name;
            ExamType = examType;
            _result = 0;
            _predictedResult = 0;
            if (id == -1)
            {
                Id = 1000; //From DB
            }
            else
            {
                Id = id;
            }
        }

        public RequirementTypes ExamType { get; }
        public DateTime ?Time { get; private set; }
        public int ?Duration { get; private set; }
        public string ?Location { get; private set; }
        public float MaxScore { get; private set; }
        public string Name { get; private set; }
        public int Id { get; private set;  }
        private float _result;
        private float _predictedResult;



        public void AddExamInfo(float maxScore, DateTime time = new DateTime(), int duration = 60,string location = "Unknown")
        {
            Time = time;
            Duration = duration;
            Location = location;
            MaxScore = maxScore;
        }

        public void AddResult(float res, bool prediction = false)
        {
            if (prediction)
            {
                _predictedResult = res;
            }
            else
            {
                _result = res;
            }
        }

        public float GetPredictedResults()
        {
            return _predictedResult;
        }

        public float GetResults()
        {
            return _result;
        }

        public bool Equals(Requirement? other)
        {
            if (ReferenceEquals(other, null))
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Requirement);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(Requirement? left, Requirement? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }

            return left.Id == right.Id;
        }

        public static bool operator !=(Requirement? left, Requirement? right)
        {
            return !(left == right);
        }
    }
}
