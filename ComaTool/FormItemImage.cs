//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Comma.GH.Container
//{
//    public class FormItemImage : System.Windows.Forms.Form
//    {

//        public FormItemImage(ComaButton BBB, ToolStripMenuItem Item)
//        {
//            InitializeComponent();
//            Point loc = BBB.DropDown.Bounds.Location;
//            Image img = Item.Image;
//            double Ratio = (double)img.Height / img.Width;
//            int Max = loc.X - Grasshopper.Instances.DocumentEditor.Location.X - 10;
//            int w = Math.Min(Max, img.Width);
//            int h = (int)(w * Ratio);
//            loc.X -= w;
//            Location = loc;
//            Size = new Size(w, h);
//            PictureBox_Item.Image = img;
//            Show();
//        }

//        protected override void Dispose(bool disposing)
//        {
//            try
//            {
//                if (disposing && components != null)
//                {
//                    components.Dispose();
//                }
//            }
//            finally
//            {
//                base.Dispose(disposing);
//            }
//        }

//        private PictureBox PictureBox_Item;
//        private System.ComponentModel.IContainer components;

//        private void InitializeComponent()
//        {
//            this.PictureBox_Item = new System.Windows.Forms.PictureBox();
//            ((System.ComponentModel.ISupportInitialize)(this.PictureBox_Item)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // PictureBox_Item
//            // 
//            this.PictureBox_Item.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.PictureBox_Item.Location = new System.Drawing.Point(0, 0);
//            this.PictureBox_Item.Name = "PictureBox_Item";
//            this.PictureBox_Item.Size = new System.Drawing.Size(284, 261);
//            this.PictureBox_Item.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
//            this.PictureBox_Item.TabIndex = 0;
//            this.PictureBox_Item.TabStop = false;
//            // 
//            // FormItemImage
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(284, 261);
//            this.ControlBox = false;
//            this.Controls.Add(this.PictureBox_Item);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
//            this.Name = "FormItemImage";
//            this.ShowInTaskbar = false;
//            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
//            ((System.ComponentModel.ISupportInitialize)(this.PictureBox_Item)).EndInit();
//            this.ResumeLayout(false);

//        }

//    }
//}
