using Eto.Forms;
using Eto.Drawing;
using GH_IO.Serialization;
using GH_IO.Types;
using Grasshopper;
using Grasshopper.Kernel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Xml.Linq;
using SD = System.Drawing;
using SWF = System.Windows.Forms;

namespace Comma.GH.Container
{
    public class EtoFormSelectDefinition : Eto.Forms.Dialog
    {
        private ComaButton ComaOwner;
        private Button Button_OK;
        private Button Button_Cancel;
        private ComboBox ComboBox_TabNames;

        // CÁC CONTROL CHO CHỨC NĂNG SEARCH THÔNG MINH
        private TextBox TextBox_DefName;
        private ListBox ListBox_Suggestions;
        private bool _isUpdatingText = false; // Cờ chặn vòng lặp sự kiện

        private TextArea txt_description;

        public GH_Document Document
        {
            get { return Grasshopper.Instances.ActiveCanvas.Document; }
        }

        public EtoFormSelectDefinition(ComaButton BBB)
        {
            ComaOwner = BBB;

            InitializeComponent();

            // Tự động tìm và nạp danh sách tên Tab đã có
            List<string> tabNames = new List<string>();
            foreach (string key in BBB.settings.EntryNames())
            {
                string[] split = key.Split('.');
                if (split.Length >= 3 && split[0] == "Comma")
                {
                    string tab = split[1];
                    if (!tabNames.Contains(tab))
                    {
                        tabNames.Add(tab);
                    }
                }
            }
            ComboBox_TabNames.DataStore = tabNames;
        }

        private void InitializeComponent()
        {
            this.Title = "Add new group";
            this.Topmost = true;
            this.WindowStyle = WindowStyle.Utility;
            this.Resizable = false;

            this.ClientSize = new Eto.Drawing.Size(280, -1);

            // 1. TAB NAME
            ComboBox_TabNames = new ComboBox();
            ComboBox_TabNames.Text = "Tab name";

            // 2. TEXTBOX TÌM KIẾM
            TextBox_DefName = new TextBox();
            TextBox_DefName.PlaceholderText = "Group Name";
            TextBox_DefName.TextChanged += TextBox_DefName_TextChanged;

            // 3. LISTBOX GỢI Ý
            ListBox_Suggestions = new ListBox();
            ListBox_Suggestions.Size = new Eto.Drawing.Size(-1, 80);
            ListBox_Suggestions.Visible = false;
            ListBox_Suggestions.SelectedIndexChanged += ListBox_Suggestions_SelectedIndexChanged;

            // TẠO LAYOUT CON DÍNH LIỀN (ÉP SPACING = 0) CHO SEARCH BOX
            var dropDownButton = new Button { Text = "▼", Width = 25 };
            dropDownButton.Click += (s, e) =>
            {
                if (ListBox_Suggestions.Visible)
                {
                    ListBox_Suggestions.Visible = false;
                }
                else
                {
                    if (ComaOwner.Commafilenames != null && ComaOwner.Commafilenames.Count > 0)
                    {
                        ListBox_Suggestions.DataStore = ComaOwner.Commafilenames;
                        ListBox_Suggestions.Visible = true;
                    }
                }
            };

            var inputBox = new DynamicLayout();
            inputBox.Spacing = new Eto.Drawing.Size(0, 0);
            inputBox.BeginHorizontal();
            inputBox.Add(TextBox_DefName, true);
            inputBox.Add(dropDownButton, false);
            inputBox.EndHorizontal();

            var searchGroup = new DynamicLayout();
            searchGroup.Spacing = new Eto.Drawing.Size(0, 0); // Bí quyết nằm ở đây: Không có khoảng trống
            searchGroup.AddRow(inputBox);
            searchGroup.AddRow(ListBox_Suggestions);

            // 4. MÔ TẢ
            txt_description = new TextArea();
            txt_description.Text = "rhi";
            txt_description.Size = new Eto.Drawing.Size(-1, 80);

            // 5. NÚT BẤM
            Button_OK = new Button { Text = "Done", Width = 80 };
            Button_OK.Click += Button_OK_Click;

            Button_Cancel = new Button { Text = "Cancel", Width = 80 };
            Button_Cancel.Click += Button_Cancel_Click;

            var buttonLayout = new StackLayout
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Items = { Button_Cancel, Button_OK }
            };

            // XÂY DỰNG LAYOUT TỔNG
            var layout = new DynamicLayout();
            layout.Padding = new Eto.Drawing.Padding(12);
            layout.Spacing = new Eto.Drawing.Size(0, 10); // Khoảng cách giữa các khối lớn vẫn là 10

            layout.AddRow(ComboBox_TabNames);

            // Ném nguyên khối searchGroup dính liền vào đây thay vì từng cái rời rạc
            layout.AddRow(searchGroup);

            layout.AddRow(txt_description);
            layout.AddSeparateRow(null, buttonLayout);

            this.Content = layout;
            this.Closed += Form_Closed;

            // ==========================================================
            // SỬA LỖI ĐA MÀN HÌNH: ÉP FORM NẰM CHÍNH GIỮA GRASSHOPPER
            // ==========================================================
            var ghEditor = Grasshopper.Instances.DocumentEditor;
            if (ghEditor != null)
            {
                // Lấy tọa độ của Grasshopper làm gốc, căn giữa dựa trên Width (280)
                int posX = ghEditor.Location.X + (ghEditor.Width - 280) / 2;
                int posY = ghEditor.Location.Y + (ghEditor.Height - 300) / 2; // Ước tính chiều cao form khoảng 300px
                this.Location = new Eto.Drawing.Point(posX, posY);
            }
            else
            {
                // Phương án dự phòng: Lấy màn hình đang chứa con trỏ chuột
                var currentScreen = Eto.Forms.Screen.FromPoint(Eto.Forms.Mouse.Position);
                if (currentScreen != null)
                {
                    this.Location = new Eto.Drawing.Point(
                        (int)currentScreen.WorkingArea.Center.X - 140,
                        (int)currentScreen.WorkingArea.Center.Y - 150);
                }
            }
            // ==========================================================
        }

        // =================================================================
        // HÀM SỰ KIỆN: KHI NGƯỜI DÙNG GÕ CHỮ VÀO TEXTBOX
        // =================================================================
        private void TextBox_DefName_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingText) return; // Bỏ qua nếu code đang tự điền chữ

            string query = TextBox_DefName.Text;

            // Nếu ô text rỗng -> Ẩn gợi ý
            if (string.IsNullOrEmpty(query))
            {
                ListBox_Suggestions.Visible = false;
                return;
            }

            // Lọc tìm các tên chứa từ khóa vừa gõ (Không phân biệt hoa thường)
            if (ComaOwner.Commafilenames != null)
            {
                var matches = ComaOwner.Commafilenames
                    .Where(name => name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                if (matches.Count > 0)
                {
                    // Nếu gõ khớp chính xác 100% rồi thì cũng ẩn đi cho gọn
                    if (matches.Count == 1 && matches[0].Equals(query, StringComparison.OrdinalIgnoreCase))
                    {
                        ListBox_Suggestions.Visible = false;
                        return;
                    }

                    // Đổ dữ liệu vào list và hiện nó lên
                    ListBox_Suggestions.DataStore = matches;
                    ListBox_Suggestions.Visible = true;
                }
                else
                {
                    ListBox_Suggestions.Visible = false; // Không tìm thấy thì ẩn
                }
            }
        }

        // =================================================================
        // HÀM SỰ KIỆN: KHI NGƯỜI DÙNG CLICK CHỌN 1 GỢI Ý TRONG LISTBOX
        // =================================================================
        private void ListBox_Suggestions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ListBox_Suggestions.SelectedValue != null)
            {
                _isUpdatingText = true; // Bật cờ để TextChanged không chạy lặp

                // Điền text được chọn lên TextBox và ẩn ListBox đi
                TextBox_DefName.Text = ListBox_Suggestions.SelectedValue.ToString();
                ListBox_Suggestions.Visible = false;

                _isUpdatingText = false;
            }
        }

        private void Form_Closed(object sender, EventArgs e)
        {
            ComaOwner.SelectDefForm.Dispose();
            ComaOwner.SelectDefForm = null;
        }

        private void Button_OK_Click(object sender, EventArgs e)
        {
            if (ComaOwner.Document == null) { Close(); return; }

            if (ComaOwner.Document.SelectedCount == 0)
            {
                Eto.Forms.MessageBox.Show(this, "No selected component", "", MessageBoxButtons.OK, MessageBoxType.Warning);
                return;
            }

            string TabName = ComboBox_TabNames.Text;
            if (string.IsNullOrEmpty(TabName)) return;

            string ItemName = TextBox_DefName.Text;
            if (string.IsNullOrEmpty(ItemName)) return;

            string ItemData = ComaOwner.CaptureObjects();
            if (string.IsNullOrEmpty(ItemData)) return;

            string description = txt_description.Text;
            if (string.IsNullOrEmpty(description)) return;

            SD.Image ItemImage = CaptureImage(SWF.CheckState.Unchecked);
            AddItem(TabName, ItemName, ItemImage, ItemData, description);

            // ========================================================
            // BẢN VÁ CẬP NHẬT REALTIME: 
            // Nhét ngay tên vừa tạo vào bộ nhớ của Plugin mẹ
            // ========================================================
            if (ComaOwner.Commafilenames != null)
            {
                // Kiểm tra xem tên này đã tồn tại chưa, nếu chưa thì Add vào list
                if (!ComaOwner.Commafilenames.Contains(ItemName))
                {
                    ComaOwner.Commafilenames.Add(ItemName);
                    // Gán lại DataStore để Eto vẽ lại danh sách gợi ý ngay lập tức
                    TextBox_DefName.DataContext = null;
                    TextBox_DefName.DataContext = ComaOwner.Commafilenames;
                }
            }
            // 2. Cập nhật danh sách Tab Name
            // Lấy danh sách hiện tại từ DataStore của ComboBox
            var currentTabs = (ComboBox_TabNames.DataStore as IEnumerable<string>)?.ToList() ?? new List<string>();
            if (!currentTabs.Contains(TabName))
            {
                currentTabs.Add(TabName);
                // Sắp xếp lại cho đẹp nếu muốn
                currentTabs.Sort();
                // Cập nhật lại giao diện
                ComboBox_TabNames.DataStore = null;
                ComboBox_TabNames.DataStore = currentTabs;
            }

            // Giữ nguyên Text cũ để người dùng biết mình vừa tạo gì
            ComboBox_TabNames.Text = TabName;
            TextBox_DefName.Text = ItemName;
            // ========================================================

            Close(); // Đóng form
        }

        private void Button_Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddItem(string TabName, string ItemName, SD.Image ItemImage, string ItemData, string description)
        {
            string KeyName = SetKeySettings(TabName, ItemName);
            GH_SettingsServer settings = new GH_SettingsServer(KeyName);

            settings.SetValue(KeyName, ItemData);
            if (ItemImage != null)
            {
                settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
            }
            settings.SetValue(KeyName + ".description", description);
            settings.WritePersistentSettings();

            MoveFile(KeyName);
        }

        private void MoveFile(string name)
        {
            string settingFolder = Folders.SettingsFolder;
            string filename = name + ".xml";
            string path = Path.Combine(settingFolder, filename);
            string newpath = Path.Combine(settingFolder + "Comma", filename);

            if (File.Exists(newpath))
            {
                DialogResult flag = Eto.Forms.MessageBox.Show(this, "A block already exists with that name.\nDo you want to overwrite?", "Invalid name", MessageBoxButtons.YesNo, MessageBoxType.Warning);

                if (flag == DialogResult.Yes)
                {
                    string backuppath = newpath;
                    File.Delete(newpath);
                    File.Move(path, backuppath);
                }
            }
            else
            {
                File.Move(path, newpath);
            }
        }

        public SD.Bitmap CaptureImage(SWF.CheckState RhinoView)
        {
            Document.DeselectAll();

            SD.Bitmap image = null;
            if (RhinoView == SWF.CheckState.Checked)
            {
                image = Rhino.RhinoDoc.ActiveDoc.Views.ActiveView.CaptureToBitmap(false, false, false);
            }
            else
            {
                Grasshopper.GUI.Canvas.GH_Canvas acanvas = Grasshopper.Instances.ActiveCanvas;
                image = acanvas.GetCanvasScreenBuffer(Grasshopper.GUI.Canvas.GH_CanvasMode.Export);
            }

            Instances.ActiveCanvas.Refresh();
            return image;
        }

        private string ConvertImageToString(SD.Image ItemImage)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream())
            {
                ItemImage.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                string result = Convert.ToBase64String(memStream.ToArray());
                memStream.Close();
                return result;
            }
        }

        public string CaptureObjects()
        {
            GH_DocumentIO DocIO = new GH_DocumentIO(Document);
            DocIO.Copy(GH_ClipboardType.System, true);
            return SWF.Clipboard.GetText();
        }

        private string SetKeySettings(string TabName, string ItemName)
        {
            return string.Format("Comma.{0}.{1}", TabName, ItemName);
        }
    }
}