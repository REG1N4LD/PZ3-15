using GridButtonsOnLoad;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace PZ3
{
    public partial class PZ3 : Form
    {
        private object txtResut;

        public PZ3()
        {
            InitializeComponent();
            cmbFunction.Items.AddRange(new object[] { "sh(x)", "e^x", "2^x" });
            cmbFunction.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = Convert.ToInt32(txtI.Text);
            double x = Convert.ToDouble(txtX.Text);
            double f = 0;

            switch (cmbFunction.SelectedItem.ToString())
            {
                case "sh(x)": f = Math.Sinh(x); break;
                case "e^x": f = Math.Exp(x); break;
                case "2^x": f = Math.Pow(2, x); break;
            }

            double result;
            if (i % 2 != 0 && x > 0)
                result = i * Math.Sqrt(f);
            else if (i % 2 == 0 && x < 0)
                result = (i / 2.0) * Math.Sqrt(Math.Abs(f));
            else
                result = Math.Sqrt(Math.Abs(i * f));

            lblResult.Text = $"Результат: {result}";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            lblResult.Text = string.Empty;
        }

        private void пЗ4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ4 secondForm = new PZ4();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ5 secondForm = new PZ5();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ6 secondForm = new PZ6();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ7 secondForm = new PZ7();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ8ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ8 secondForm = new PZ8();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ11ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ11 secondForm = new PZ11();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ12ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ12 secondForm = new PZ12();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }

        private void пЗ13ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PZ13 secondForm = new PZ13();
            secondForm.FormClosed += (s, args) => Application.Exit();
            secondForm.Show();
        }
    }
}
