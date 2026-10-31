using Grade_tracking_for_scholarship.Models.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grade_tracking_for_scholarship.Services
{
    public class ProgramService : IProgramService
    {
        public Guid CreatProgram(string name)
        {
            throw new NotImplementedException();
        }

        public bool DeleteProgram(Guid programId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Semester> GetSemesters(Guid programId)
        {
            throw new NotImplementedException();
        }

        public void ModifyProgram(Guid programId, string newName)
        {
            throw new NotImplementedException();
        }
    }
}
