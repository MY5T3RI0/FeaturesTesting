using Utilities.Tools;

namespace AlgorithmsTests
{
    [TestClass()]
    public class AlgorithmsTests
    {
        List<int> items = new List<int>();
        List<int> expected = new List<int>();

        [TestInitialize]
        public void TestInit()
        {
            items = CollectionHelper.GetRandArray(10000).ToList();
            var itemsCopy = new int[items.Count];
            items.CopyTo(itemsCopy);
            expected = itemsCopy.ToList();
            expected.Sort();
        }

        [TestMethod()]
        public void BaseSortTest()
        {
            items.Sort();

            CollectionAssert.AreEqual(expected, items);
        }

        [TestMethod()]
        public void BubleSortTest()
        {
            Algorithms.Algorithms.BubleSort(items);

            CollectionAssert.AreEqual(expected, items);
        }

        [TestMethod()]
        public void CoctailSortTest()
        {
            Algorithms.Algorithms.CoctailSort(items);

            CollectionAssert.AreEqual(expected, items);
        }

        [TestMethod()]
        public void GnomeSortTest()
        {
            Algorithms.Algorithms.GnomeSort(items);

            CollectionAssert.AreEqual(expected, items);
        }

        [TestMethod()]
        public void SelectionSortTest()
        {
            Algorithms.Algorithms.SelectionSort(items);

            CollectionAssert.AreEqual(expected, items);
        }

        [TestMethod()]
        public void InsertSortTest()
        {
            Algorithms.Algorithms.InsertSort(items);

            CollectionAssert.AreEqual(expected, items);
        }

        [TestMethod()]
        public void QuickSortTest()
        {
            Algorithms.Algorithms.QuickSort(items);

            CollectionAssert.AreEqual(expected, items);
        }
    }
}