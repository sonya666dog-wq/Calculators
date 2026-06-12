using System;
using System.Windows;
using System.Windows.Controls;

namespace WPFCalculator1
{
    public partial class MainWindow : Window
    {
        private string currentInput = "0";
        private string previousInput = "";
        private string currentOperator = "";
        private bool isNewInput = true;
        private double memory = 0;

        public MainWindow()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Content.ToString();

            if (isNewInput)
            {
                currentInput = number;
                isNewInput = false;
            }
            else
            {
                currentInput += number;
            }

            UpdateDisplay();
        }

        private void PointButton_Click(object sender, RoutedEventArgs e)
        {
            if (!currentInput.Contains(","))
            {
                currentInput += ",";
                UpdateDisplay();
            }
        }

        private void OperatorButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string operatorClicked = button.Content.ToString();

            if (!string.IsNullOrEmpty(currentOperator) && !isNewInput)
            {
                Calculate();
            }

            previousInput = currentInput;
            currentOperator = operatorClicked;
            isNewInput = true;
        }

        private void EqualsButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(currentOperator))
            {
                Calculate();
                currentOperator = "";
                previousInput = "";
                isNewInput = true;
            }
        }

        private void Calculate()
        {
            double num1, num2, result = 0;

            if (double.TryParse(previousInput, out num1) && double.TryParse(currentInput, out num2))
            {
                switch (currentOperator)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            DisplayTextBox.Text = "Ошибка";
                            currentInput = "0";
                            return;
                        }
                        break;
                }

                currentInput = result.ToString();
                UpdateDisplay();
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            previousInput = "";
            currentOperator = "";
            isNewInput = true;
            UpdateDisplay();
        }

        private void ClearEntryButton_Click(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            isNewInput = true;
            UpdateDisplay();
        }

        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentInput.Length > 1 && currentInput != "Ошибка")
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                if (string.IsNullOrEmpty(currentInput))
                    currentInput = "0";
                UpdateDisplay();
            }
            else
            {
                currentInput = "0";
                UpdateDisplay();
            }
            isNewInput = false;
        }

        private void SqrtButton_Click(object sender, RoutedEventArgs e)
        {
            double num;
            if (double.TryParse(currentInput, out num) && num >= 0)
            {
                currentInput = Math.Sqrt(num).ToString();
                UpdateDisplay();
                isNewInput = true;
            }
            else
            {
                DisplayTextBox.Text = "Ошибка";
                currentInput = "0";
            }
        }

        private void MemoryButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            double num;

            switch (button.Content.ToString())
            {
                case "MC":
                    memory = 0;
                    break;
                case "M+":
                    if (double.TryParse(currentInput, out num))
                        memory += num;
                    break;
                case "M-":
                    if (double.TryParse(currentInput, out num))
                        memory -= num;
                    break;
                case "MR":
                    currentInput = memory.ToString();
                    UpdateDisplay();
                    isNewInput = true;
                    break;
                case "MS":
                    if (double.TryParse(currentInput, out num))
                        memory = num;
                    break;
            }
        }

        private void UpdateDisplay()
        {
            DisplayTextBox.Text = currentInput.Replace(",", ",");
        }
    }
}
