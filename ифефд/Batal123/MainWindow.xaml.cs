using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Batal123
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            // Пример массива
            int[,] array1 = {
            {1, 2, 3},
            {4, 5, 6}
        };

            int[,] array2 = {
            {7, 8, 9},
            {10, 11, 12}
        };

            OutputTextBox.Clear();

            // Обработка первого массива
            OutputTextBox.AppendText("Обработка массива 1:\n");
            ProcessArray(array1);

            // Обработка второго массива
            OutputTextBox.AppendText("Обработка массива 2:\n");
            ProcessArray(array2);
        }

        // Процедура обработки всего массива по строкам
        private void ProcessArray(int[,] array)
        {
            int rowCount = array.GetLength(0);
            for (int i = 0; i < rowCount; i++)
            {
                ProcessRow(array, i);
            }
        }

        // Процедура обработки текущей строки массива
        private void ProcessRow(int[,] array, int rowIndex)
        {
            int colCount = array.GetLength(1);
            StringBuilder sb = new StringBuilder();
            sb.Append($"Строка {rowIndex}: ");
            for (int j = 0; j < colCount; j++)
            {
                int element = array[rowIndex, j];

                // Здесь можно дополнительно делать условия или расчет
                sb.Append($"{element} ");
            }
            sb.AppendLine();
            OutputTextBox.AppendText(sb.ToString());
        }
    }
}