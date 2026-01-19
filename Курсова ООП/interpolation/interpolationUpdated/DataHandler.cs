using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace interpolationUpdated
{
    public static class DataHandler
    {
        public static bool TryGetPoints(DataGridView dataPointsGrid, out double[] X, out double[] Y)
        {
            int n = dataPointsGrid.RowCount;
            X = new double[n];
            Y = new double[n];
            for (int i = 0; i < n; i++)
            {
                if (!ValidateCell(dataPointsGrid.Rows[i].Cells[0].Value, i, "X", out X[i])) return false;
                if (!ValidateCell(dataPointsGrid.Rows[i].Cells[1].Value, i, "Y", out Y[i])) return false;
            }
            if (X.Distinct().Count() != X.Length)
            {
                MessageBox.Show("Значення X повинні бути унікальними.");
                return false;
            }
            return true;
        }
        private static bool ValidateCell(object value, int row, string name, out double result)
        {
            result = 0;
            string text = value?.ToString().Replace(",", ".") ?? "";
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show($"Заповніть {name} у рядку {row + 1}.");
                return false;
            }
            if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                MessageBox.Show($"Некоректне число у {name}, рядок {row + 1}.");
                return false;
            }
            if (result < -100 || result > 100)
            {
                MessageBox.Show($"Значення {name} повинно бути в межах [-100; 100], рядок {row + 1}.");
                return false;
            }
            return true;
        }
    }
}