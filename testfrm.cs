using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace wrestlingApp
{
    public partial class testfrm : Form
    {
        float f = 0F;
        public testfrm()
        {
            InitializeComponent();
        }

        private void testfrm_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
        private Bitmap Fade(Image img, float opacityvalue)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height);
            Graphics graphics = Graphics.FromImage(bmp);
            ColorMatrix colormatrix = new ColorMatrix { Matrix33 = opacityvalue };
            ImageAttributes imgAttribute = new ImageAttributes();
            imgAttribute.SetColorMatrix(colormatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(img, new Rectangle(MousePosition.X, MousePosition.Y, bmp.Width, bmp.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttribute);
            graphics.Dispose();   // Releasing all resource used by graphics 
            return bmp;
        }
        private Bitmap Fade(string filepath, float opacityvalue)
        {
            Bitmap file = new Bitmap(filepath);
            Bitmap bmp = new Bitmap(file.Width, file.Height);
            Graphics graphics = Graphics.FromImage(bmp);
            ColorMatrix colormatrix = new ColorMatrix { Matrix33 = opacityvalue };
            ImageAttributes imgAttribute = new ImageAttributes();
            imgAttribute.SetColorMatrix(colormatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
            graphics.DrawImage(file, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, file.Width, file.Height, GraphicsUnit.Pixel, imgAttribute);
            graphics.Dispose();   // Releasing all resource used by graphics 
            return bmp;
        }

      
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            f = 0.5F;
            pictureBox1.Image = Fade("C:\\Users\\lmargey653\\OneDrive - C2k\\Year 13 SSD CA\\wrestlingApp\\wrestlingApp\\Resources\\Roman.png", f);
        }
    }
}
