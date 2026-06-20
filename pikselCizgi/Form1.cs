using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pikselCizgi
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseDown += new MouseEventHandler(pictureBox1_MouseDown);
            pictureBox1.MouseMove += new MouseEventHandler(pictureBox1_MouseMove);
        }

        public class MetLine
        {
            Point p;
            Color c;
            MetLine sonraki;
            MetLine onceki;
            Color oc;
        }

        //#################################################################################

        int opt = 2;
        Point p1, p2;
        public void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            Point p = e.Location;      

            
            

            if (opt == 2)
            {
                p1 = p;
                opt--;
            }
            else
            {
                opt = 2;
              
            }
                     
            
        }

        //#################################################################################

        public void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            Point p2 = e.Location;
            if (opt == 1)
            {
                CizCizgi(p1, p2, pictureBox1); 
            }
 
        }

        //#################################################################################

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //#################################################################################

        public void CizCizgi(Point p1, Point p2,Control kont)
        {
            int x, y;
            x=Math.Abs(p1.X-p2.X);
            y = Math.Abs(p1.Y - p2.Y);

            Graphics g = kont.CreateGraphics();
            Bitmap b = new Bitmap(1, 1);
            b.SetPixel(0, 0, Color.Red);

            Point cP = new Point();

                cP.X = p1.X;
                cP.Y = p1.Y;

               if (y == 0)
               {
                        y = 1;
                }
                   if (x == 0)
               {
                        x = 1;
                }

            float artim = (float)y /(float) x;
            float deger = 0;

            int i = 0, j = 0;
            if (artim < 1)
            {
                while (cP.X != p2.X && cP.Y != p2.Y)
                {
                    g.DrawImage(b,cP);
                    deger += artim;

                    if (deger >= 1)
                    {
                        deger -= 1;
                        if (cP.Y <= p2.Y)
                        {
                            cP.Y++;
                        }
                        else
                        {
                            cP.Y--;
                        }
                    }

                    if (cP.X <= p2.X)
                    {
                        cP.X++;
                    }
                    else
                    {
                        cP.X--;
                    }

                }
            }
               
            else 
                {
                    artim = (float)x /(float) y;
                    while (cP.X != p2.X && cP.Y != p2.Y)
                    {
                        g.DrawImage(b, cP);
                        deger += artim;

                        if (deger >= 1)
                        {
                            deger -= 1;
                            if (cP.X <= p2.X)
                            {
                                cP.X++;
                            }
                            else
                            {
                                cP.X--;
                            }
                        }

                        if (cP.Y <= p2.Y)
                        {
                            cP.Y++;
                        }
                        else
                        {
                            cP.Y--;
                        }

                    }
                }
            

        }

        //#################################################################################

       
    }
}