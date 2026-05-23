using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace PZ3
{
    public partial class PZ8 : Form
    {
        private int[,] a = new int[7, 7];
        public PZ8()
        {
            InitializeComponent();
            matrixGen.RowCount = 7;
            matrixGen.ColumnCount = 7;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            int i, j;
            for (i = 0; i < 7; i++) 
                for (j = 0; j < 7; j++)
                    a[i, j] = rand.Next(-50, 50);
            for (i = 0; i < 7; i++)
                for (j = 0; j < 7; j++);
                    matrixGen.Rows[i].Cells[j].Value = a[i, j].ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        private void PZ8_Load(object sender, EventArgs e)
        {
            
        }
    }
}
