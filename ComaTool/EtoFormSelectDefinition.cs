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
        private ListBox ListBox_Suggestions_Tab;

        // CÁC CONTROL CHO CHỨC NĂNG SEARCH THÔNG MINH
        private ComboBox TextBox_DefName;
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
            foreach (System.Windows.Forms.ToolStripMenuItem tab in BBB.DropDownItems)
            {
                if (!tabNames.Contains(tab.Name))
                {
                    tabNames.Add(tab.Name);
                }
            }
            ComboBox_TabNames.DataStore = tabNames;
        }

        private void ApplyPlaceholder(ComboBox cb, string placeholderText)
        {
            cb.Text = placeholderText;
            cb.TextColor = Eto.Drawing.Colors.Gray;
            
            cb.GotFocus += (s, e) =>
            {
                if (cb.TextColor == Eto.Drawing.Colors.Gray && cb.Text == placeholderText)
                {
                    _isUpdatingText = true;
                    cb.Text = "";
                    cb.TextColor = Eto.Drawing.Colors.Black;
                    _isUpdatingText = false;
                }
            };
            
            cb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrEmpty(cb.Text))
                {
                    _isUpdatingText = true;
                    cb.Text = placeholderText;
                    cb.TextColor = Eto.Drawing.Colors.Gray;
                    _isUpdatingText = false;
                }
            };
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
            ApplyPlaceholder(ComboBox_TabNames, "Tab name");
            ComboBox_TabNames.TextChanged += ComboBox_TabNames_TextChanged;

            // LISTBOX GỢI Ý CHO TAB NAME
            ListBox_Suggestions_Tab = new ListBox();
            ListBox_Suggestions_Tab.Size = new Eto.Drawing.Size(-1, 80);
            ListBox_Suggestions_Tab.Visible = false;
            ListBox_Suggestions_Tab.SelectedIndexChanged += ListBox_Suggestions_Tab_SelectedIndexChanged;

            // Ẩn ListBox khi mất tiêu điểm
            ComboBox_TabNames.LostFocus += (s, e) =>
            {
                Eto.Forms.Application.Instance.AsyncInvoke(() =>
                {
                    if (!ListBox_Suggestions_Tab.HasFocus)
                        ListBox_Suggestions_Tab.Visible = false;
                });
            };

            var tabGroup = new DynamicLayout();
            tabGroup.Spacing = new Eto.Drawing.Size(0, 0);
            tabGroup.AddRow(ComboBox_TabNames);
            tabGroup.AddRow(ListBox_Suggestions_Tab);

            // 2. TEXTBOX TÌM KIẾM (Sử dụng ComboBox native để có mũi tên chuẩn)
            TextBox_DefName = new ComboBox();
            // Đặt DataStore toàn bộ group vào combobox để mũi tên native tự sổ xuống tất cả
            if (ComaOwner.Commafilenames != null)
                TextBox_DefName.DataStore = ComaOwner.Commafilenames;
            
            ApplyPlaceholder(TextBox_DefName, "Group Name");
            TextBox_DefName.TextChanged += TextBox_DefName_TextChanged;

            // 3. LISTBOX GỢI Ý (Giữ nguyên tính năng search)
            ListBox_Suggestions = new ListBox();
            ListBox_Suggestions.Size = new Eto.Drawing.Size(-1, 80);
            ListBox_Suggestions.Visible = false;
            ListBox_Suggestions.SelectedIndexChanged += ListBox_Suggestions_SelectedIndexChanged;

            // Ẩn ListBox khi mất tiêu điểm
            TextBox_DefName.LostFocus += (s, e) =>
            {
                Eto.Forms.Application.Instance.AsyncInvoke(() =>
                {
                    if (!ListBox_Suggestions.HasFocus)
                        ListBox_Suggestions.Visible = false;
                });
            };

            var searchGroup = new DynamicLayout();
            searchGroup.Spacing = new Eto.Drawing.Size(0, 0);
            searchGroup.AddRow(TextBox_DefName);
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

            layout.AddRow(tabGroup);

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
        // HÀM SỰ KIỆN: SEARCH CHO TAB NAME
        // =================================================================
        private void ComboBox_TabNames_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingText) return; 
            
            if (ComboBox_TabNames.TextColor == Eto.Drawing.Colors.Gray)
            {
                _isUpdatingText = true;
                ComboBox_TabNames.TextColor = Eto.Drawing.Colors.Black;
                string currentText = ComboBox_TabNames.Text;
                string ph = "Tab name";
                if (currentText.StartsWith(ph) && currentText.Length > ph.Length)
                    ComboBox_TabNames.Text = currentText.Substring(ph.Length);
                else if (currentText.EndsWith(ph) && currentText.Length > ph.Length)
                    ComboBox_TabNames.Text = currentText.Substring(0, currentText.Length - ph.Length);
                else if (currentText == ph)
                    ComboBox_TabNames.Text = "";
                _isUpdatingText = false;
            }

            string query = ComboBox_TabNames.Text;

            if (string.IsNullOrEmpty(query))
            {
                ListBox_Suggestions_Tab.Visible = false;
                return;
            }

            if (ComboBox_TabNames.DataStore != null)
            {
                var tabs = ComboBox_TabNames.DataStore as IEnumerable<string>;
                if (tabs != null)
                {
                    var matches = tabs.Where(x => x.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                    if (matches.Count > 0)
                    {
                        if (matches.Count == 1 && matches[0].Equals(query, StringComparison.OrdinalIgnoreCase))
                        {
                            ListBox_Suggestions_Tab.Visible = false;
                            return;
                        }
                        ListBox_Suggestions_Tab.DataStore = matches;
                        ListBox_Suggestions_Tab.Visible = true;
                    }
                    else
                    {
                        ListBox_Suggestions_Tab.Visible = false;
                    }
                }
            }
        }

        private void ListBox_Suggestions_Tab_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ListBox_Suggestions_Tab.SelectedValue != null)
            {
                _isUpdatingText = true; 
                ComboBox_TabNames.Text = ListBox_Suggestions_Tab.SelectedValue.ToString();
                ComboBox_TabNames.TextColor = Eto.Drawing.Colors.Black;
                ListBox_Suggestions_Tab.Visible = false;
                _isUpdatingText = false;
            }
        }

        // =================================================================
        // HÀM SỰ KIỆN: KHI NGƯỜI DÙNG GÕ CHỮ VÀO GROUP NAME
        // =================================================================
        private void TextBox_DefName_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingText) return; // Bỏ qua nếu code đang tự điền chữ
            
            if (TextBox_DefName.TextColor == Eto.Drawing.Colors.Gray)
            {
                _isUpdatingText = true;
                TextBox_DefName.TextColor = Eto.Drawing.Colors.Black;
                string currentText = TextBox_DefName.Text;
                string ph = "Group Name";
                if (currentText.StartsWith(ph) && currentText.Length > ph.Length)
                    TextBox_DefName.Text = currentText.Substring(ph.Length);
                else if (currentText.EndsWith(ph) && currentText.Length > ph.Length)
                    TextBox_DefName.Text = currentText.Substring(0, currentText.Length - ph.Length);
                else if (currentText == ph)
                    TextBox_DefName.Text = "";
                _isUpdatingText = false;
            }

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
                TextBox_DefName.TextColor = Eto.Drawing.Colors.Black;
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
            if (string.IsNullOrEmpty(TabName) || ComboBox_TabNames.TextColor == Eto.Drawing.Colors.Gray) return;

            string ItemName = TextBox_DefName.Text;
            if (string.IsNullOrEmpty(ItemName) || TextBox_DefName.TextColor == Eto.Drawing.Colors.Gray) return;

            string ItemData = ComaOwner.CaptureObjects();
            if (string.IsNullOrEmpty(ItemData)) return;

            string description = txt_description.Text;
            if (string.IsNullOrEmpty(description)) return;

            SD.Image ItemImage = CaptureImage(SWF.CheckState.Unchecked);
            AddItem(TabName, ItemName, ItemImage, ItemData, description);
            
            // Add to UI directly to prevent DropDown rebuild on next click
            ComaOwner.AddItem(TabName, ItemName, ComaOwner.ResizeImage(ItemImage, 18, 18), "", description, false);
            ComaOwner.UpdateFolderState();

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
                    ComaOwner.Commafilenames.Sort();
                    // Cập nhật lại danh sách của ComboBox để lần sau nó hiện group mới
                    TextBox_DefName.DataStore = null;
                    TextBox_DefName.DataStore = ComaOwner.Commafilenames;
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