using System;
using System.Globalization;

namespace WpfCalculator
{
    // Это наш главный "мозг"
    // Он не знает о кнопках и окнах, он просто считает
    public class CalculatorLogic
    {
        // --- Поля для хранения состояния калькулятора ---

        // Первое число (то, что было до знака +)
        private double? _firstOperand = null;

        // Второе число (то, что после знака)
        private double? _secondOperand = null;

        // Какую операцию выбрали (+, -, *, /)
        private string _operation = null;

        // Флаг: мы сейчас вводим второе число? 
        private bool _isEnteringSecondNumber = false;

        // То, что пользователь видит на экране
        public string DisplayText { get; private set; } = "0";

        // --- Основные методы ---

        public void ProcessNumber(string number)
        {
            // Если на экране "Error", то надо все сбросить перед вводом нового числа
            if (DisplayText == "Error")
            {
                Clear();
            }

            // Если мы только что нажали +, -, * или /...
            if (_isEnteringSecondNumber)
            {
                // ...то новое число должно стереть старое
                DisplayText = number;
                _isEnteringSecondNumber = false;
            }
            else
            {
                // Защита от ввода "00000"
                if (DisplayText == "0" && number != ".")
                {
                    DisplayText = number;
                }
                // А вот "0." - можно
                else if (number == ".")
                {
                    // Защита от дурака - две точки в одном числе
                    if (!DisplayText.Contains("."))
                    {
                        DisplayText += ".";
                    }
                }
                else
                {
                    // Просто добавляем цифру в конец
                    DisplayText += number;
                }
            }
        }

        public void ProcessOperation(string op)
        {
            // Пытаемся превратить текст с экрана в число. 
            if (!double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
            {
                // Если на экране не число (например, "Error"), то ничего не делаем
                return;
            }

            // Если это первая операция в цепочке (типа "5 * ...")
            if (_firstOperand == null)
            {
                _firstOperand = currentNumber;
            }
            // Если мы делаем цепочку вычислений (типа "5 * 3 + ...")
            else
            {
                // Если мы не вводили второе число, а просто жмем операции подряд
                if (_isEnteringSecondNumber)
                {
                    _operation = op; // Просто меняем операцию
                    return;
                }

                _secondOperand = currentNumber;
                // Сначала выполняем предыдущую операцию ("5 * 3")
                Calculate();
                // ...и результат (15) становится новым первым операндом для "+"
                if (DisplayText != "Error") // Если при вычислении не было ошибки
                {
                    _firstOperand = double.Parse(DisplayText, CultureInfo.InvariantCulture);
                }
                else
                {
                    // Если была ошибка, то сбрасываем и не продолжаем
                    ResetState();
                    return;
                }
            }

            // Запоминаем новую операцию (+)
            _operation = op;
            // Готовимся к вводу второго числа
            _isEnteringSecondNumber = true;
        }

        public void Calculate()
        {
            // Если у нас нет операции или первого числа, то и считать нечего
            if (_operation == null || _firstOperand == null)
            {
                return;
            }

            // Если второе число не было введено явно (например, "5 * =")
            if (_secondOperand == null)
            {
                // ...то используем то, что на экране
                if (!double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
                {
                    return; // На экране мусор, уходим
                }
                _secondOperand = currentNumber;
            }

            double result = 0;

            // Используем значения, которые мы сохранили
            double val1 = _firstOperand.Value;
            double val2 = _secondOperand.Value;

            switch (_operation)
            {
                case "+":
                    result = val1 + val2;
                    break;
                case "-":
                    result = val1 - val2;
                    break;
                case "*":
                    result = val1 * val2;
                    break;
                case "/":
                    // Самая важная проверка!
                    if (val2 == 0)
                    {
                        DisplayText = "Error"; // Делить на ноль нельзя
                        ResetState(); // Сбрасываем все
                        return;
                    }
                    result = val1 / val2;
                    break;
            }

            // Показываем результат, снова с точкой
            DisplayText = result.ToString(CultureInfo.InvariantCulture);

            // Сбрасываем калькулятор для следующего вычисления
            _firstOperand = result;
            _secondOperand = null;
            _operation = null;
            _isEnteringSecondNumber = true;
        }

        public void ChangeSign()
        {
            if (DisplayText == "Error") return;

            // Используем InvariantCulture, чтобы правильно парсить числа с точкой
            if (double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
            {
                // Не меняем знак у нуля
                if (currentNumber != 0)
                {
                    DisplayText = (-currentNumber).ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        public void CalculatePercentage()
        {
            if (DisplayText == "Error") return;

            if (double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
            {
                // Например, 100 + 10% (это 10)
                if (_firstOperand != null && _operation != null)
                {
                    double percentageValue = _firstOperand.Value * (currentNumber / 100.0);
                    DisplayText = percentageValue.ToString(CultureInfo.InvariantCulture);
                    // Процент становится вторым операндом
                    _secondOperand = percentageValue;
                    // И сразу считаем (100 + 10)
                    Calculate();
                }
                else
                {
                    // Например, 50% = 0.5
                    DisplayText = (currentNumber / 100.0).ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        public void Clear()
        {
            DisplayText = "0";
            ResetState();
        }

        public void ClearEntry()
        {
            // Просто чистим экран. Операнды и операция в памяти остаются.
            DisplayText = "0";
            // Если мы вводили второе число, то флаг надо сбросить
            if (_isEnteringSecondNumber)
            {
                _isEnteringSecondNumber = false;
            }
        }

        // Внутренний метод для сброса "памяти"
        private void ResetState()
        {
            _firstOperand = null;
            _secondOperand = null;
            _operation = null;
            _isEnteringSecondNumber = false;
        }
    }
}