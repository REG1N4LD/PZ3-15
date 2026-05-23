using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GridButtonsOnLoad
{
    public partial class PZ5 : Form
    {
        private const int ButtonWidth = 60;
        private const int ButtonHeight = 40;
        private const int GridRows = 4;    
        private const int GridCols = 4;   

        private List<Button> buttons = new List<Button>();
        private Panel panel;

        public PZ5()
        {
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Resize += PZ5_Resize;          
            this.Load += PZ5_Load;              

            panel = new Panel { Dock = DockStyle.Fill };
            this.Controls.Add(panel);
        }

        private void PZ5_Load(object sender, EventArgs e)
        {
            CreateButtons();
            ArrangeButtons();
        }

        private void CreateButtons()
        {
            for (int i = 0; i < GridRows; i++)
            {
                for (int j = 0; j < GridCols; j++)
                {
                    Button btn = new Button
                    {
                        Width = ButtonWidth,
                        Height = ButtonHeight,
                        Text = $"{i}",              
                        Tag = new System.Drawing.Point(j, i)
                    };
                    btn.Click += Btn_Click;
                    buttons.Add(btn);
                    panel.Controls.Add(btn);
                }
            }
        }

        private void ArrangeButtons()
        {
            if (buttons.Count == 0) return;

            int w = panel.ClientSize.Width;
            int h = panel.ClientSize.Height;

            double spaceX = (w - GridCols * ButtonWidth) / (double)(GridCols + 1);
            double spaceY = (h - GridRows * ButtonHeight) / (double)(GridRows + 1);

            if (spaceX < 0) spaceX = 0;
            if (spaceY < 0) spaceY = 0;

            for (int i = 0; i < GridRows; i++)
            {
                for (int j = 0; j < GridCols; j++)
                {
                    int index = i * GridCols + j;
                    int left = (int)(spaceX * (j + 1) + j * ButtonWidth);
                    int top = (int)(spaceY * (i + 1) + i * ButtonHeight);
                    buttons[index].Location = new System.Drawing.Point(left, top);
                }
            }
        }

        private void PZ5_Resize(object sender, EventArgs e)
        {
            ArrangeButtons();
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            MessageBox.Show($"Нажата кнопка {btn.Text}", "Информация");
        }
    }
}