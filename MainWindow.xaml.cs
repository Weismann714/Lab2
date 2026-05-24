using System;
using System.Globalization;
using System.Windows;

namespace WpfExample2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int N = ParseInt(TextN.Text, "N");
                int K = ParseInt(TextK.Text, "K");
                double t = ParseDouble(TextT.Text, "t");
                double x = ParseDouble(TextX.Text, "x");
                double f = ParseDouble(TextF.Text, "f");
                double y = ParseDouble(TextY.Text, "y");

                if (N < 1 || K < 1)
                {
                    MessageBox.Show("Значения N и K должны быть целыми числами >= 1.",
                                    "Некорректные данные",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (t == 0.0)
                {
                    MessageBox.Show("Параметр t не может быть равен нулю (деление на t в знаменателе).",
                                    "Некорректные данные",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double Z = 0.0;
                for (int i = 1; i <= N; i++)
                {
                    double tPowI = Math.Pow(t, i);
                    double xPowI = Math.Pow(x, i);
                    for (int j = 1; j <= K; j++)
                    {
                        double fPowJ = Math.Pow(f, j);
                        double yPowJ = Math.Pow(y, j);
                        double numerator = tPowI * xPowI + fPowJ * yPowJ;
                        double denominator = t * i * j;
                        Z += numerator / denominator;
                    }
                }

                if (double.IsNaN(Z) || double.IsInfinity(Z))
                {
                    this.Title = "Ответ: ошибка вычисления";
                    ResultText.Text = "Результат не определён (NaN/∞). " +
                                      "Проверьте входные данные (например, отрицательное основание при дробной степени).";
                    return;
                }

                string formatted = Z.ToString("F6", CultureInfo.CurrentCulture);
                this.Title = "Ответ: " + formatted;
                ResultText.Text = $"Z = {formatted}";
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message,
                                "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Непредвиденная ошибка: " + ex.Message,
                                "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static int ParseInt(string text, string paramName)
        {
            var trimmed = text?.Trim() ?? "";
            if (int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.CurrentCulture, out int result) ||
                int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            throw new FormatException($"Значение «{paramName}» должно быть целым числом.");
        }

        private static double ParseDouble(string text, string paramName)
        {
            var trimmed = text?.Trim() ?? "";
            if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.CurrentCulture, out double result) ||
                double.TryParse(trimmed.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            throw new FormatException($"Значение «{paramName}» должно быть числом.");
        }
    }
}
