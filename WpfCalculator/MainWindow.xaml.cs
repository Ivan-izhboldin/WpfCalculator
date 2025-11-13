using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfCalculator
{
    public partial class MainWindow : Window
    {
        // Создаем экземпляр нашего "мозга"
        private readonly CalculatorLogic _logic;

        // Конструктор окна, тут все и начинается
        public MainWindow()
        {
            InitializeComponent();
            _logic = new CalculatorLogic(); // Инициализируем "мозг"
        }

        // Простой метод, чтобы обновлять текст на экране
        private void UpdateDisplay()
        {
            // Берем текст из "мозга" и показываем его в TextBox
            Display.Text = _logic.DisplayText;
        }

        // --- Обработчики событий ---

        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            // Выясняем, какая кнопка была нажата
            string number = (sender as Button).Content.ToString();

            // Говорим "мозгу" обработать эту цифру/точку
            _logic.ProcessNumber(number);

            // Обновляем экран
            UpdateDisplay();
        }

        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            string operation = (sender as Button).Content.ToString();
            _logic.ProcessOperation(operation);
            UpdateDisplay(); // На экране останется первое число
        }

        private void EqualsButton_Click(object sender, RoutedEventArgs e)
        {
            _logic.Calculate();
            UpdateDisplay();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            _logic.Clear();
            UpdateDisplay();
        }

        private void ClearEntryButton_Click(object sender, RoutedEventArgs e)
        {
            _logic.ClearEntry();
            UpdateDisplay();
        }

        // --- НОВЫЕ ОБРАБОТЧИКИ ---

        private void ChangeSignButton_Click(object sender, RoutedEventArgs e)
        {
            _logic.ChangeSign();
            UpdateDisplay();
        }

        private void PercentageButton_Click(object sender, RoutedEventArgs e)
        {
            _logic.CalculatePercentage();
            UpdateDisplay();
        }
    }
}