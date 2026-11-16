using Grade_tracking_for_scholarship;

namespace Tests
{
    [TestClass]
    public sealed class Test1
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
    }
}
