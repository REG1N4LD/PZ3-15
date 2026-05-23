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
    public partial class PZ6 : Form
    {
        public PZ6()
        {
            InitializeComponent();

            listBoxStrings.Items.AddRange(new object[] {
                "ABCDEFG",
                "Привет, мир!",
                "1234567890",
                "C# программирование"
            });
            listBoxStrings.SelectedIndex = 0;
        }

        private void btnZapusk_Click(object sender, EventArgs e)
        {
            if (listBoxStrings.SelectedItem == null)
            {
                lblResult.Text = "Результат: (не выбрана строка)";
                return;
            }

            string original = listBoxStrings.SelectedItem.ToString();
            StringBuilder temp = new StringBuilder();
            for (int i = 1; i < original.Length; i += 2) 
            {
                temp.Append(original[i]);
            }
            char[] arr = temp.ToString().ToCharArray();
            Array.Reverse(arr);
            string result = new string(arr);

            lblResult.Text = $"Результат: {result}";
        }
    }
}
