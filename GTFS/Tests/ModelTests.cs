using Grade_tracking_for_scholarship;
using Grade_tracking_for_scholarship.Components.Pages;
using Grade_tracking_for_scholarship.Models.Tables;

namespace Tests
{
    [TestClass]
    public sealed class ModelTests
    {
        [TestMethod]
        public void LaunchTest()
        {
            Assert.IsTrue(true);
        }
        [TestMethod]
        public void ParseTest()
        {
            string testID = "01a1cdc0-362c-7d40-950c-e4e4040b4035";
            Parser.TryParseGuid(testID,"A",out Guid guid);
            Assert.AreEqual(guid,Guid.Parse(testID));
        }
        [TestMethod]
        public void UnsuccessfulParseTest()
        {
            string testID = "not a guid";
            Parser.TryParseGuid(testID,"A",out Guid guid,out string errorMessage);
            Assert.AreEqual(guid,new Guid());
            Assert.IsNotNull(errorMessage);
        }
        /// <summary>
        /// prog
        /// |s1
        /// | |sub1_1 : 10 , 5
        /// |
        /// |s2
        /// | |sub2_1 : 4  , 4 
        /// | |sub2_2 : 2  , 3
        /// |s3
        ///   |sub3_1 : 5  , -
        ///   |sub3_2 : 2  , 4
        /// </summary>
        /// <returns></returns>
        UniversityProgram CreateTestProgram()
        {
            StatisticGroup gradeTable = new();
            gradeTable.ValueList = new() {2,3,4,5};


            Semester s1 = new();
            Subject sub1_1 = new();
            sub1_1.Credit = 10;
            Requirement req = new();
            req.Result = 5;
            sub1_1.Requirements= new() { req};
            sub1_1.GradeTable = gradeTable;
            s1.Subjects = new() { sub1_1 };

            Semester s2 = new();
            Subject sub2_1 = new();
            sub2_1.Credit = 4;
            req = new();
            req.Result = 4;
            sub2_1.Requirements = new() { req };
            sub2_1.GradeTable = gradeTable;
            Subject sub2_2 = new();
            sub2_2.Credit = 2;
            req = new();
            req.Result = 3;
            sub2_2.Requirements = new() { req };
            sub2_2.GradeTable = gradeTable;
            s2.Subjects = new() { sub2_1, sub2_2 };

            Semester s3 = new();
            Subject sub3_1 = new();
            sub3_1.Credit = 5;
            req = new();
            req.Result = -1;
            sub3_1.Requirements = new() { req };
            sub3_1.GradeTable = gradeTable;
            Subject sub3_2 = new();
            sub3_2.Credit = 2;
            req = new();
            req.Result = 4;
            sub3_2.Requirements = new() { req };
            sub3_2.GradeTable = gradeTable;
            s3.Subjects = new() { sub3_1, sub3_2 };


            UniversityProgram prog = new();
            prog.Semesters = new() {s1,s2,s3 };
            return prog;
        }
        [TestMethod]
        public void TestProgramAverages()
        {
            UniversityProgram testProgram = CreateTestProgram();
            Assert.AreEqual(4.44f,testProgram.GetAccumulatedAverage(CalculationMetric.ACTUAL),0.01f);
            Assert.AreEqual((5 * 10 + 4 * 4 + 3 * 2 + 2 * 4)/30.0f,testProgram.GetAccumulatedCreditIndex(CalculationMetric.ACTUAL),0.01f);
        }
        [TestMethod]
        public void TestSemesterAverage()
        {
            Semester testSemester = CreateTestProgram().Semesters[1];
            Assert.IsNotNull(testSemester);
            Assert.IsNotNull(testSemester.Subjects);
            Assert.AreEqual(3.5f, testSemester.GetAverage(CalculationMetric.ACTUAL),0.01f);
            Assert.AreEqual((4*4+2*3)/6.0f, testSemester.GetWeightedAverage(CalculationMetric.ACTUAL));
        }
    }
}
