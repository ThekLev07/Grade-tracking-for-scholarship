using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Grade_tracking_for_scholarship.Models
{
    public class GradingTable
    {
        private List<float> _gradingTreshold;

        public GradingTable(List<float> gTreshold)
        {
            _gradingTreshold = gTreshold;
        }

        public float CheckGrade(List<Requirement> reqs)
        {
            return 0;
        }
    }
}