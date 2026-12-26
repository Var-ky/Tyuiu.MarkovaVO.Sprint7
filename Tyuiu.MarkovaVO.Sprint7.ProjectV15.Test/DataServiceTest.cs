
using Tyuiu.MarkovaVO.Sprint7.ProjectV15.Lib;

namespace Tyuiu.MarkovaVO.Sprint7.ProjectV15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = Path.GetTempFileName();

            string[] lines = {
                "Шифр;Организация;ВидДоговора;Сумма;Выполнен",
                "D-001;ООО Ромашка;Поставка;150000;Да",
                "D-002;АО Вектор;Услуги;0,44;Нет"
            };
            File.WriteAllLines(path, lines);

            Contract[] res = ds.LoadFromFile(path);
            File.Delete(path);

            Assert.AreEqual(2, res.Length);
            Assert.AreEqual("D-001", res[0].Code);
            Assert.AreEqual(150000.0, res[0].Amount);
            Assert.IsTrue(res[0].IsCompleted);
            Assert.AreEqual(0.44, res[1].Amount);
            Assert.IsFalse(res[1].IsCompleted);
        }

        [TestMethod]
        public void ValidNumbersStatistics()
        {
            DataService ds = new DataService();
            double[] numbers = { 4, 10, -2, 8 };

            Assert.AreEqual(20.0, ds.GetSum(numbers));
            Assert.AreEqual(5.0, ds.GetAverage(numbers));
            Assert.AreEqual(-2.0, ds.GetMin(numbers));
            Assert.AreEqual(10.0, ds.GetMax(numbers));

            Assert.AreEqual(0.0, ds.GetAverage(new double[0]));
        }
    }
}
