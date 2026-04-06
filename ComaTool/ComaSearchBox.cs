using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GH_IO.Serialization;
using Grasshopper;
using Grasshopper.Kernel;

namespace CommaTool
{
    public class ComaSearchBox : ToolStripTextBox
    {
        private ComaButton _comaOwner;
        private ToolStripDropDown _searchPopup;
        private FlowLayoutPanel _listPanel;
        private bool _isPlaceholder = true;

        // BỘ NHỚ ĐỆM (CACHE) SIÊU TỐC TRÊN RAM
        private struct CacheItem
        {
            public string TabName;
            public string ItemName;
            public string FilePath;
            public string ItemData;
            public string Description;
            public Image ItemImage;
        }
        private List<CacheItem> _cache = new List<CacheItem>();

        public ComaSearchBox(ComaButton owner)
        {
            _comaOwner = owner;

            this.Size = new Size(130, 24);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.WhiteSmoke;
            this.Text = "🔍 Search...";
            this.ForeColor = Color.Gray;

            // =========================================================
            // TẠO POPUP BẰNG CHUẨN TOOLSTRIP (KHÔNG LỖI CLICK 2 LẦN)
            // =========================================================
            _searchPopup = new ToolStripDropDown();
            _searchPopup.Padding = Padding.Empty;
            _searchPopup.Margin = Padding.Empty;
            _searchPopup.AutoClose = true;

            _listPanel = new FlowLayoutPanel();
            _listPanel.FlowDirection = FlowDirection.TopDown;
            _listPanel.WrapContents = false;
            _listPanel.AutoScroll = true;
            _listPanel.BackColor = Color.White;
            _listPanel.Margin = Padding.Empty;
            _listPanel.MaximumSize = new Size(250, 300);
            _listPanel.AutoSize = true;

            ToolStripControlHost host = new ToolStripControlHost(_listPanel);
            host.Padding = Padding.Empty;
            host.Margin = Padding.Empty;
            _searchPopup.Items.Add(host);

            // =========================================================
            // SỰ KIỆN FOCUS VÀ GÕ CHỮ
            // =========================================================
            this.GotFocus += (s, e) => {
                if (_isPlaceholder || this.Text == "🔍 Search...")
                {
                    _isPlaceholder = false;
                    this.Text = "";
                    this.ForeColor = Color.Black;
                }
                this.BackColor = Color.White;
                LoadCache();
            };

            this.LostFocus += (s, e) => {
                if (_searchPopup.Visible) return;
                if (string.IsNullOrWhiteSpace(this.Text))
                {
                    _isPlaceholder = true;
                    this.Text = "🔍 Search...";
                    this.ForeColor = Color.Gray;
                }
                this.BackColor = Color.WhiteSmoke;
            };

            // Tìm kiếm LIVE ngay lập tức, không dùng Timer gây tịt ngòi
            this.TextChanged += OnSearching;
        }

        private void LoadCache()
        {
            _cache.Clear();
            try
            {
                string folder = Extension.Instance.ComaFolderSetting;
                if (Directory.Exists(folder))
                {
                    string[] files = Directory.GetFiles(folder, "*.xml");
                    foreach (var f in files)
                    {
                        string[] split = Path.GetFileName(f).Split('.');
                        if (split.Length >= 3 && split[0] == "Comma")
                        {
                            string text = File.ReadAllText(f);
                            string itemData = "";
                            Image itemImage = null;
                            string description = "";

                            if (text.Trim().StartsWith("<Fragment"))
                            {
                                GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                                try { gH_LooseChunk.Deserialize_Xml(text); } catch { continue; }
                                if (gH_LooseChunk.Items.Count >= 3)
                                {
                                    itemData = gH_LooseChunk.Items[0].ToString();
                                    string imgStr = gH_LooseChunk.Items[1].ToString();
                                    if (!string.IsNullOrEmpty(imgStr)) itemImage = _comaOwner.ConvertStringToImage(imgStr);
                                    description = gH_LooseChunk.Items[2].ToString();
                                }
                            }
                            else if (text.Contains("<Archive"))
                            {
                                itemData = text;
                            }

                            if (!string.IsNullOrEmpty(itemData))
                            {
                                _cache.Add(new CacheItem { TabName = split[1], ItemName = split[2], FilePath = f, ItemData = itemData, ItemImage = itemImage, Description = description });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private Image ResizeImage(Image img, int width, int height)
        {
            if (img == null) return null;
            Bitmap b = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, width, height);
            }
            return b;
        }

        private void OnSearching(object sender, EventArgs e)
        {
            if (_isPlaceholder) return;

            string keyword = this.Text.Trim().ToLower();

            _listPanel.SuspendLayout();
            foreach (Control ctrl in _listPanel.Controls) ctrl.Dispose();
            _listPanel.Controls.Clear();

            // Nếu gõ rỗng -> Đóng menu ngay
            if (string.IsNullOrEmpty(keyword))
            {
                _searchPopup.Close();
                _listPanel.ResumeLayout();
                return;
            }

            if (_cache.Count == 0) LoadCache();

            int resultCount = 0;

            foreach (var item in _cache)
            {
                if (item.ItemName.ToLower().Contains(keyword) || item.TabName.ToLower().Contains(keyword))
                {
                    // ==============================================================
                    // BÍ QUYẾT TỐI THƯỢNG: DÙNG PANEL ĐỂ CHỐNG "NHẢY KẾT QUẢ LUNG TUNG"
                    // WinForms sẽ không nhận diện đây là Menu, không cướp chữ của bạn
                    // ==============================================================
                    Panel row = new Panel();
                    row.Size = new Size(230, 28);
                    row.Margin = Padding.Empty;
                    row.BackColor = Color.White;
                    row.Cursor = Cursors.Hand;

                    // Đặt Enabled = false cho các con bên trong để Panel nhận trọn vẹn Click
                    PictureBox pic = new PictureBox();
                    pic.Image = ResizeImage(item.ItemImage, 18, 18);
                    pic.Size = new Size(18, 18);
                    pic.Location = new Point(5, 5);
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.Enabled = false;

                    Label lbl = new Label();
                    lbl.Text = item.ItemName;
                    lbl.Location = new Point(28, 6);
                    lbl.AutoSize = true;
                    lbl.Enabled = false;

                    row.Controls.Add(pic);
                    row.Controls.Add(lbl);

                    ToolTip tt = new ToolTip();
                    tt.SetToolTip(row, $"Tab: {item.TabName}\n{item.Description}");

                    // Hiệu ứng Hover
                    row.MouseEnter += (s, ev) => row.BackColor = Color.LightSkyBlue;
                    row.MouseLeave += (s, ev) => row.BackColor = Color.White;

                    // Chuột Trái Thả Khối, Chuột Phải Mở Context Menu
                    row.MouseDown += (s, ev) =>
                    {
                        if (ev.Button == MouseButtons.Left)
                        {
                            _searchPopup.Close();
                            this.Text = "";

                            ToolStripMenuItem dummyItem = new ToolStripMenuItem();
                            dummyItem.Tag = item.ItemData;

                            _comaOwner.DroppingItem = dummyItem;
                            Instances.ActiveCanvas.ActiveInteraction = new Grasshopper.GUI.Canvas.Interaction.GH_DumpInteraction(Instances.ActiveCanvas, Guid.NewGuid());
                        }
                        else if (ev.Button == MouseButtons.Right)
                        {
                            _searchPopup.AutoClose = false;

                            ContextMenuStrip ctx = new ContextMenuStrip();
                            ctx.Items.Add("✏️ Rename", null, (s2, ev2) =>
                            {
                                TextBox editBox = new TextBox();
                                editBox.Text = item.ItemName;
                                editBox.Location = new Point(28, 4);
                                editBox.Size = new Size(150, 20);
                                editBox.BorderStyle = BorderStyle.FixedSingle;
                                editBox.BackColor = Color.LightYellow;

                                row.Controls.Add(editBox);
                                editBox.BringToFront();
                                editBox.Focus();
                                editBox.SelectAll();

                                bool isCommitted = false;
                                Action commitRename = () => {
                                    if (isCommitted) return;
                                    isCommitted = true;
                                    string newName = editBox.Text.Trim();
                                    if (!string.IsNullOrEmpty(newName) && newName != item.ItemName)
                                    {
                                        _comaOwner.ChangeItemName(item.TabName, item.ItemName, newName);
                                        LoadCache();
                                    }
                                    _searchPopup.AutoClose = true;
                                    OnSearching(null, null); // Render lại list tìm kiếm
                                };

                                editBox.KeyDown += (snd, args) => {
                                    if (args.KeyCode == Keys.Enter) { args.SuppressKeyPress = true; commitRename(); }
                                    else if (args.KeyCode == Keys.Escape) { isCommitted = true; _searchPopup.AutoClose = true; OnSearching(null, null); }
                                };
                                editBox.LostFocus += (snd, args) => commitRename();
                            });

                            ctx.Items.Add("🗑️ Remove", null, (s2, ev2) =>
                            {
                                _comaOwner.RemoveItem(item.TabName, item.ItemName);
                                LoadCache();
                                _searchPopup.AutoClose = true;
                                OnSearching(null, null);
                            });

                            ctx.Closed += (s2, ev2) => {
                                _searchPopup.AutoClose = true;
                            };
                            ctx.Show(Cursor.Position);
                        }
                    };

                    _listPanel.Controls.Add(row);
                    resultCount++;
                    if (resultCount >= 15) break;
                }
            }

            _listPanel.ResumeLayout();

            if (resultCount > 0)
            {
                if (!_searchPopup.Visible)
                {
                    Point pt = this.Control.PointToScreen(new Point(0, this.Control.Height));
                    _searchPopup.Show(pt);
                }

                // Trả lại Con Trỏ Chuột ngay lập tức cho ô nhập liệu
                this.TextBox.Focus();
            }
            else
            {
                _searchPopup.Close();
            }
        }
    }
}