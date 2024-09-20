using Eto.Drawing;
using Eto.Forms;
using Rhino.NodeInCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommaTool
{
    internal class EtoFormItemImage : Eto.Forms.Dialog
    {
        private ImageView ImageView_Item;

        public EtoFormItemImage(ComaButton BBB, Command Item)
        {
            InitializeComponent();

            var loc = BBB.DropDown.Bounds.Location;
            var img = Item.Image;

            if (img != null)
            {
                var etoImage = new Bitmap(img); // Chuyển đổi từ System.Drawing.Image sang Eto.Drawing.Bitmap
                double ratio = (double)etoImage.Height / etoImage.Width;
                int max = loc.X - Grasshopper.Instances.DocumentEditor.Location.X - 10;
                int w = Math.Min(max, etoImage.Width);
                int h = (int)(w * ratio);
                loc.X -= w;

                Location = new Point(loc.X, loc.Y);
                ClientSize = new Size(w, h);

                ImageView_Item.Image = etoImage;
            }

            ShowModal();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ImageView_Item = new ImageView
            {
                Size = new Size(284, 261),
                Image = null // Hình ảnh sẽ được gán sau
            };

            Content = ImageView_Item;
            Resizable = false;
            Maximizable = false;
            Minimizable = false;
            ShowInTaskbar = false;
            WindowStyle = WindowStyle.None;

            // Đặt vị trí của cửa sổ
            Location = new Point(100, 100); // Thay đổi thành tọa độ mong muốn
        }
    }
}
