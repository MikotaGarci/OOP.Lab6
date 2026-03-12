using System;
using System.Windows.Forms;

namespace Lab06
{
    // 1. Головна форма 
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи існують елементи
            if (lblResult == null || lblStatus == null || textBoxX == null || textBoxE == null) return;

            lblResult.Text = "Результат: ";

            // Блок обробки виключень 
            try
            {
                double x = double.Parse(textBoxX.Text);
                double err = double.Parse(textBoxE.Text);

                if (err < 0)
                {
                    throw new ArgumentException("Похибка (E) не може бути від'ємною!");
                }

                // Створюємо структуру
                FuzzyNumber num = new FuzzyNumber(x, err);
                FuzzyNumber inverse = num.GetInverse();

                // Виводимо результат
                lblResult.Text = $"Результат: X = {Math.Round(inverse.X, 4)},  E = {Math.Round(inverse.E, 4)}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка вводу! Будь ласка, введіть коректні числа (не літери).", "Помилка формату", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка аргументу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FuzzyNumberException ex)
            {
                MessageBox.Show(ex.Message, "Математична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася невідома помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Виконується завжди
                lblStatus.Text = $"Статус: остання спроба обчислення о {DateTime.Now.ToLongTimeString()}";
            }
        }
    }

    // 2. Допоміжні класи та структури 

    // Клас власного виключення
    public class FuzzyNumberException : Exception
    {
        public FuzzyNumberException(string message) : base(message) { }
    }

    // Структура нечіткого числа
    public struct FuzzyNumber
    {
        public double X;
        public double E;

        public FuzzyNumber(double x, double e)
        {
            X = x;
            E = e;
        }

        public FuzzyNumber GetInverse()
        {
            if (X == 0)
            {
                throw new FuzzyNumberException("Значення X не може дорівнювати нулю! Неможливо обчислити зворотне число.");
            }
            return new FuzzyNumber(1 / X, E / (X * X));
        }
    }
}