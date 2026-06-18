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

namespace GasStation
{
    public partial class Form1 : Form
    {
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private double animationPercent1 = 0.05;
        private double animationPercent2 = 0.05;
        private double animationPercent3 = 0.05;

        private Image originalPumpImage;
        public Form1()
        {
            InitializeComponent();

            originalPumpImage = Column1.Image;
        }
        private Image RecolorImage(PictureBox pictureBox, double percent)
        {
            Bitmap bitmap = new Bitmap(
                pictureBox.Image,
                pictureBox.Width,
                pictureBox.Height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                ImageAttributes imageAttributes = new ImageAttributes();

                imageAttributes.SetRemapTable(CreateRecolorTable());

                Rectangle recolorRectangle =
                    CreateRecolorRectangle(bitmap, percent);

                Bitmap cutBitmap =
                    CutImage(bitmap, recolorRectangle);

                graphics.DrawImage(
                    cutBitmap,
                    recolorRectangle,
                    0,
                    0,
                    cutBitmap.Width,
                    cutBitmap.Height,
                    GraphicsUnit.Pixel,
                    imageAttributes);
            }

            return bitmap;
        }
        private ColorMap[] CreateRecolorTable()
        {
            ColorMap colorMap = new ColorMap();

            colorMap.OldColor = Color.Black;
            colorMap.NewColor = Color.Green;

            return new ColorMap[] { colorMap };
        }
        private Rectangle CreateRecolorRectangle(
            Bitmap bitmap,
            double percent)
        {
            int width = bitmap.Width;

            int height =
                (int)(bitmap.Height * percent);

            int x = 0;

            int y = bitmap.Height - height;

            return new Rectangle(x, y, width, height);
        }
        private Bitmap CutImage(
            Bitmap bitmap,
            Rectangle rectangle)
        {
            Bitmap result =
                new Bitmap(rectangle.Width, rectangle.Height);

            using (Graphics graphics =
                Graphics.FromImage(result))
            {
                graphics.DrawImage(
                    bitmap,
                    -rectangle.X,
                    -rectangle.Y);
            }

            return result;
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer3.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Column1.Image =
           RecolorImage(Column1, animationPercent1);

            animationPercent1 += 0.05;

            if (animationPercent1 >= 1)
            {
                timer1.Stop();

                animationPercent1 = 0.05;

                Column1.Image = originalPumpImage;

                MessageBox.Show("Колонка 1 е готова!");
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Column2.Image =
             RecolorImage(Column2, animationPercent2);

            animationPercent2 += 0.05;

            if (animationPercent2 >= 1)
            {
                timer2.Stop();

                animationPercent2 = 0.05;

                Column2.Image = originalPumpImage;

                MessageBox.Show("Колонка 2 е готова!");
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            Column3.Image =
           RecolorImage(Column3, animationPercent3);

            animationPercent3 += 0.05;

            if (animationPercent3 >= 1)
            {
                timer3.Stop();

                animationPercent3 = 0.05;

                Column3.Image = originalPumpImage;

                MessageBox.Show("Колонка 3 е готова!");
            }
        }
    }
}
