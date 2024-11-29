using System;
using System.Collections.Generic;
using System.Text;
using Emgu.CV.Structure;
using Emgu.CV;
using System.Drawing;
using System.Management.Instrumentation;
using System.Windows.Forms;
using Emgu.CV.ImgHash;
using System.Linq;
using Emgu.CV.XFeatures2D;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.InteropServices.ComTypes;
using static System.Net.Mime.MediaTypeNames;
using System.Web.UI.WebControls;
using Emgu.CV.Ocl;
using ResultsDLL;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;


namespace SS_OpenCV
{
    class ImageClass
    {

        public int Label { get; set; }
        public int Area { get; set; }
        public Rectangle BoundingRectangle { get; set; }
        public float FormFactor { get; set; }

        /// <summary>
        /// Image Negative using EmguCV library
        /// Slower method
        /// </summary>
        /// <param name="img">Image</param>
        public static void NegativeSlow(Image<Bgr, byte> img)
        {
            int x, y;

            Bgr aux;
            for (y = 0; y < img.Height; y++)
            {
                for (x = 0; x < img.Width; x++)
                {
                    // acesso pela biblioteca : mais lento 
                    aux = img[y, x];
                    img[y, x] = new Bgr(255 - aux.Blue, 255 - aux.Green, 255 - aux.Red);
                }
            }
        }
        ///TODO
        /// <summary>
        /// Image Negative using Direct memory acess
        /// Faster method
        /// </summary: ex1>
        /// <param name="img">Image</param>
        public static void Negative(Image<Bgr, byte> img)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image
                byte blue, green, red, gray;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.NChannels; // number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // alinhament bytes (padding)
                int x, y;

                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            //retrieve 3 colour components
                            blue = dataPtr[0];
                            green = dataPtr[1];
                            red = dataPtr[2];

                            ///convert to negative and store in the image
                            dataPtr[0] = (byte)(255 - blue);
                            dataPtr[1] = (byte)(255 - green);
                            dataPtr[2] = (byte)(255 - red);

                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }

        /// <summary>
        /// Convert to gray
        /// Direct access to memory - faster method
        /// </summary>
        /// <param name="img">image</param>
        public static void ConvertToGray(Image<Bgr, byte> img)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image
                byte blue, green, red, gray;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.NChannels; // number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // alinhament bytes (padding)
                int x, y;

                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            //retrieve 3 colour components
                            blue = dataPtr[0];
                            green = dataPtr[1];
                            red = dataPtr[2];

                            // convert to gray
                            gray = (byte)Math.Round(((int)blue + green + red) / 3.0);

                            // store in the image
                            dataPtr[0] = gray;
                            dataPtr[1] = gray;
                            dataPtr[2] = gray;

                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }

        /// <summary>
        /// Convert to gray
        /// Checking only red channel to  convert to grey
        /// </summary: ex2>
        /// <param name="img">image</param>
        public static void RedChannel(Image<Bgr, byte> img)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image
                byte red;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.NChannels; // number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // alinhament bytes (padding)
                int x, y;

                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            //retrieve red component
                            red = dataPtr[2];

                            // store in the image
                            dataPtr[0] = red;
                            dataPtr[1] = red;
                            dataPtr[2] = red;

                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }
        /// <summary>
        /// Convert to gray
        /// changing brigtness and contrast
        /// </summary: ex3>
        /// <param name="img">image</param>
        public static void BrightContrast(Image<Bgr, byte> img, int brilho, double contraste)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image

                byte blue, green, red;

                int width = m.Width;
                int height = m.Height;
                int nChan = m.NChannels; // number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // alinhament bytes (padding)
                int x, y;


                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            //retrieve 3 colour components
                            blue = dataPtr[0];
                            green = dataPtr[1];
                            red = dataPtr[2];

                            // process and store in the image
                            dataPtr[0] = (byte)(Math.Round(contraste * blue + brilho));
                            dataPtr[1] = (byte)(Math.Round(contraste * green + brilho));
                            dataPtr[2] = (byte)(Math.Round(contraste * red + brilho));


                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }
        public static void Rotation(Image<Bgr, byte> imgDestino, Image<Bgr, byte> imgOrigem, float angle)
        {

            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage mD = imgDestino.MIplImage;
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                MIplImage mO = imgOrigem.MIplImage;
                byte* dataPtrO = (byte*)mO.ImageData.ToPointer(); // Pointer to the image

                int widthstep = mO.WidthStep;
                int width = mO.Width;
                int height = mO.Height;
                int nChan = mO.NChannels; // number of channels - 3
                int padding = mO.WidthStep - mO.NChannels * mO.Width; // alinhament bytes (padding)
                int xO, yO;
                double cosAngle = Math.Cos(angle);
                double sinAngle = Math.Sin(angle);


                // obter apontador do inicio da imagem

                for (int yD = 0; yD < height; yD++)
                {
                    for (int xD = 0; xD < width; xD++)
                    {
                        xO = (int)Math.Round(((xD - (width / 2.0)) * cosAngle) - (((height / 2.0) - yD) * sinAngle) + (width / 2.0));
                        yO = (int)Math.Round((height / 2.0) - ((xD - (width / 2.0)) * sinAngle) - (((height / 2.0) - yD) * cosAngle));

                        // calcula endereço do pixel no ponto (x,y)
                        if (xO >= 0 && xO < width && yO >= 0 && yO < height)
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[0];
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[1];
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[2];
                        }
                        else
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = 0;
                        }

                    }
                }
            }
        }
        public static void Translation(Image<Bgr, byte> imgDestino, Image<Bgr, byte> imgOrigem, int dx, int dy)
        {

            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage mD = imgDestino.MIplImage;
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                MIplImage mO = imgOrigem.MIplImage;
                byte* dataPtrO = (byte*)mO.ImageData.ToPointer(); // Pointer to the image

                int widthstep = mO.WidthStep;
                int width = mO.Width;
                int height = mO.Height;
                int nChan = mO.NChannels; // number of channels - 3
                int padding = mO.WidthStep - mO.NChannels * mO.Width; // alinhament bytes (padding)
                int xO, yO;



                // obter apontador do inicio da imagem

                for (int yD = 0; yD < height; yD++)
                {
                    for (int xD = 0; xD < width; xD++)
                    {
                        xO = xD - dx;
                        yO = yD - dy;

                        // calcula endereço do pixel no ponto (x,y)
                        if (xO >= 0 && xO < width && yO >= 0 && yO < height)
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[0];
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[1];
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[2];
                        }
                        else
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = 0;
                        }

                    }
                }
            }
        }
        public static void Scale(Image<Bgr, byte> imgDestino, Image<Bgr, byte> imgOrigem, float scaleFactor)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage mD = imgDestino.MIplImage;
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                MIplImage mO = imgOrigem.MIplImage;
                byte* dataPtrO = (byte*)mO.ImageData.ToPointer(); // Pointer to the image

                int widthstep = mO.WidthStep;
                int width = mO.Width;
                int height = mO.Height;
                int nChan = mO.NChannels; // number of channels - 3
                int padding = mO.WidthStep - mO.NChannels * mO.Width; // alinhament bytes (padding)
                int xO, yO;



                // obter apontador do inicio da imagem

                for (int yD = 0; yD < height; yD++)
                {
                    for (int xD = 0; xD < width; xD++)
                    {
                        xO = (int)Math.Round(xD / scaleFactor);
                        yO = (int)Math.Round(yD / scaleFactor);

                        // calcula endereço do pixel no ponto (x,y)
                        if (xO >= 0 && xO < width && yO >= 0 && yO < height)
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[0];
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[1];
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[2];
                        }
                        else
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = 0;
                        }

                    }
                }
            }
        }
        public static void Scale_point_xy(Image<Bgr, byte> imgDestino, Image<Bgr, byte> imgOrigem, float scaleFactor, int centerX, int centerY)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage mD = imgDestino.MIplImage;
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                MIplImage mO = imgOrigem.MIplImage;
                byte* dataPtrO = (byte*)mO.ImageData.ToPointer(); // Pointer to the image

                int widthstep = mO.WidthStep;
                int width = mO.Width;
                int height = mO.Height;
                int nChan = mO.NChannels; // number of channels - 3
                int padding = mO.WidthStep - mO.NChannels * mO.Width; // alinhament bytes (padding)
                int xO, yO;



                // obter apontador do inicio da imagem

                for (int yD = 0; yD < height; yD++)
                {
                    for (int xD = 0; xD < width; xD++)
                    {
                        //first scale
                        xO = (int)Math.Round((xD / scaleFactor) - ((width / 2) / scaleFactor - centerX));
                        yO = (int)Math.Round((yD / scaleFactor) - ((height / 2) / scaleFactor - centerY));

                        // calcula endereço do pixel no ponto (x,y)
                        if (xO >= 0 && xO < width && yO >= 0 && yO < height)
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[0];
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[1];
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = (byte)(dataPtrO + yO * widthstep + xO * nChan)[2];
                        }
                        else
                        {
                            (dataPtrD + yD * widthstep + xD * nChan)[0] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[1] = 0;
                            (dataPtrD + yD * widthstep + xD * nChan)[2] = 0;
                        }
                    }
                }
            }
        }
        //Aula 3

        public static void Mean(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                // Create an auxiliary image with a padding border of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 2, height + 2); //a imagem aux fica (R+2)x(R+2) com uma border de 1 pixel
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 1, 1, 1, 1, Emgu.CV.CvEnum.BorderType.Replicate);

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to the auxiliary image

                MIplImage mD = imgDest.MIplImage; // pointer para imagem destino
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                int nChan = mAux.NChannels; // number of channels - 3
                int xAux, yAux, i, j;
                byte* pixelPtr;

                if (nChan == 3) // image in RGB
                {
                    for (yAux = 1; yAux < height + 1; yAux++)  //aqui acabamos em +1 porque height = imgOrig.Width e a imagem auxiliar é 2 pixeis maior em x e y (antes tava -1)
                                                               //also varivaies x e y - variaveis de seleção do pixel a alterar
                    {
                        for (xAux = 1; xAux < width + 1; xAux++)
                        {
                            int blue_sum = 0, green_sum = 0, red_sum = 0;

                            for (i = -1; i < 2; i++)  // varivaies j e i - variaveis de seleção do da matriz de pixeis para calcular a média
                            {
                                for (j = -1; j < 2; j++)
                                {
                                    pixelPtr = (dataPtrAux + (yAux + j) * mAux.WidthStep + (xAux + i) * nChan); //para não tar a repetir
                                    blue_sum += pixelPtr[0];
                                    green_sum += pixelPtr[1];
                                    red_sum += pixelPtr[2];
                                }
                            }
                            pixelPtr = dataPtrD + (yAux - 1) * mD.WidthStep + (xAux - 1) * nChan;
                            pixelPtr[0] = (byte)Math.Round(blue_sum / 9.0); //aqui fazemos -1 em x e y porque queremos começar da pos (0,0)
                            pixelPtr[1] = (byte)Math.Round(green_sum / 9.0); //na imagem destino e xAux e yAux começam em 1 
                            pixelPtr[2] = (byte)Math.Round(red_sum / 9.0);
                        }
                    }
                }
            }
        }


        public static void Mean_solutionB(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;

                // Create an auxiliary image with a padding border of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 2, height + 2);
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 1, 1, 1, 1, Emgu.CV.CvEnum.BorderType.Replicate);

                // Get pointers to the destination and auxiliary images
                MIplImage mD = imgDest.MIplImage;
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();  // Pointer to the destination image

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer();  // Pointer to the auxiliary image

                int widthstepAux = mAux.WidthStep; // Auxiliary image's width step (row stride)
                int widthstepD = mD.WidthStep;     // Destination image's width step
                int nChan = mAux.NChannels;        // Number of channels (should be 3 for RGB)
                int blue_sum, green_sum, red_sum;
                byte* pixelPtr, pixelPtrD, pixelPtrLeft, pixelPtrRight;

                int xAux, yAux, i;

                //até aqui é igual ao met A

                if (nChan == 3) // Image in RGB
                {
                    for (yAux = 1; yAux < height + 1; yAux++) // Start at 1 to account for the padding in auxiliary image (height = imgOrig.Width)
                    {
                        // Sum the first 3x3 neighborhood for the first pixel in the row
                        blue_sum = green_sum = red_sum = 0;

                        // Calculate the sum of the 3x3 neighborhood for the first pixel in the row
                        for (i = -1; i < 2; i++)  // Loop through the 3 rows (-1, 0, +1)
                        {
                            for (int j = -1; j < 2; j++)  // Loop through the 3 columns (-1, 0, +1)
                            {
                                pixelPtr = dataPtrAux + ((yAux + i) * widthstepAux) + ((1 + j) * nChan); //(1 + j) estamos a assumir x = 1 canto esquerdo

                                blue_sum += pixelPtr[0];   // Blue channel
                                green_sum += pixelPtr[1];  // Green channel
                                red_sum += pixelPtr[2];    // Red channel
                            }
                        }

                        // Set the pixel value for the first pixel in the row
                        pixelPtrD = dataPtrD + ((yAux - 1) * widthstepD) + (0 * nChan);  // First pixel (no padding in destination)
                        pixelPtrD[0] = (byte)Math.Round(blue_sum / 9.0);  // Blue channel mean
                        pixelPtrD[1] = (byte)Math.Round(green_sum / 9.0); // Green channel mean
                        pixelPtrD[2] = (byte)Math.Round(red_sum / 9.0);   // Red channel mean

                        // Now for the rest of the pixels in the row, use line duplication (reuse previously computed sums)
                        for (xAux = 2; xAux < width + 1; xAux++)  // Starting from the second pixel in the row
                        {
                            // Adjust sums by adding the new rightmost column and removing the leftmost column
                            for (i = -1; i < 2; i++)  // Process the 3 rows
                            {
                                // Subtract the leftmost pixel of the previous window
                                pixelPtrLeft = dataPtrAux + ((yAux + i) * widthstepAux) + ((xAux - 2) * nChan);
                                blue_sum -= pixelPtrLeft[0];
                                green_sum -= pixelPtrLeft[1];
                                red_sum -= pixelPtrLeft[2];

                                // Add the rightmost pixel of the current window
                                pixelPtrRight = dataPtrAux + ((yAux + i) * widthstepAux) + ((xAux + 1) * nChan); //alterado +1 tava mal
                                blue_sum += pixelPtrRight[0];
                                green_sum += pixelPtrRight[1];
                                red_sum += pixelPtrRight[2];
                            }

                            // Set the pixel value for the current pixel
                            pixelPtrD = dataPtrD + ((yAux - 1) * widthstepD) + ((xAux - 1) * nChan);  // Adjust for no padding in destination
                            pixelPtrD[0] = (byte)Math.Round(blue_sum / 9.0);  // Blue channel mean
                            pixelPtrD[1] = (byte)Math.Round(green_sum / 9.0); // Green channel mean
                            pixelPtrD[2] = (byte)Math.Round(red_sum / 9.0);   // Red channel mean
                        }
                    }
                }
            }
        }
        //NÃO TOU A CONSEGUIR :/
        public static void Mean_solutionC(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig, int size)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;

                // Create an auxiliary image with padding based on the size
                int pad = size / 2; // Half the filter size for padding
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 2 * pad, height + 2 * pad);
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, pad, pad, pad, pad, Emgu.CV.CvEnum.BorderType.Replicate);

                // Get pointers for the destination image
                MIplImage mD = imgDest.MIplImage;
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer(); // Pointer to destination image

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to auxiliary image

                int widthstepAux = mAux.WidthStep; // Width step for auxiliary image
                int widthstepD = mD.WidthStep;     // Width step for destination image
                int nChan = mAux.NChannels;        // Number of channels (3 for RGB)

                // Initialize sums
                int[] blueSums = new int[height + 2 * pad];
                int[] greenSums = new int[height + 2 * pad];
                int[] redSums = new int[height + 2 * pad];
                int[] counts = new int[height + 2 * pad];

                // Initialize the sums and counts for the first row
                for (int yAux = pad; yAux < height + pad; yAux++)
                {
                    // Initialize sums for the row
                    blueSums[yAux] = 0;
                    greenSums[yAux] = 0;
                    redSums[yAux] = 0;
                    counts[yAux] = size * size; // Total number of pixels in the box

                    // Calculate the sums for the filter window
                    for (int xAux = pad; xAux < pad + width; xAux++)
                    {
                        for (int i = -pad; i <= pad; i++)
                        {
                            byte* pixelPtr = dataPtrAux + ((yAux + i) * widthstepAux) + (xAux * nChan);
                            blueSums[yAux] += pixelPtr[0];
                            greenSums[yAux] += pixelPtr[1];
                            redSums[yAux] += pixelPtr[2];
                        }

                        // Store the mean values for the first pixel in the row
                        byte* pixelPtrD = dataPtrD + ((yAux - pad) * widthstepD) + ((xAux - pad) * nChan);
                        pixelPtrD[0] = (byte)(Math.Round(blueSums[yAux] / (double)counts[yAux]));
                        pixelPtrD[1] = (byte)(Math.Round(greenSums[yAux] / (double)counts[yAux]));
                        pixelPtrD[2] = (byte)(Math.Round(redSums[yAux] / (double)counts[yAux]));
                    }
                }

                // Now update the mean for the rest of the pixels in each row
                for (int yAux = pad; yAux < height + pad; yAux++)
                {
                    for (int xAux = pad + 1; xAux < width + pad; xAux++)
                    {
                        // Update the sums and counts for the current pixel
                        // Remove the leftmost column pixel (exiting pixel)
                        for (int i = -pad; i <= pad; i++)
                        {
                            byte* pixelPtrLeft = dataPtrAux + ((yAux + i) * widthstepAux) + ((xAux - pad - 1) * nChan);
                            blueSums[yAux] -= pixelPtrLeft[0];
                            greenSums[yAux] -= pixelPtrLeft[1];
                            redSums[yAux] -= pixelPtrLeft[2];
                        }

                        // Add the rightmost column pixel (entering pixel)
                        for (int i = -pad; i <= pad; i++)
                        {
                            byte* pixelPtrRight = dataPtrAux + ((yAux + i) * widthstepAux) + ((xAux + pad) * nChan);
                            blueSums[yAux] += pixelPtrRight[0];
                            greenSums[yAux] += pixelPtrRight[1];
                            redSums[yAux] += pixelPtrRight[2];
                        }

                        // Store the mean values for the current pixel
                        byte* pixelPtrD = dataPtrD + ((yAux - pad) * widthstepD) + ((xAux - pad) * nChan);
                        pixelPtrD[0] = (byte)(Math.Round(blueSums[yAux] / (double)counts[yAux]));
                        pixelPtrD[1] = (byte)(Math.Round(greenSums[yAux] / (double)counts[yAux]));
                        pixelPtrD[2] = (byte)(Math.Round(redSums[yAux] / (double)counts[yAux]));
                    }
                }
            }
        }

        //- Recebe a imagem a alterar, uma cópia da imagem, uma matrix 3x3 contendo os coeficientes,o peso e o offset

        public static void NonUniform(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig, float[,] matrix, float matrixWeight, float offset)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                // Create an auxiliary image with a padding border of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 2, height + 2); //a imagem aux fica (R+2)x(R+2) com uma border de 1 pixel
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 1, 1, 1, 1, Emgu.CV.CvEnum.BorderType.Replicate);

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to the auxiliary image

                MIplImage mD = imgDest.MIplImage; // pointer para imagem destino
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                int nChan = mAux.NChannels; // number of channels - 3
                int xAux, yAux, i, j;
                float blue_sum, green_sum, red_sum, blue, red, green;
                byte* pixelPtr;

                if (matrixWeight == 0)
                {
                    matrixWeight = 1;
                }

                if (nChan == 3) // image in RGB
                {
                    for (yAux = 1; yAux < height + 1; yAux++)  //aqui acabamos em +1 porque height = imgOrig.Width e a imagem auxiliar é 2 pixeis maior em x e y (antes tava -1)
                                                               //also varivaies x e y - variaveis de seleção do pixel a alterar
                    {
                        for (xAux = 1; xAux < width + 1; xAux++)
                        {
                            blue_sum = green_sum = red_sum = 0;

                            for (i = 0; i < 3; i++)  // varivaies j e i - variaveis de seleção do da matriz de pixeis para calcular a média
                            {
                                for (j = 0; j < 3; j++)
                                {
                                    pixelPtr = (dataPtrAux + (yAux + j - 1) * mAux.WidthStep + (xAux + i - 1) * nChan);


                                    //pixelPtr = (dataPtrAux + (yAux + j) * mAux.WidthStep + (xAux + i) * nChan); //para não tar a repetir
                                    blue_sum += matrix[i, j] * pixelPtr[0];
                                    green_sum += matrix[i, j] * pixelPtr[1];
                                    red_sum += matrix[i, j] * pixelPtr[2];
                                }
                            }
                            pixelPtr = dataPtrD + (yAux - 1) * mD.WidthStep + (xAux - 1) * nChan;

                            blue = (float)Math.Round(blue_sum / matrixWeight + offset);
                            green = (float)Math.Round(green_sum / matrixWeight + offset);
                            red = (float)Math.Round(red_sum / matrixWeight + offset);

                            blue = (blue > 255 ? 255 : (blue < 0 ? 0 : blue));
                            green = (green > 255 ? 255 : (green < 0 ? 0 : green));
                            red = (red > 255 ? 255 : (red < 0 ? 0 : red));

                            pixelPtr[0] = (byte)blue;
                            pixelPtr[1] = (byte)green;
                            pixelPtr[2] = (byte)red;
                        }
                    }
                }
            }
        }
        //<- Recebe a imagem a alterar e uma cópia da imagem
        public static void Sobel(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;
                // Create an auxiliary image with a padding border of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 2, height + 2);
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 1, 1, 1, 1, Emgu.CV.CvEnum.BorderType.Replicate);

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to the auxiliary image

                MIplImage mD = imgDest.MIplImage; // Pointer to destination image
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                int nChan = mAux.NChannels; // number of channels - 3 (BGR)

                int SxB, SxG, SxR, SyB, SyG, SyR;

                if (nChan == 3) // image in RGB
                {
                    for (int yAux = 1; yAux < height + 1; yAux++)  // Loop through the image
                    {
                        for (int xAux = 1; xAux < width + 1; xAux++)
                        {
                            // Initialize gradient values
                            SxB = SxG = SxR = 0;
                            SyB = SyG = SyR = 0;

                            // Apply Sobel kernels
                            for (int i = -1; i <= 1; i++)
                            {
                                for (int j = -1; j <= 1; j++)
                                {
                                    // Get pointer to the neighboring pixel
                                    byte* pixelPtr = dataPtrAux + (yAux + i) * mAux.WidthStep + (xAux + j) * nChan;

                                    // Sobel X kernel
                                    int kernelX = j * ((i == 0) ? 2 : 1); // Apply weight based on Sobel X
                                    SxB += kernelX * pixelPtr[0]; // Blue channel
                                    SxG += kernelX * pixelPtr[1]; // Green channel
                                    SxR += kernelX * pixelPtr[2]; // Red channel

                                    // Sobel Y kernel
                                    int kernelY = i * ((j == 0) ? 2 : 1); // Apply weight based on Sobel Y
                                    SyB += kernelY * pixelPtr[0]; // Blue channel
                                    SyG += kernelY * pixelPtr[1]; // Green channel
                                    SyR += kernelY * pixelPtr[2]; // Red channel
                                }
                            }

                            // Compute the gradient magnitude for each channel
                            byte blue = (byte)Math.Min(255, Math.Abs(SxB) + Math.Abs(SyB));
                            byte green = (byte)Math.Min(255, Math.Abs(SxG) + Math.Abs(SyG));
                            byte red = (byte)Math.Min(255, Math.Abs(SxR) + Math.Abs(SyR));

                            // Set the pixel in the destination image
                            byte* pixelDestPtr = dataPtrD + (yAux - 1) * mD.WidthStep + (xAux - 1) * nChan;
                            pixelDestPtr[0] = blue;   // Set blue channel
                            pixelDestPtr[1] = green;  // Set green channel
                            pixelDestPtr[2] = red;    // Set red channel
                        }
                    }
                }
            }
        }
        //- Recebe a imagem a alterar e uma cópia da imagem
        public static void Diferentiation(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;

                // Create an auxiliary image with a padding border of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 1, height + 1);
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 0, 1, 0, 1, Emgu.CV.CvEnum.BorderType.Replicate);

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to the auxiliary image

                MIplImage mD = imgDest.MIplImage; // Pointer to destination image
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                int nChan = mAux.NChannels; // number of channels - 3 (BGR)

                if (nChan == 3) // image in RGB
                {
                    for (int y = 0; y < height; y++)  // Loop through the image (excluding last row) //em vez de acabar em height -1 acaba em height pq padding 2x2
                    {
                        for (int x = 0; x < width; x++)  // Loop through the image (excluding last column)
                        {
                            // Compute the gradient for each color channel (Blue, Green, Red)
                            byte* pixelPtr = dataPtrAux + y * mAux.WidthStep + x * nChan;     // Pixel at (x, y)
                            byte* pixelRight = pixelPtr + nChan; // Pixel at (x+1, y)
                            byte* pixelBottom = pixelPtr + mAux.WidthStep; // Pixel at (x, y+1)

                            // Calculate the gradient in the x direction (|f(x, y) - f(x+1, y)|)
                            int DxB = Math.Abs(pixelPtr[0] - pixelRight[0]);  // Blue channel
                            int DxG = Math.Abs(pixelPtr[1] - pixelRight[1]);  // Green channel
                            int DxR = Math.Abs(pixelPtr[2] - pixelRight[2]);  // Red channel

                            // Calculate the gradient in the y direction (|f(x, y) - f(x, y+1)|)
                            int DyB = Math.Abs(pixelPtr[0] - pixelBottom[0]); // Blue channel
                            int DyG = Math.Abs(pixelPtr[1] - pixelBottom[1]); // Green channel
                            int DyR = Math.Abs(pixelPtr[2] - pixelBottom[2]); // Red channel

                            // Compute the gradient magnitude (sum of the x and y differences)
                            byte blue = (byte)Math.Min(255, DxB + DyB);
                            byte green = (byte)Math.Min(255, DxG + DyG);
                            byte red = (byte)Math.Min(255, DxR + DyR);

                            // Set the pixel in the destination image
                            byte* pixelDestPtr = dataPtrD + y * mD.WidthStep + x * nChan;
                            pixelDestPtr[0] = blue;   // Set blue channel
                            pixelDestPtr[1] = green;  // Set green channel
                            pixelDestPtr[2] = red;    // Set red channel
                        }
                    }
                }
            }
        }
        // Recebe a imagem a alterar e uma cópia da imagem
        public static void Roberts(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            unsafe
            {
                int width = imgOrig.Width;
                int height = imgOrig.Height;

                // Create an auxiliary image with a padding of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 1, height + 1);
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 0, 1, 0, 1, Emgu.CV.CvEnum.BorderType.Replicate);

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to padded auxiliary image

                MIplImage mD = imgDest.MIplImage; // Pointer to destination image
                byte* dataPtrD = (byte*)mD.ImageData.ToPointer();

                int nChan = mAux.NChannels; // number of channels - 3 (BGR)

                if (nChan == 3) // image in RGB
                {
                    // Loop through the original image size (ignoring padding)
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            // Get the pointer to the current pixel in the auxiliary image
                            byte* pixelPtr = dataPtrAux + (y * mAux.WidthStep) + (x * nChan);
                            byte* pixelBottomRight = pixelPtr + (mAux.WidthStep + nChan); // Pixel at (x+1, y+1)
                            byte* pixelRight = pixelPtr + nChan;    // Pixel at (x+1, y)
                            byte* pixelBottom = pixelPtr + mAux.WidthStep; // Pixel at (x, y+1)

                            // Calculate the first part of the gradient
                            int diff1B = Math.Abs(pixelPtr[0] - pixelBottomRight[0]); // Blue channel
                            int diff1G = Math.Abs(pixelPtr[1] - pixelBottomRight[1]); // Green channel
                            int diff1R = Math.Abs(pixelPtr[2] - pixelBottomRight[2]); // Red channel

                            // Calculate the second part of the gradient
                            int diff2B = Math.Abs(pixelRight[0] - pixelBottom[0]); // Blue channel
                            int diff2G = Math.Abs(pixelRight[1] - pixelBottom[1]); // Green channel
                            int diff2R = Math.Abs(pixelRight[2] - pixelBottom[2]); // Red channel

                            // Compute the total gradient
                            int totalB = Math.Min(255, diff1B + diff2B);
                            int totalG = Math.Min(255, diff1G + diff2G);
                            int totalR = Math.Min(255, diff1R + diff2R);

                            // Set the pixel in the destination image
                            byte* pixelDestPtr = dataPtrD + y * mD.WidthStep + x * nChan;
                            pixelDestPtr[0] = (byte)totalB;   // Set blue channel
                            pixelDestPtr[1] = (byte)totalG;   // Set green channel
                            pixelDestPtr[2] = (byte)totalR;   // Set red channel
                        }
                    }
                }
            }
        }

        //- Recebe a imagem a alterar e uma cópia da imagem
        public static void Median(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            // Apply a 3x3 median filter on the padded auxiliary image and store the result in imgDest
            CvInvoke.MedianBlur(imgOrig, imgDest, 3);

        }

        //- NÃO TÁ A FUNCIONAR
        public static void Median3D(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig)
        {
            int width = imgOrig.Width;
            int height = imgOrig.Height;

            unsafe
            {
                // Create an auxiliary image with a padding border of 1 pixel on all sides
                Image<Bgr, byte> imgAux = new Image<Bgr, byte>(width + 2, height + 2);
                CvInvoke.CopyMakeBorder(imgOrig, imgAux, 1, 1, 1, 1, Emgu.CV.CvEnum.BorderType.Replicate); // Border is replicated

                MIplImage mAux = imgAux.MIplImage;
                byte* dataPtrAux = (byte*)mAux.ImageData.ToPointer(); // Pointer to the auxiliary image

                MIplImage mDest = imgDest.MIplImage;
                byte* dataPtrDest = (byte*)mDest.ImageData.ToPointer(); // Pointer to the destination image

                int nChan = mAux.NChannels; // 3 channels (BGR)

                // Iterate through the image (excluding the padding border)
                for (int y = 1; y < height + 1; y++)
                {
                    for (int x = 1; x < width + 1; x++)
                    {
                        // Arrays to hold 3x3 neighborhood values for each channel
                        byte[] neighborhoodB = new byte[9];
                        byte[] neighborhoodG = new byte[9];
                        byte[] neighborhoodR = new byte[9];

                        int index = 0;

                        // Collect the neighborhood pixel values
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                byte* pixelPtr = dataPtrAux + ((y + dy) * (width + 2) + (x + dx)) * nChan;

                                neighborhoodB[index] = pixelPtr[0]; // Blue channel
                                neighborhoodG[index] = pixelPtr[1]; // Green channel
                                neighborhoodR[index] = pixelPtr[2]; // Red channel

                                index++;
                            }
                        }

                        // Now, compute total distances for each pixel in the neighborhood
                        double[] totalDistances = new double[9]; // Total distances for each neighborhood pixel

                        for (int i = 0; i < 9; i++)
                        {
                            totalDistances[i] = 0;

                            // Compare with all other pixels in the 3x3 neighborhood
                            for (int j = 0; j < 9; j++)
                            {
                                // Manhattan distance in RGB space
                                totalDistances[i] += Math.Abs(neighborhoodB[i] - neighborhoodB[j]) +
                                                     Math.Abs(neighborhoodG[i] - neighborhoodG[j]) +
                                                     Math.Abs(neighborhoodR[i] - neighborhoodR[j]);
                            }
                        }

                        // Find the pixel with the smallest total distance
                        int minIndex = 0;
                        double minDistance = totalDistances[0];

                        for (int i = 1; i < 9; i++)
                        {
                            if (totalDistances[i] < minDistance)
                            {
                                minDistance = totalDistances[i];
                                minIndex = i;
                            }
                        }

                        // Set the pixel with the smallest total distance as the median
                        byte* pixelDestPtr = dataPtrDest + ((y - 1) * width + (x - 1)) * nChan;
                        pixelDestPtr[0] = neighborhoodB[minIndex]; // Blue channel
                        pixelDestPtr[1] = neighborhoodG[minIndex]; // Green channel
                        pixelDestPtr[2] = neighborhoodR[minIndex]; // Red channel
                    }
                }
            }
        }
        //- Recebe a imagem a analisar
        //- Devolve o histograma

        public static int[] Histogram_Gray(Emgu.CV.Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage mAux = img.MIplImage;
                byte* dataPtr = (byte*)mAux.ImageData.ToPointer(); // Pointer to the image data

                // Get the width and height of the image
                int width = mAux.Width;
                int height = mAux.Height;

                int nChan = mAux.NChannels; // number of channels - 3
                int padding = mAux.WidthStep - mAux.NChannels * mAux.Width; // alignment bytes (padding)

                // Step 2: Create an array to store the histogram (256 levels for grayscale)
                int[] histogram = new int[256];

                byte blue, green, red, gray;

                // Traverse the image pixels
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        // Retrieve 3 color components
                        blue = dataPtr[0];
                        green = dataPtr[1];
                        red = dataPtr[2];

                        // convert to gray
                        gray = (byte)Math.Round(((int)blue + green + red) / 3.0);

                        // Increment the corresponding intensity level in the histogram
                        histogram[gray]++;

                        // Advance the pointer to the next pixel
                        dataPtr += nChan;
                    }
                    // At the end of the line, advance the pointer by the alignment bytes (padding)
                    dataPtr += padding;
                }

                // Step 4: Return the histogram
                return histogram;
            }
        }
        //- recebe a imagem a alterar e o valor de threshold
        public static void ConvertToBW(Emgu.CV.Image<Bgr, byte> img, int threshold)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image
                byte blue, green, red, gray;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.NChannels; // number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // alinhament bytes (padding)
                int x, y;

                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            //retrieve 3 colour components
                            blue = dataPtr[0];
                            green = dataPtr[1];
                            red = dataPtr[2];

                            // convert to gray
                            gray = (byte)Math.Round(((int)blue + green + red) / 3.0);

                            if (gray > threshold)
                            {
                                // store in the image
                                dataPtr[0] = dataPtr[1] = dataPtr[2] = 255;
                            }
                            else
                            {
                                dataPtr[0] = dataPtr[1] = dataPtr[2] = 0;
                            }

                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }

        public static void ConvertToBW_Otsu(Emgu.CV.Image<Bgr, byte> img)
        {
            unsafe
            {
                MIplImage mAux = img.MIplImage;
                byte* dataPtr = (byte*)mAux.ImageData.ToPointer(); // Pointer to the image data

                // Get the width and height of the image
                int width = mAux.Width;
                int height = mAux.Height;

                int nChan = mAux.NChannels; // number of channels - 3
                int padding = mAux.WidthStep - mAux.NChannels * mAux.Width; // alignment bytes (padding)

                // Step 2: Create an array to store the histogram (256 levels for grayscale)
                int[] histogram = Histogram_Gray(img);

                float numP = width * height;
                float sigma, u1 = 0, u2 = 0, sigmaxing = 0, q1, q2, q1i, q2i;
                int tmax = 0;

                for (int threshold = 1; threshold < 256; threshold++) {

                    q1i = q2i = q1 = q2 = 0;

                    for (int i = 0; i <= threshold; i++) {

                        q1 += histogram[i] / numP;
                        q1i += (histogram[i] * i) / numP;
                    }

                    for (int i = threshold; i < 255; i++)
                    {
                        q2 += histogram[i] / numP;
                        q2i += (histogram[i] * i) / numP;
                    }

                    u1 = q1i / q1;
                    u2 = q2i / q2;

                    sigma = (q1 * q2 * (float)Math.Pow(u1 - u2, 2));

                    if (sigma > sigmaxing)
                    {
                        sigmaxing = sigma;
                        tmax = threshold;
                    }
                }
                ConvertToBW(img, tmax);
            }
        }


        /// <summary>
        /// Sinal Reader
        /// </summary>
        /// <param name="imgDest">imagem de destino (cópia da original)</param>
        /// <param name="imgOrig">imagem original </param>
        /// <param name="level">nivel de dificuldade da imagem</param>
        /// <param name="sinalResult">Objecto resultado - lista de sinais e
        //respectivas informaçoes</param>
        public static void SinalReader(Image<Bgr, byte> imgDest, Image<Bgr, byte> imgOrig, int level, out Results sinalResult) {

            sinalResult = new Results();

            //Sinal creation
            Sinal sinal = new Sinal();
            sinal.sinalEnum = ResultsEnum.sinal_limite_velocidade;
            sinal.sinalRect = new Rectangle(10, 10, 200, 200);

            Digito digito0 = new Digito();
            digito0.digitoRect = new Rectangle(80, 30, 100, 40);
            digito0.digito = "0";
            sinal.digitos.Add(digito0);

            Digito digito1 = new Digito();
            digito1.digitoRect = new Rectangle(20, 30, 100, 40);
            digito1.digito = "1";
            sinal.digitos.Add(digito1);

            Digito digito2 = new Digito();
            digito2.digitoRect = new Rectangle(20, 30, 100, 40);
            digito2.digito = "2";
            sinal.digitos.Add(digito2);

            Digito digito5 = new Digito();
            digito5.digitoRect = new Rectangle(20, 30, 100, 40);
            digito5.digito = "5";
            sinal.digitos.Add(digito5);

            imgDest.Draw(sinal.sinalRect, new Bgr(Color.Green));

            // add sinal to results
            sinalResult.results.Add(sinal);

            if (level == 0) {

                //deteção de objetos com met componenetes ligados
                //imageDetect(imgOrig);

                //comparar imgDest com imagens de referencia

            }
            if (level == 1)
            {


                // Call the SignalDetect function and update the original image
                //imgOrig = SignalDetect(imgOrig);
                //deteção de objetos com met componenetes ligados
                //imageDetect(imgOrig);
                //comparar imgDest com imagens de referencia

            }
            //etc
        }




        public static Rectangle AddPadding(Rectangle rect, int padding, Size imageSize)
        {
            // Expand the rectangle by the padding amount
            Rectangle paddedRect = new Rectangle(
                x: Math.Max(rect.X - padding, 0), // Ensure X doesn't go out of bounds
                y: Math.Max(rect.Y - padding, 0), // Ensure Y doesn't go out of bounds
                width: Math.Min(rect.Width + 2 * padding, imageSize.Width - Math.Max(rect.X - padding, 0)), // Adjust width
                height: Math.Min(rect.Height + 2 * padding, imageSize.Height - Math.Max(rect.Y - padding, 0)) // Adjust height
            );

            return paddedRect;
        }


        public static Image<Bgr, byte> CropImage(Image<Bgr, byte> originalImage, Rectangle rect)
        {
            if (originalImage == null)
                throw new ArgumentNullException(nameof(originalImage));

            if (rect.IsEmpty || rect.X < 0 || rect.Y < 0 ||
                rect.Right > originalImage.Width || rect.Bottom > originalImage.Height)
                throw new ArgumentException("Rectangle is out of bounds of the original image.", nameof(rect));

            // Crop the region of interest
            return originalImage.GetSubRect(rect).Clone();
        }

        public static void SaturateRedOnly(Image<Bgr, byte> imgOrig)
        {
            unsafe
            {
                // Direct access to the image memory
                MIplImage m = imgOrig.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image data
                int width = imgOrig.Width;
                int height = imgOrig.Height;
                int nChan = m.NChannels; // Number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // Alignment bytes (padding)
                int x, y;

                if (nChan == 3) // Ensure image is in BGR format (3 channels)
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            byte* pixelPtr = dataPtr + y * m.WidthStep + x * nChan;

                            // Get the current values of the red, green, and blue channels
                            byte blue = pixelPtr[0];  // Blue channel is at index 0
                            byte green = pixelPtr[1]; // Green channel is at index 1
                            byte red = pixelPtr[2];   // Red channel is at index 2

                            // Check if green and blue channels are below 100 and the red channel is above 100
                            if (green < 65 && blue < 65 && red > 80)
                            {
                                // Increase the red channel's intensity (ensure it doesn't exceed 255)
                                red = (byte)Math.Min(255, red + 100); // You can adjust the value '50' for desired saturation
                                pixelPtr[2] = red; // Update the red channel
                            }

                            // Blue and Green channels remain unchanged
                            // No need to modify pixelPtr[0] or pixelPtr[1]
                        }
                    }
                }
            }
        }


        public static void IncreaseSaturation(Image<Bgr, byte> imgOrig, double saturationScale)
        {
            unsafe
            {
                MIplImage m = imgOrig.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image
                int width = imgOrig.Width;
                int height = imgOrig.Height;
                int nChan = m.NChannels; // Number of channels (3 for RGB)
                int padding = m.WidthStep - nChan * width; // Alignment bytes (padding)
                int x, y;

                if (nChan == 3) // Ensure the image is RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            // Get RGB values
                            byte blue = dataPtr[0];
                            byte green = dataPtr[1];
                            byte red = dataPtr[2];

                            // Convert RGB to HSV
                            double hue, saturation, value;
                            RgbToHsv(red, green, blue, out hue, out saturation, out value);

                            // Increase Saturation
                            saturation *= saturationScale; // Scale the saturation
                            if (saturation > 1.0) saturation = 1.0; // Clamp to 1.0

                            // Convert back to RGB
                            HsvToRgb(hue, saturation, value, out red, out green, out blue);

                            // Set the new RGB values
                            dataPtr[0] = blue;
                            dataPtr[1] = green;
                            dataPtr[2] = red;

                            // Advance the pointer to the next pixel
                            dataPtr += nChan;
                        }

                        // At the end of the line, advance the pointer by alignment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }

        // RGB to HSV conversion
        private static void RgbToHsv(byte r, byte g, byte b, out double hue, out double saturation, out double value)
        {
            double red = r / 255.0;
            double green = g / 255.0;
            double blue = b / 255.0;

            double max = Math.Max(red, Math.Max(green, blue));
            double min = Math.Min(red, Math.Min(green, blue));
            double delta = max - min;

            hue = 0.0;
            if (delta != 0)
            {
                if (max == red)
                    hue = (green - blue) / delta;
                else if (max == green)
                    hue = 2 + (blue - red) / delta;
                else
                    hue = 4 + (red - green) / delta;

                hue *= 60;
                if (hue < 0) hue += 360;
            }

            saturation = (max == 0) ? 0 : delta / max;
            value = max;
        }

        // HSV to RGB conversion
        private static void HsvToRgb(double hue, double saturation, double value, out byte r, out byte g, out byte b)
        {
            int i = (int)(hue / 60) % 6;
            double f = (hue / 60) - i;
            double p = value * (1 - saturation);
            double q = value * (1 - f * saturation);
            double t = value * (1 - (1 - f) * saturation);

            double red, green, blue;
            switch (i)
            {
                case 0: red = value; green = t; blue = p; break;
                case 1: red = q; green = value; blue = p; break;
                case 2: red = p; green = value; blue = t; break;
                case 3: red = p; green = q; blue = value; break;
                case 4: red = t; green = p; blue = value; break;
                default: red = value; green = p; blue = q; break;
            }

            r = (byte)(red * 255);
            g = (byte)(green * 255);
            b = (byte)(blue * 255);
        }

        public static void ConvertToBWRed(Emgu.CV.Image<Bgr, byte> img, int threshold)
        {
            unsafe
            {
                // Direct access to the image memory
                MIplImage m = img.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image data
                byte blue, green, red;

                int width = img.Width;
                int height = img.Height;
                int nChan = m.NChannels; // Number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // Alignment bytes (padding)
                int x, y;

                if (nChan == 3) // Ensure the image is in BGR format (3 channels)
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            // Retrieve the color components of the current pixel
                            blue = dataPtr[0];   // Blue channel is at index 0
                            green = dataPtr[1];  // Green channel is at index 1
                            red = dataPtr[2];    // Red channel is at index 2

                            // Check the red channel against the threshold
                            if ((blue + green) < 2)
                            {
                                dataPtr[0] = dataPtr[1] = dataPtr[2] = 255;
                            }
                            else
                            {
                                if (red / ((blue + green) / 2) > 2)
                                {
                                    // If the red channel is above the threshold, set the pixel to white
                                    dataPtr[0] = dataPtr[1] = dataPtr[2] = 0;  // Set blue, green, and red to 255 (white)
                                }
                                else
                                {
                                    // If the red channel is below the threshold, set the pixel to black
                                    dataPtr[0] = dataPtr[1] = dataPtr[2] = 255;  // Set blue, green, and red to 0 (black)
                                }
                            }
                            // Move to the next pixel (advance the pointer)
                            dataPtr += nChan;
                        }

                        // At the end of the line, advance the pointer by the alignment bytes (padding)
                        dataPtr += padding;
                    }
                }
            }
        }





public static void LabelConnectedComponents(Image<Bgr, byte> binaryImage)
        {
            int width = binaryImage.Width;
            int height = binaryImage.Height;
            int nextLabel = 1; // Start labeling connected components from 1.

            Dictionary<int, int> equivalences = new Dictionary<int, int>();

            unsafe
            {
                MIplImage mO = binaryImage.MIplImage;
                byte* dataPtr = (byte*)mO.ImageData.ToPointer();
                int widthStep = mO.WidthStep;
                int nChannels = mO.NChannels; // Number of channels (3 for BGR)

                // First pass: Assign provisional labels and record equivalences
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        byte* pixelPtr = dataPtr + y * widthStep + x * nChannels;

                        // Check if the pixel is black (0 in all channels)
                        if (pixelPtr[0] == 0 && pixelPtr[1] == 0 && pixelPtr[2] == 0) // Foreground pixel
                        {
                            byte leftLabel = (x > 0) ? (dataPtr + y * widthStep + (x - 1) * nChannels)[0] : (byte)255;
                            byte topLabel = (y > 0) ? (dataPtr + (y - 1) * widthStep + x * nChannels)[0] : (byte)255;

                            if (leftLabel == 255 && topLabel == 255) // Both neighbors are background
                            {
                                pixelPtr[0] = pixelPtr[1] = pixelPtr[2] = (byte)nextLabel++; // Assign a new label to all channels
                            }
                            else if (leftLabel != 255 && topLabel == 255) // Only left is labeled
                            {
                                pixelPtr[0] = pixelPtr[1] = pixelPtr[2] = leftLabel; // Use the left label
                            }
                            else if (leftLabel == 255 && topLabel != 255) // Only top is labeled
                            {
                                pixelPtr[0] = pixelPtr[1] = pixelPtr[2] = topLabel; // Use the top label
                            }
                            else // Both left and top are labeled
                            {
                                byte minLabel = Math.Min(leftLabel, topLabel);
                                pixelPtr[0] = pixelPtr[1] = pixelPtr[2] = minLabel; // Assign the smaller label

                                if (leftLabel != topLabel)
                                {
                                    // Record equivalence between left and top labels
                                    if (!equivalences.ContainsKey(leftLabel))
                                        equivalences[leftLabel] = leftLabel;

                                    if (!equivalences.ContainsKey(topLabel))
                                        equivalences[topLabel] = topLabel;

                                    int rootLeft = FindRoot(equivalences, leftLabel);
                                    int rootTop = FindRoot(equivalences, topLabel);

                                    if (rootLeft != rootTop)
                                        equivalences[rootTop] = rootLeft;
                                }
                            }
                        }
                    }
                }

                // Second pass: Resolve equivalences
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        byte* pixelPtr = dataPtr + y * widthStep + x * nChannels;

                        // Check if the pixel is labeled (not white or background)
                        if (pixelPtr[0] != 255 && pixelPtr[0] != 0)
                        {
                            int rootLabel = FindRoot(equivalences, pixelPtr[0]);
                            pixelPtr[0] = pixelPtr[1] = pixelPtr[2] = (byte)rootLabel; // Update all channels
                        }
                    }
                }
            }
        }

        private static int FindRoot(Dictionary<int, int> equivalences, int label)
        {
            while (equivalences.ContainsKey(label) && equivalences[label] != label)
            {
                label = equivalences[label];
            }
            return label;
        }
        

        public static Rectangle GetValidBoundingRectangle(Image<Bgr, byte> labeledImage,int minAreaThreshold,float formFactorTolerance)
        {
            int width = labeledImage.Width;
            int height = labeledImage.Height;
            Size size = new Size(width, height);

            Rectangle? validBoundingRectangle = null;  // Nullable Rectangle to store the best match
            int largestArea = 0;

            unsafe
            {
                MIplImage mO = labeledImage.MIplImage;
                byte* dataPtr = (byte*)mO.ImageData.ToPointer();
                int widthStep = mO.WidthStep;
                int nChannels = mO.NChannels;

                // Dictionary to store label data: (Area, BoundingRectangle)
                Dictionary<int, (int Area, Rectangle BoundingRectangle)> components =
                    new Dictionary<int, (int, Rectangle)>();

                // Traverse the labeled image to extract properties
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        byte* pixelPtr = dataPtr + y * widthStep + x * nChannels;

                        // Check if the pixel is labeled (not white or background)
                        if (pixelPtr[0] != 255 && pixelPtr[0] != 0)
                        {
                            int label = pixelPtr[0]; // All channels have the same label value

                            if (!components.ContainsKey(label))
                            {
                                // Initialize a new component with the current pixel
                                components[label] = (0, new Rectangle(x, y, 1, 1));
                            }

                            // Update area
                            var (area, rect) = components[label];
                            area++;

                            // Update bounding rectangle
                            rect = Rectangle.FromLTRB(
                                Math.Min(rect.Left, x),
                                Math.Min(rect.Top, y),
                                Math.Max(rect.Right, x + 1),
                                Math.Max(rect.Bottom, y + 1)
                            );

                            components[label] = (area, rect);
                        }
                    }
                }

                // Loop through components to find the valid rectangle with largest area
                foreach (var kvp in components)
                {
                    int label = kvp.Key;
                    int area = kvp.Value.Area;
                    Rectangle rect = kvp.Value.BoundingRectangle;

                    // Calculate form factor
                    float formFactor = (float)rect.Width / rect.Height;

                    // Check area and form factor constraints
                    if (area > minAreaThreshold &&
                        Math.Abs(formFactor - 1.0f) <= formFactorTolerance)
                    {
                        // If the component is valid and has a larger area than the previous best, update the result
                        if (area > largestArea)
                        {
                            validBoundingRectangle = rect;
                            largestArea = area;
                        }
                    }
                }
            }

            // Return the valid rectangle or a default empty rectangle if no valid component is found
            validBoundingRectangle = AddPadding((Rectangle)validBoundingRectangle, -20, size);
            return validBoundingRectangle ?? Rectangle.Empty;
        }




        public static void SeparateNumbers(Image<Bgr, byte> imgOrig)
        {
            // Get the dimensions of the original image
            int width = imgOrig.Width;
            int height = imgOrig.Height;

            // Calculate the middle of the x-axis
            int midX = width / 2;

            // Crop the left and right halves of the image
            var leftHalf = imgOrig.Copy(new System.Drawing.Rectangle(0, 0, midX, height));
            var rightHalf = imgOrig.Copy(new System.Drawing.Rectangle(midX, 0, width - midX, height));

            // Resize the halves to focus on the digits
            var resizedLeft   = ResizeToDigit(leftHalf);
            var resizedRight  = ResizeToDigit(rightHalf);

            // Display the resulting images
            CvInvoke.Imshow("Left Digit", resizedLeft);
            CvInvoke.Imshow("Right Digit", resizedRight);
          

            // Wait for a key press to close the windows
            CvInvoke.WaitKey(0);
        }


        //NAO TÁ A DAR
        private static Image<Bgr, byte> ResizeToDigit(Image<Bgr, byte> halfImage)
        {
            unsafe
            {
                // direct access to the image memory(sequencial)
                // direcion top left -> bottom right

                MIplImage m = halfImage.MIplImage;
                byte* dataPtr = (byte*)m.ImageData.ToPointer(); // Pointer to the image
                //byte blue, green, red, gray;
                int width = halfImage.Width;
                
                int height = halfImage.Height;
                int top = height, left = width, right = 0, bottom = 0;
                int nChan = m.NChannels; // number of channels - 3
                int padding = m.WidthStep - m.NChannels * m.Width; // alinhament bytes (padding)
                int x, y;

                if (nChan == 3) // image in RGB
                {
                    for (y = 0; y < height; y++)
                    {
                        for (x = 0; x < width; x++)
                        {
                            if (dataPtr[0] < 255)
                            {
                                if (y < top)
                                    top = y;
                                if (x < left) 
                                    left = x;
                                if (x > right)
                                    right = x;
                                if (y > bottom) 
                                    bottom = y;
                            }
                            // advance the pointer to the next pixel
                            dataPtr += nChan;
                        }
                        //at the end of the line advance the pointer by the aligment bytes (padding)
                        dataPtr += padding;
                    }
                }
                Rectangle digit = new System.Drawing.Rectangle(left, top, (right - left), (bottom - top));
                //halfImage.Draw(digit, new Bgr(Color.Green), 3);
                //CvInvoke.Imshow("Digit Detect", halfImage);

                //CropImage(Image<Bgr, byte> originalImage, Rectangle rect)
                return CropImage(halfImage, digit);
            }
            
        }






    }
}
   