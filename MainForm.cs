using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.UI;

namespace SS_OpenCV
{
    public partial class MainForm : Form
    {
        Image<Bgr, Byte> number1 = null;//resulting first digit
        Image<Bgr, Byte> number2 = null;//resulting second digit
        Image<Bgr, Byte> img = null; // working image
        Image<Bgr, Byte> imgUndo = null; // undo backup image - UNDO
        Image<Bgr, Byte> imgAux = null; // original image

        string title_bak = "";

        public MainForm()
        {
            InitializeComponent();
            title_bak = Text;
        }

        /// <summary>
        /// Opens a new image
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                img = new Image<Bgr, byte>(openFileDialog1.FileName);
                Text = title_bak + " [" +
                        openFileDialog1.FileName.Substring(openFileDialog1.FileName.LastIndexOf("\\") + 1) +
                        "]";
                imgUndo = img.Copy();
                ImageViewer.Image = img;
                ImageViewer.Refresh();
            }
        }

        /// <summary>
        /// Saves an image with a new name
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ImageViewer.Image.Save(saveFileDialog1.FileName);
            }
        }

        /// <summary>
        /// Closes the application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// restore last undo copy of the working image
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imgUndo == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor;
            img = imgUndo.Copy();

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        /// <summary>
        /// Change visualization mode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void autoZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // zoom
            if (autoZoomToolStripMenuItem.Checked)
            {
                ImageViewer.SizeMode = PictureBoxSizeMode.Zoom;
                ImageViewer.Dock = DockStyle.Fill;
            }
            else // with scroll bars
            {
                ImageViewer.Dock = DockStyle.None;
                ImageViewer.SizeMode = PictureBoxSizeMode.AutoSize;
            }
        }

        /// <summary>
        /// Show authors form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void autoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AuthorsForm form = new AuthorsForm();
            form.ShowDialog();
        }

        /// <summary>
        /// Calculate the image negative
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void negativeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();

            ImageClass.Negative(img);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        /// <summary>
        /// Call image convertion to gray scale
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();

            ImageClass.ConvertToGray(img);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        /// <summary>
        /// Call automated image processing check
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void evalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EvalForm eval = new EvalForm();
            eval.ShowDialog();

        }

        private void ImageViewer_MouseMove(object sender, MouseEventArgs e)
        {
            int aux_x = 0;
            int aux_y = 0;
            if (ImageViewer.SizeMode == PictureBoxSizeMode.Zoom)
            {
                aux_x = (int)(e.X / ImageViewer.ZoomScale + ImageViewer.HorizontalScrollBar.Value * ImageViewer.ZoomScale);
                aux_y = (int)(e.Y / ImageViewer.ZoomScale + ImageViewer.VerticalScrollBar.Value * ImageViewer.ZoomScale);

            }
            else
            {
                aux_x = (int)(e.X / ImageViewer.ZoomScale + ImageViewer.HorizontalScrollBar.Value * ImageViewer.ZoomScale);
                aux_y = (int)(e.Y / ImageViewer.ZoomScale + ImageViewer.VerticalScrollBar.Value * ImageViewer.ZoomScale);
            }


            if (img != null && aux_y < img.Height && aux_x < img.Width)
                statusLabel.Text = "X:" + aux_x + "  Y:" + aux_y + " - BGR = (" + img.Data[aux_y, aux_x, 0] + "," + img.Data[aux_y, aux_x, 1] + "," + img.Data[aux_y, aux_x, 2] + ")";

        }

        private void brightnessAndContrastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();

            InputBox form1 = new InputBox("brilho? (entre 0 - 255)");
            form1.ShowDialog();
            int brilho = Convert.ToInt32(form1.ValueTextBox.Text);

            InputBox form2 = new InputBox("contraste? (entre 0 - 3)");
            form2.ShowDialog();
            double contraste = Convert.ToInt32(form2.ValueTextBox.Text);

            ImageClass.BrightContrast(img, brilho, contraste);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void nonUniformToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FilterForm ff = new FilterForm();

            if (ff.ShowDialog() == DialogResult.OK)
            {
                //ff.matrix;
            }
        }
        private void histogramGrayToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (img == null) return;
            //Cursor = Cursors.WaitCursor;

            int[] hist = ImageClass.Histogram_Gray(img);

            histogramForm Hist = new histogramForm(hist);
            Hist.ShowDialog();
        }

        private void imageDetectToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //Image<Bgr, byte> imgDest;

            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();

            //imgDest = img.Copy();

            //ImageClass.imageDetect(img);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        private void dectedLvl1ToolStripMenuItem_Click(object sender, EventArgs e) //PRIMEIRA PARTE
        {
            //Image<Bgr, byte> imgDest;

            if (img == null) // verify if the image is already opened
                return;

            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();
            imgAux = img.Copy();

            //binarização com treshhold
            ImageClass.ConvertToBWRed(imgAux, 140);

            //algortimo de componenetes ligados
            ImageClass.LabelConnectedComponents(imgAux); //acho que tá a fazer mal

            //algortimo que dá o bounding rectangle do objeto maior e mais redondo
            Rectangle rect = ImageClass.GetValidBoundingRectangle(imgAux, 3000, 0.2f); //fator de forma > 0.8 e mais de 3k pixeis

            //cortar imagem original om retangulo
            img = ImageClass.CropImage(img, rect);

            //binarizacao normal
            ImageClass.ConvertToBW_Otsu(img);

            //algortimo de componenetes ligados
            ImageClass.LabelConnectedComponents(img);



            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen


            Cursor = Cursors.Default; // normal cursor 
        }

        private void isolateDigitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Image<Bgr, byte> imgDest;

            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();

            //imgDest = img.Copy();

            ImageClass.SeparateNumbers(img);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        private void saturateRedChannelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Image<Bgr, byte> imgDest;

            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();
            //imgOrig = img.Copy();


            //imgDest = img.Copy();

            //implementado com HSV
            //ImageClass.IncreaseSaturation(img, 6);

            //implementado só a verificar valores
            ImageClass.SaturateRedOnly(img);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        private void otsuRedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Image<Bgr, byte> imgDest;

            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();
            //imgOrig = img.Copy();

            //imgDest = img.Copy();

            //binarização com treshhold
            ImageClass.ConvertToBWRed(img, 140);

            ImageViewer.Image = img;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }

        private void signalDetectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Image<Bgr, byte> imgDest;

            if (img == null) // verify if the image is already opened
                return;
            Cursor = Cursors.WaitCursor; // clock cursor 

            //copy Undo Image
            imgUndo = img.Copy();

            //algortimo de componenetes ligados
            ImageClass.LabelConnectedComponents(img); //acho que tá a fazer mal


            //algortimo que dá o bounding rectangle do objeto maior e mais redondo
            //DESCOBRIR MELHORES TRESHOLDS
            Rectangle rect = ImageClass.GetValidBoundingRectangle(img,80,0.8f);
            //imgOrig.Draw(rect, new Bgr(Color.Green), 3);

            //imgOrig = ImageClass.CropImage(imgOrig,rect);

            //CvInvoke.Imshow("zoom no sinal", imgOrig);
            //ImageViewer.Image = imgOrig;
            ImageViewer.Refresh(); // refresh image on the screen

            Cursor = Cursors.Default; // normal cursor 
        }
    }
}