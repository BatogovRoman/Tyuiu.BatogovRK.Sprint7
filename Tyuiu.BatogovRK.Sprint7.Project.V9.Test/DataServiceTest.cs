namespace Tyuiu.BatogovRK.Sprint7.Project.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string outputFile = @"C:\Final\DataSet.csv";
            FileInfo file = new FileInfo(outputFile);

            bool filesInf = file.Exists;

            bool wait = true;

            Assert.AreEqual(wait, filesInf);
        }
    }
}
