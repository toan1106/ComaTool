using Rhino;
using System;
using System.Collections.Generic;
using System.Linq;
using Eto.Forms;
using Eto.Drawing;
using SWF = System.Windows.Forms; // Alias để xử lý ToolStripMenuItem của WinForms

namespace Comma.GH.Container
{
    // Kế thừa từ Eto.Forms.Dialog thay vì System.Windows.Forms.Form
    public class EtoFormTabItemOptions : Eto.Forms.Dialog
    {
        private ComaButton ComaOwner;
        private SWF.ToolStripMenuItem ItemOwner;
        private bool IsItem;

        private TextBox TextBox_Rename;
        private Button Button_Delete;
        private Button Button_Done;

        public EtoFormTabItemOptions(ComaButton BBB, SWF.ToolStripMenuItem Item, bool IsBrick)
        {
            IsItem = IsBrick;
            ComaOwner = BBB;
            ItemOwner = Item;

            InitializeComponent();

            if (IsBrick)
            {
                Title = "Brick options";
            }
            else
            {
                Title = "Tab options";
            }

            TextBox_Rename.Text = Item.Name;

            // LƯU Ý: Trong Eto, ta không gọi Show() trực tiếp trong Constructor.
            // Thay vào đó, bạn hãy gọi SelectDefForm.ShowModal() ở nơi khởi tạo class này.
        }

        private void InitializeComponent()
        {
            this.Topmost = true;
            this.WindowStyle = WindowStyle.Utility; // Tương đương FixedToolWindow
            this.Resizable = false;

            // ClientSize tự động ôm khít chiều cao (-1)
            this.ClientSize = new Size(200, -1);

            // Khởi tạo Textbox
            TextBox_Rename = new TextBox();
            TextBox_Rename.Width = 180;

            // Khởi tạo nút Delete (Chữ đỏ cảnh báo)
            Button_Delete = new Button { Text = "Remove", TextColor = Colors.Red, Width = 70 };
            Button_Delete.ToolTip = "Remove this brick/tab";
            Button_Delete.Click += Button_Delete_Click;

            // Khởi tạo nút Done
            Button_Done = new Button { Text = "Done", Width = 70 };
            Button_Done.Click += Button_Done_Click;

            // Xếp 2 nút nằm ngang
            var buttonLayout = new StackLayout
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Items = { Button_Delete, Button_Done }
            };

            // Bố cục tổng thể
            var layout = new DynamicLayout();
            layout.Padding = new Padding(12);
            layout.Spacing = new Size(0, 10);

            layout.AddRow(TextBox_Rename);
            layout.AddSeparateRow(null, buttonLayout); // Ép 2 nút dạt lề phải

            this.Content = layout;
            //this.Closed += Form_Closed;
        }

        //private void Form_Closed(object sender, EventArgs e)
        //{
        //    if (ComaOwner.OptionForm != null)
        //    {
        //        ComaOwner.OptionForm.Dispose();
        //        ComaOwner.OptionForm = null;
        //    }
        //}

        private void Button_Done_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TextBox_Rename.Text)) return;

            if (ItemOwner.Name != TextBox_Rename.Text)
            {
                if (IsItem)
                {
                    SWF.ToolStripMenuItem parent = ItemOwner.OwnerItem as SWF.ToolStripMenuItem;
                    ComaOwner.ChangeItemName(parent.Name, ItemOwner.Name, TextBox_Rename.Text);
                }
                else
                {
                    ComaOwner.ChangeTabName(ItemOwner.Name, TextBox_Rename.Text);
                }
            }

            Close();
        }

        private void Button_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsItem)
                {
                    // Dùng MessageBox chuẩn của Eto
                    var result = Eto.Forms.MessageBox.Show(this, "Are you sure?", "Remove item", MessageBoxButtons.YesNo, MessageBoxType.Warning);
                    if (result == DialogResult.Yes)
                    {
                        Extension.Instance.Deletexml(ItemOwner.Name);
                        Close();
                    }
                }
                else
                {
                    var result = Eto.Forms.MessageBox.Show(this, "Are you sure?", "Remove tab", MessageBoxButtons.YesNo, MessageBoxType.Warning);
                    if (result == DialogResult.Yes)
                    {
                        for (int i = 0; i < ComaOwner.DropDownItems.Count; i++)
                        {
                            if (ComaOwner.DropDownItems[i].Name == ItemOwner.Name)
                            {
                                ComaOwner.RemoveTab(ItemOwner.Name);
                                break;
                            }
                        }

                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                RhinoApp.WriteLine(ex.ToString());
            }
        }
    }
}