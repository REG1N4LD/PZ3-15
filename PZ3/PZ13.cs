using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PZ3
{
    public partial class PZ13 : Form
    {
        public PZ13()
        {
            InitializeComponent();
        }

        private void PZ13_Load(object sender, EventArgs e)
        {

        }
        private double CalculateTerm(double x, int n)
        {
            double power = Math.Pow(x, n);
            double denominator = n + x;
            if (denominator == 0)
                throw new DivideByZeroException($"Знаменатель = 0 при n={n}, x={x}");
            return power / denominator;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            CultureInfo ci = new CultureInfo("ru-RU");
            double x;
            int N;

            if (!double.TryParse(txtX.Text, NumberStyles.Any, ci, out x))
            {
                MessageBox.Show("Введите корректное число x (разделитель – запятая).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtN.Text, out N) || N <= 0)
            {
                MessageBox.Show("Введите целое положительное число N.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            listBoxSteps.Items.Clear();
            double sum = 0;

            try
            {
                for (int n = 1; n <= N; n++)
                {
                    double term = CalculateTerm(x, n);
                    sum += term;
                    listBoxSteps.Items.Add($"n = {n,2}:  x^{n}/({n}+{x}) = {term.ToString("F6", ci)}");
                }
                lblResult.Text = $"Результат: S = {sum.ToString("F8", ci)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка вычислений", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
