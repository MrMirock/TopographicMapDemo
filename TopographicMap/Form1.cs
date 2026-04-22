using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace TopographicMap
{
    public partial class Form1 : Form
    {
        private double scale = 100.0;
        private double offsetX = 0;
        private double offsetY = 0;
        private bool isPanning = false;
        private Point lastMousePosition;
        private const double minScale = 20.0;
        private const double maxScale = 500.0;

        public Form1()
        {
            InitializeComponent();
            pictureBox.MouseWheel += pictureBox_MouseWheel;
        }

        private double SetTheFunction(double x, double y)
        {
            //встроить обращение к разделу Егора
            return Math.Sin(Math.Sqrt(x * x + y * y));
        }
        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
            int width = pictureBox.ClientSize.Width;
            int height = pictureBox.ClientSize.Height;
            if (width <= 0 || height <= 0)
            {
                return;
            }
            double[] zBuffer = new double[width * height];
            double minZ = double.MaxValue;
            double maxZ = double.MinValue;

            int index = 0;
            for(int y = 0; y < height; y++)
            {
                double worldY = (offsetY - y) / scale;
                for(int x = 0; x < width; x++)
                {
                    double worldX = (offsetX - x) / scale;
                    double z = SetTheFunction(worldX, worldY);
                    zBuffer[index] = z;
                    if(z < minZ)
                    {
                        minZ = z;
                    }
                    if (z > maxZ)
                    {
                        maxZ = z;
                    }
                    index++;
                }
            }

            if (maxZ - minZ < 1e-9) maxZ = minZ + 1.0;
            double range = maxZ - minZ;

            Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            int stride = bmpData.Stride;
            byte[] pixels = new byte[stride * height];

            index = 0;
            for (int y = 0; y < height; y++)
            {
                int rowOffset = y * stride;
                for (int x = 0; x < width; x++)
                {
                    double t = (zBuffer[index] - minZ) / range;
                    byte red = (byte)((1.0 - t) * 255);
                    byte green = (byte)(t * 255);

                    pixels[rowOffset + x * 3 + 0] = 0;     // B (синий) = 0
                    pixels[rowOffset + x * 3 + 1] = green;     // G (зелёный)
                    pixels[rowOffset + x * 3 + 2] = red;     // R (красный)
                    index++;
                }
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, pixels.Length);
            bmp.UnlockBits(bmpData);
            e.Graphics.DrawImage(bmp, 0, 0);
            bmp.Dispose();
        }

        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                isPanning = true;
                lastMousePosition = e.Location;
                pictureBox.Cursor = Cursors.SizeAll;
            }
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            double worldX = (e.X - offsetX) / scale;
            double worldY = (offsetY - e.Y) / scale;
            double z = SetTheFunction(worldX, worldY);
            toolStripStatusLabel1.Text = $"x: {worldX:F3}  y: {worldY:F3}  z: {z:F3}";

            if(isPanning)
            {
                offsetX += e.X - lastMousePosition.X;
                offsetY += e.Y - lastMousePosition.Y;
                lastMousePosition = e.Location;
                pictureBox.Invalidate();
            }
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                isPanning = false;
                pictureBox.Cursor = Cursors.Default;
            }
        }
        private void pictureBox_MouseWheel(object sender, MouseEventArgs e)
        {
            double factor = e.Delta > 0 ? 1.1 : 0.9;
            double newScale = scale * factor;
            if (newScale < minScale)
            {
                newScale = minScale;
            }
            if(newScale > maxScale)
            {
                newScale = maxScale;
            }
            if (Math.Abs(newScale - scale) < 0.001)
            {
                return;
            }
            double worldX = (e.X - offsetX) / scale;
            double worldY = (offsetY - e.Y) / scale;
            scale = newScale;
            offsetX = e.X - worldX * scale;
            offsetY = e.Y + worldY * scale;
            pictureBox.Invalidate();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            pictureBox.Invalidate();
        }
    }
}
