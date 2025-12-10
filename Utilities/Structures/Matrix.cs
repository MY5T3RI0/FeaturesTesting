namespace Utilities.Structures
{
    public class Matrix<T>
    {
        public IList<IList<T>> Values { get; set; } = new List<IList<T>>();

        public Matrix() { }

        public Matrix(Func<T> getItem, int rows = 10, int cols = 10)
        {
            FillMatrix(getItem, rows, cols);
        }

        public void FillMatrix(Func<T> getItem, int rows = 10, int cols = 10)
        {
            for (var i = 0; i < rows; i++)
            {
                Values[i] = new List<T>();

                for (var j = 0; j < cols; j++)
                    Values[i][j] = getItem();
            }
        }
    }
}
