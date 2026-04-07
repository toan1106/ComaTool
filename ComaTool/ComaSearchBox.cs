using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GH_IO.Serialization;
using Grasshopper;
using Grasshopper.GUI.Canvas.Interaction; // Thư viện cho chức năng Drop
using Grasshopper.Kernel;

namespace Comma.GH.Container
{
    public class ComaSearchBox : ToolStripTextBox
    {
        private ComaButton _comaOwner;
        private FlowLayoutPanel _popupPanel;
        private bool _isPlaceholder = true;

        // BỘ NHỚ ĐỆM (CACHE) TRÊN RAM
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

            // KHỞI TẠO BẢNG PANEL TÀNG HÌNH GẮN TRỰC TIẾP LÊN CANVAS
            _popupPanel = new FlowLayoutPanel();
            _popupPanel.Visible = false;
            _popupPanel.FlowDirection = FlowDirection.TopDown;
            _popupPanel.WrapContents = false;
            _popupPanel.AutoScroll = true;
            _popupPanel.BackColor = Color.White;
            _popupPanel.BorderStyle = BorderStyle.FixedSingle;
            _popupPanel.Margin = Padding.Empty;
            _popupPanel.MaximumSize = new Size(400, 300);

            // XỬ LÝ FOCUS VÀ HIỂN THỊ
            this.GotFocus += (s, e) => {
                if (_isPlaceholder || this.Text == "🔍 Search...")
                {
                    _isPlaceholder = false;
                    this.Text = "";
                    this.ForeColor = Color.Black;
                }
                this.BackColor = Color.White;

                // GỌI ĐỌC FILE DẠNG CHẠY NGẦM (ASYNC) ĐỂ KHÔNG BỊ KHỰNG CHUỘT
                LoadCache(runAsync: true);
            };

            this.LostFocus += (s, e) => {
                if (_popupPanel.ContainsFocus) return;

                _popupPanel.Visible = false;

                if (string.IsNullOrWhiteSpace(this.Text))
                {
                    _isPlaceholder = true;
                    this.Text = "🔍 Search...";
                    this.ForeColor = Color.Gray;
                }
                this.BackColor = Color.WhiteSmoke;
            };

            this.TextChanged += OnSearching;
        }

        // =========================================================
        // BỘ MÁY ĐỌC FILE ĐƯỢC NÂNG CẤP (HỖ TRỢ ĐA LUỒNG)
        // =========================================================
        private void LoadCache(bool runAsync)
        {
            if (runAsync)
            {
                // Task.Run giúp việc đọc ổ cứng chạy ngầm, không làm đơ giao diện Grasshopper
                System.Threading.Tasks.Task.Run(() => DoLoadCache());
            }
            else
            {
                // Khi đổi tên/Xóa file thì phải đọc ngay để giao diện cập nhật kịp
                DoLoadCache();
            }
        }

        private void DoLoadCache()
        {
            var tempCache = new List<CacheItem>();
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
                                tempCache.Add(new CacheItem { TabName = split[1], ItemName = split[2], FilePath = f, ItemData = itemData, ItemImage = itemImage, Description = description });
                            }
                        }
                    }
                }
            }
            catch { }

            // Tráo đổi dữ liệu với RAM chính ngay lập tức (Atomic)
            _cache = tempCache;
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

        private void ShowPopup()
        {
            if (Instances.ActiveCanvas == null) return;

            if (_popupPanel.Parent != Instances.ActiveCanvas)
            {
                Instances.ActiveCanvas.Controls.Add(_popupPanel);
            }

            Point screenPt = this.Control.PointToScreen(new Point(0, this.Control.Height));
            Point clientPt = Instances.ActiveCanvas.PointToClient(screenPt);
            _popupPanel.Location = clientPt;

            if (!_popupPanel.Visible) _popupPanel.Visible = true;
            _popupPanel.BringToFront();
        }

        private void OnSearching(object sender, EventArgs e)
        {
            if (_isPlaceholder) return;

            string keyword = this.Text.Trim().ToLower();

            _popupPanel.SuspendLayout();
            foreach (Control ctrl in _popupPanel.Controls) ctrl.Dispose();
            _popupPanel.Controls.Clear();

            // Gõ rỗng -> Đóng dứt khoát
            if (string.IsNullOrEmpty(keyword))
            {
                _popupPanel.Visible = false;
                _popupPanel.ResumeLayout();
                return;
            }

            if (_cache.Count == 0) LoadCache(runAsync: false);

            int resultCount = 0;

            foreach (var item in _cache)
            {
                if (item.ItemName.ToLower().Contains(keyword) || item.TabName.ToLower().Contains(keyword))
                {
                    Button itemBtn = new Button();
                    itemBtn.Text = "  " + item.ItemName;
                    itemBtn.Image = ResizeImage(item.ItemImage, 18, 18);
                    itemBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                    itemBtn.ImageAlign = ContentAlignment.MiddleLeft;
                    itemBtn.TextAlign = ContentAlignment.MiddleLeft;
                    itemBtn.FlatStyle = FlatStyle.Flat;
                    itemBtn.FlatAppearance.BorderSize = 0;
                    itemBtn.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
                    itemBtn.BackColor = Color.White;
                    itemBtn.Width = 380; // Giữ nguyên độ rộng bự cho dễ nhìn
                    itemBtn.Height = 28;
                    itemBtn.Margin = new Padding(0);
                    itemBtn.Cursor = Cursors.Hand;

                    ToolTip tt = new ToolTip();
                    tt.SetToolTip(itemBtn, $"Tab: {item.TabName}\n{item.Description}");

                    // MENU CHUỘT PHẢI ĐỔI TÊN/XÓA
                    ContextMenuStrip ctx = new ContextMenuStrip();
                    ctx.Items.Add("✏️ Rename", null, (s, ev) =>
                    {
                        TextBox editBox = new TextBox();
                        editBox.Text = item.ItemName;
                        editBox.Width = itemBtn.Width;
                        editBox.Height = itemBtn.Height;
                        editBox.Margin = new Padding(0);
                        editBox.BorderStyle = BorderStyle.FixedSingle;
                        editBox.BackColor = Color.LightYellow;

                        int index = _popupPanel.Controls.IndexOf(itemBtn);
                        _popupPanel.Controls.Remove(itemBtn);
                        _popupPanel.Controls.Add(editBox);
                        _popupPanel.Controls.SetChildIndex(editBox, index);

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
                                LoadCache(runAsync: false); // Đọc file bằng luồng chính để giao diện cập nhật ngay
                            }
                            OnSearching(null, null);
                            this.TextBox.Focus();
                        };

                        editBox.KeyDown += (snd, args) => {
                            if (args.KeyCode == Keys.Enter) { args.SuppressKeyPress = true; commitRename(); }
                            else if (args.KeyCode == Keys.Escape) { isCommitted = true; OnSearching(null, null); this.TextBox.Focus(); }
                        };
                        editBox.LostFocus += (snd, args) => commitRename();
                    });

                    ctx.Items.Add("🗑️ Remove", null, (s, ev) =>
                    {
                        _comaOwner.RemoveItem(item.TabName, item.ItemName);
                        LoadCache(runAsync: false);
                        OnSearching(null, null);
                        this.TextBox.Focus();
                    });

                    itemBtn.ContextMenuStrip = ctx;

                    // CLICK TRÁI -> THẢ KHỐI
                    itemBtn.MouseDown += (s, ev) =>
                    {
                        if (ev.Button == MouseButtons.Left)
                        {
                            _popupPanel.Visible = false;
                            this.Text = "";

                            ToolStripMenuItem dummyItem = new ToolStripMenuItem();
                            dummyItem.Tag = item.ItemData;

                            _comaOwner.DroppingItem = dummyItem;
                            Instances.ActiveCanvas.ActiveInteraction = new GH_DumpInteraction(Instances.ActiveCanvas, Guid.NewGuid());
                        }
                    };

                    _popupPanel.Controls.Add(itemBtn);
                    resultCount++;
                    if (resultCount >= 15) break;
                }
            }

            if (resultCount > 0)
            {
                _popupPanel.Height = Math.Min(resultCount * 28 + 2, 300);
            }

            _popupPanel.ResumeLayout();

            if (resultCount > 0)
            {
                ShowPopup();
            }
            else
            {
                _popupPanel.Visible = false;
            }
        }
    }
}