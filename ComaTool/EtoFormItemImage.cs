using Eto.Forms;
using Eto.Drawing;
using Grasshopper;
using System;
using System.IO;
using SD = System.Drawing; // Alias cho hệ tọa độ và ảnh của WinForms
using SWF = System.Windows.Forms; // Alias cho ToolStripMenuItem

namespace Comma.GH.Container
{
    // Kế thừa từ Eto.Forms.Form (Dành cho cửa sổ chạy song song, không khóa màn hình)
    public class EtoFormItemImage : Eto.Forms.Form
    {
        private ImageView PictureBox_Item;

        public EtoFormItemImage(ComaButton BBB, SWF.ToolStripMenuItem Item)
        {
            InitializeComponent();

            SD.Point loc = BBB.DropDown.Bounds.Location;
            SD.Image sdImg = Item.Image;

            if (sdImg != null)
            {
                // Tính toán kích thước và vị trí (giữ nguyên logic gốc của bạn)
                double ratio = (double)sdImg.Height / sdImg.Width;
                int max = loc.X - Instances.DocumentEditor.Location.X - 10;
                int w = Math.Min(max, sdImg.Width);
                int h = (int)(w * ratio);
                loc.X -= w;

                // Gán vị trí cho Eto Form (Convert từ SD.Point sang Eto.Drawing.Point)
                this.Location = new Point(loc.X, loc.Y);

                // Dùng ClientSize thay vì Size để hình ảnh ôm khít mép cửa sổ
                this.ClientSize = new Size(w, h);

                // Chuyển đổi và nạp ảnh vào
                PictureBox_Item.Image = ConvertToEtoImage(sdImg);
            }

            // Hiển thị Form (Non-modal)
            this.Show();
        }

        private void InitializeComponent()
        {
            // Thiết lập phong cách Form y hệt Fixed3D và ControlBox = False
            this.WindowStyle = WindowStyle.None; // Ẩn hoàn toàn thanh Title (Viền trên)
            this.ShowInTaskbar = false;
            this.Topmost = true; // Giúp ảnh preview luôn đè lên canvas

            // Mẹo giả lập viền mỏng (Fixed3D) trong Eto: Nền xám + Padding 1px
            this.BackgroundColor = Colors.DarkGray;
            this.Padding = 1;

            PictureBox_Item = new ImageView();

            // Trong Eto, chỉ cần gán thẳng Control vào Content là nó tự hiểu DockStyle.Fill
            this.Content = PictureBox_Item;

            this.Closed += Form_Closed;
        }

        private void Form_Closed(object sender, EventArgs e)
        {
            // Dọn dẹp bộ nhớ nếu cần thiết khi form tắt (Tương đương Dispose)
        }

        // ========================================================
        // HÀM CHUYỂN ĐỔI: System.Drawing.Image -> Eto.Drawing.Bitmap
        // ========================================================
        private Bitmap ConvertToEtoImage(SD.Image sdImage)
        {
            if (sdImage == null) return null;

            using (var ms = new MemoryStream())
            {
                // Lưu ảnh cũ vào Stream dưới dạng PNG để giữ nền trong suốt
                sdImage.Save(ms, SD.Imaging.ImageFormat.Png);
                ms.Position = 0;

                // Đọc ngược từ Stream ra ảnh mới của Eto
                return new Bitmap(ms);
            }
        }
    }
}