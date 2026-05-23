using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PZ3
{
    public partial class PZ12 : Form
    {
        private Bitmap originalBitmap;   
        private Bitmap currentBitmap;
        private object source;


        public PZ12()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Изображения|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Image img = Image.FromFile(dlg.FileName);
                    originalBitmap = new Bitmap(img);
                    currentBitmap = new Bitmap(originalBitmap);
                    pictureBox1.Image = currentBitmap;
                    img.Dispose();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Нет изображения для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat fmt = ImageFormat.Png;
                    if (dlg.FilterIndex == 2) fmt = ImageFormat.Jpeg;
                    if (dlg.FilterIndex == 3) fmt = ImageFormat.Bmp;
                    currentBitmap.Save(dlg.FileName, fmt);
                }
            }
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            if (currentBitmap == null)
            {
                MessageBox.Show("Сначала откройте изображение.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int radius;
            if (!int.TryParse(txtRad.Text, out radius) || radius <= 0)
            {
                MessageBox.Show("Введите положительное целое число – радиус окружности.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bitmap result = ApplyCircleEffect(currentBitmap, radius);
            if (result != null)
            {
                currentBitmap = result;
                pictureBox1.Image = currentBitmap;
            }
        }

        private Bitmap ApplyCircleEffect(Bitmap source, int radius)
        {
            Bitmap newBitmap = new Bitmap(source.Width, source.Height);
            int centerX = source.Width / 2;
            int centerY = source.Height / 2;
            int radiusSq = radius * radius;

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    Color pixel = source.GetPixel(x, y);
                    int dx = x - centerX;
                    int dy = y - centerY;
                    bool inside = (dx * dx + dy * dy) <= radiusSq;

                    if (inside)
                    {
                        newBitmap.SetPixel(x, y, pixel);
                    }
                    else
                    {
                        int gray = (pixel.R + pixel.G + pixel.B) / 3;
                        Color grayColor = Color.FromArgb(pixel.A, gray, gray, gray);
                        newBitmap.SetPixel(x, y, grayColor);
                    }
                }
            }
            return newBitmap;
        }
    }
}
