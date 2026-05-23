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
    public partial class PZ4 : Form
    {
        public PZ4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBoxResult.Items.Clear();

            CultureInfo ci = new CultureInfo("ru-RU");

            double x0 = double.Parse(txtX0.Text, ci);
            double xk = double.Parse(txtXk.Text, ci);
            double dx = double.Parse(txtDx.Text, ci);
            double d = double.Parse(txtD.Text, ci);

            for (double x = x0; (dx > 0 && x <= xk) || (dx < 0 && x >= xk); x += dx)
            {
                double y = Math.Pow(x, 4) + Math.Cos(2 + Math.Pow(x, 3) - d);
                listBoxResult.Items.Add($"x = {x.ToString("F3", ci)}   y = {y.ToString("F6", ci)}");
            }
        }
    }
}
