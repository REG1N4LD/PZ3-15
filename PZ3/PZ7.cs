using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PZ3
{
    public partial class PZ7 : Form
    {
        private int[] arr = new int[30];
        public PZ7()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (int val in arr)
            {
                if (val % 5 == 0)
                    sum += val;
            }
            listBoxResult.Items.Clear();
            listBoxResult.Items.Add($"Сумма элементов, кратных 5: ");
            listBoxResult.Items.Add($" {sum} ");
        }

        private void btnGen_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            listBoxSource.Items.Clear();
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(-100, 101);
                listBoxSource.Items.Add($"arr[{i}] = {arr[i]}");
            }
            listBoxResult.Items.Clear();
        }
    }
}
