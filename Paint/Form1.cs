using System;
using System.Drawing;
using System.Windows.Forms;

namespace Paint
{
    public partial class Form1 : Form
    {
        Bitmap picture;           
        Graphics g;               
        Color color = Color.Black;
        int thickness = 2;
        bool drawing = false;
        Point point;              

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            picture = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(picture);
            g.Clear(Color.White);
            pictureBox1.Image = picture;
        }

        private void tool_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton button = (RadioButton)sender;
            if (!button.Checked) return;
            if (radioButton1.Checked) thickness = 2;
            if (radioButton2.Checked) thickness = 5;
            if (radioButton3.Checked) thickness = 10;
            toolStripStatusLabel2.Text = button.Text;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            drawing = true;
            point = e.Location;
            DrawBrush(e.Location);
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            toolStripStatusLabel1.Text = "X: " + e.X + "  Y: " + e.Y;
            if (drawing && e.Button == MouseButtons.Left)
                DrawBrush(e.Location);
        }

        private void DrawBrush(Point next)
        {
            if (radioButton4.Checked || radioButton5.Checked || radioButtonCircle.Checked)
                return;

            Pen pen = new Pen(color, thickness);
            if (radioButton6.Checked)
            {
                pen.Color = Color.White;
                pen.Width = 20;
            }

            g.DrawLine(pen, point, next);
            SolidBrush brush = new SolidBrush(pen.Color);
            g.FillEllipse(brush, next.X - pen.Width / 2, next.Y - pen.Width / 2,
                pen.Width, pen.Width);
            brush.Dispose();
            pen.Dispose();
            point = next;
            pictureBox1.Refresh();
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!drawing || e.Button != MouseButtons.Left) return;
            drawing = false;
            DrawBrush(e.Location);

            // Находим левый верхний угол и размер фигуры.
            int x = Math.Min(point.X, e.X);
            int y = Math.Min(point.Y, e.Y);
            int width = Math.Abs(e.X - point.X);
            int height = Math.Abs(e.Y - point.Y);
            if (width == 0 || height == 0) return;

            Pen pen = new Pen(color, thickness);
            if (radioButton4.Checked)
                g.DrawRectangle(pen, x, y, width, height);

            if (radioButton5.Checked)
            {
                g.DrawLine(pen, x + width / 2, y, x, y + height);
                g.DrawLine(pen, x, y + height, x + width, y + height);
                g.DrawLine(pen, x + width, y + height, x + width / 2, y);
            }

            if (radioButtonCircle.Checked)
            {
                int size = Math.Min(width, height);
                g.DrawEllipse(pen, x, y, size, size);
            }

            pen.Dispose();
            pictureBox1.Refresh();
        }

        private void pictureBox1_MouseCaptureChanged(object sender, EventArgs e)
        {
            if (!pictureBox1.Capture) drawing = false;
        }

        private void palette_Click(object sender, EventArgs e)
        {
            PictureBox square = (PictureBox)sender;
            color = square.BackColor;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = color;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
                color = colorDialog1.Color;
        }

        private void clear_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            pictureBox1.Refresh();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Картинка PNG|*.png";
            dialog.DefaultExt = "png";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    picture.Save(dialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                }
                catch
                {
                    MessageBox.Show("Не получилось сохранить файл.");
                }
            }
            dialog.Dispose();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            g.Dispose();
            picture.Dispose();
        }
    }
}
