using Comma.GH.Container;
using GH_IO.Serialization;
using Grasshopper;
using Grasshopper.GUI.Canvas.Interaction;
using Grasshopper.Kernel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Comma.GH.Container
{
    public class ComaSearchBox : ToolStripTextBox
    {
        private ComaButton _comaOwner;
        private FlowLayoutPanel _popupPanel;
        private bool _isPlaceholder = true;

        // BẢNG MÀU UI
        private Color clrBack = ColorTranslator.FromHtml("#FFFFFF");
        private Color clrWeak = ColorTranslator.FromHtml("#F5F5F5");
        private Color clrFore = ColorTranslator.FromHtml("#7F7F7F");
        private Color clrStark = ColorTranslator.FromHtml("#000000");
        private Color clrFirm = ColorTranslator.FromHtml("#333333");
        private Color clrTeal = ColorTranslator.FromHtml("#008C99");
        private Color clrSuccess = ColorTranslator.FromHtml("#20A39E");
        private Color clrError = ColorTranslator.FromHtml("#E30022");

        private class CacheItem
        {
            public string TabName;
            public string ItemName;
            public string FilePath;
            public string ItemData;
            public string Description;
            public string ImgStr;
            public Image ItemImage;
        }

        private List<CacheItem> _cache = new List<CacheItem>();
        private List<Button> _buttonPool = new List<Button>();
        private ToolTip _sharedToolTip = new ToolTip();
        private string _lastFolderState = "";
        private Timer _searchTimer;

        public ComaSearchBox(ComaButton owner)
        {
            _comaOwner = owner;

            this.Size = new Size(130, 24);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = clrWeak;
            this.Text = "🔍 Search...";
            this.ForeColor = clrFore;

            _popupPanel = new FlowLayoutPanel();
            _popupPanel.Visible = false;
            _popupPanel.FlowDirection = FlowDirection.TopDown;
            _popupPanel.WrapContents = false;
            _popupPanel.AutoScroll = true;
            _popupPanel.BackColor = clrBack;
            _popupPanel.BorderStyle = BorderStyle.FixedSingle;
            _popupPanel.Margin = new Padding(0);
            _popupPanel.Padding = new Padding(0);
            _popupPanel.MaximumSize = new Size(800, 450);

            this.GotFocus += (s, e) => {
                if (_isPlaceholder || this.Text == "🔍 Search...")
                {
                    _isPlaceholder = false;
                    this.Text = "";
                }
                this.BackColor = clrBack;
                this.ForeColor = clrStark;

                // Khi trỏ chuột vào, quét xem có ai dán thêm file mới không (chạy ngầm)
                PreloadCacheAsync();
            };

            this.LostFocus += (s, e) => {
                if (_popupPanel.ContainsFocus) return;
                _popupPanel.Visible = false;
                if (string.IsNullOrWhiteSpace(this.Text))
                {
                    _isPlaceholder = true;
                    this.Text = "🔍 Search...";
                    this.ForeColor = clrFore;
                    this.BackColor = clrWeak;
                }
            };

            this.TextChanged += ComaSearchBox_TextChanged;

            _searchTimer = new Timer();
            _searchTimer.Interval = 250;
            _searchTimer.Tick += SearchTimer_Tick;

            // =========================================================
            // 2 TUYỆT CHIÊU TRỊ DỨT ĐIỂM LAG LẦN ĐẦU TIÊN
            // =========================================================
            PreloadCacheAsync();  // 1. Chạy ngầm đọc file từ lúc GH mới mở
            PreWarmObjectPool();  // 2. Ép WinForms "đúc" sẵn 50 nút bấm giấu đi
        }

        private void ComaSearchBox_TextChanged(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            OnSearching(this, EventArgs.Empty);
        }

        // Tạo sẵn 50 Nút bấm và Menu để chống lag cho cú gõ đầu tiên
        private void PreWarmObjectPool()
        {
            _popupPanel.SuspendLayout();
            for (int i = 0; i < 50; i++)
            {
                Button btn = GetOrCreateButton(i);
                btn.Visible = false;
            }
            _popupPanel.ResumeLayout();
        }

        private string GetFolderState(string folder)
        {
            try
            {
                var dirInfo = new DirectoryInfo(folder);
                var files = dirInfo.GetFiles("*.xml");
                Array.Sort(files, (a, b) => a.Name.CompareTo(b.Name));
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                foreach (var f in files)
                {
                    sb.Append(f.Name).Append(";");
                }
                return sb.ToString();
            }
            catch { return ""; }
        }

        private void PreloadCacheAsync()
        {
            string folder = Extension.Instance.ComaFolderSetting;
            if (!Directory.Exists(folder)) return;

            System.Threading.Tasks.Task.Run(() => {
                string currentState = GetFolderState(folder);

                // Tránh load lại nếu thư mục không có gì thay đổi
                if (currentState == _lastFolderState && _cache.Count > 0) return;

                DoLoadCache(folder);
                _lastFolderState = currentState;
            });
        }

        private void DoLoadCache(string folder)
        {
            var tempCache = new List<CacheItem>();
            try
            {
                string[] files = Directory.GetFiles(folder, "*.xml");
                foreach (var f in files)
                {
                    string[] split = Path.GetFileName(f).Split('.');
                    if (split.Length >= 3 && split[0] == "Comma")
                    {
                        string itemData = "";
                        string description = "";
                        string imgStr = "";
                        bool isFragment = false;
                        using (System.Xml.XmlReader reader = System.Xml.XmlReader.Create(f))
                        {
                            while (reader.Read())
                            {
                                if (reader.NodeType == System.Xml.XmlNodeType.Element)
                                {
                                    if (reader.Name == "Fragment") isFragment = true;
                                    else if (reader.Name == "Archive") break;
                                    else if (isFragment && reader.Name == "item")
                                    {
                                        string nameAttr = reader.GetAttribute("name");
                                        if (nameAttr != null && nameAttr.EndsWith(".Image"))
                                        {
                                            imgStr = reader.ReadElementContentAsString();
                                        }
                                        else if (nameAttr != null && nameAttr.EndsWith(".description"))
                                        {
                                            description = reader.ReadElementContentAsString();
                                        }
                                        else if (nameAttr != null)
                                        {
                                            reader.Skip();
                                        }
                                    }
                                }
                            }
                        }

                        tempCache.Add(new CacheItem { 
                            TabName = split[1], 
                            ItemName = split[2], 
                            FilePath = f, 
                            ItemData = itemData, 
                            ImgStr = imgStr,
                            Description = description 
                        });
                    }
                }
            }
            catch { }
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
            if (_popupPanel.Parent != Instances.ActiveCanvas) Instances.ActiveCanvas.Controls.Add(_popupPanel);

            Point screenPt = this.Control.PointToScreen(new Point(0, this.Control.Height));
            Point clientPt = Instances.ActiveCanvas.PointToClient(screenPt);
            _popupPanel.Location = clientPt;

            if (!_popupPanel.Visible) _popupPanel.Visible = true;
            _popupPanel.BringToFront();
        }

        private Button GetOrCreateButton(int index)
        {
            if (index < _buttonPool.Count) return _buttonPool[index];

            Button itemBtn = new Button();
            itemBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            itemBtn.ImageAlign = ContentAlignment.MiddleLeft;
            itemBtn.TextAlign = ContentAlignment.MiddleLeft;
            itemBtn.FlatStyle = FlatStyle.Flat;
            itemBtn.FlatAppearance.BorderSize = 0;
            itemBtn.BackColor = clrBack;
            itemBtn.ForeColor = clrFirm;
            itemBtn.Height = 28;
            itemBtn.Margin = new Padding(0);
            itemBtn.Cursor = Cursors.Hand;

            itemBtn.MouseEnter += (s, ev) => {
                itemBtn.BackColor = clrTeal;
                itemBtn.ForeColor = clrBack;
            };
            itemBtn.MouseLeave += (s, ev) => {
                itemBtn.BackColor = clrBack;
                itemBtn.ForeColor = clrFirm;
            };

            ContextMenuStrip ctx = new ContextMenuStrip();
            ctx.BackColor = clrBack;

            ToolStripMenuItem menuRename = new ToolStripMenuItem("✏️ Rename");
            menuRename.ForeColor = clrSuccess;
            menuRename.Click += (s, ev) =>
            {
                CacheItem item = (CacheItem)itemBtn.Tag;

                TextBox editBox = new TextBox();
                editBox.Text = item.ItemName;
                editBox.Width = itemBtn.Width;
                editBox.Height = itemBtn.Height;
                editBox.Margin = new Padding(0);
                editBox.BorderStyle = BorderStyle.FixedSingle;
                editBox.BackColor = Color.LightYellow;
                editBox.Font = itemBtn.Font;

                int panelIndex = _popupPanel.Controls.IndexOf(itemBtn);
                itemBtn.Visible = false;
                _popupPanel.Controls.Add(editBox);
                _popupPanel.Controls.SetChildIndex(editBox, panelIndex);

                bool isCommitted = false;
                Action commitRename = () => {
                    if (isCommitted) return;
                    isCommitted = true;
                    string newName = editBox.Text.Trim();

                    if (!string.IsNullOrEmpty(newName) && newName != item.ItemName)
                    {
                        _comaOwner.ChangeItemName(item.TabName, item.ItemName, newName);
                        PreloadCacheAsync(); // Yêu cầu tải lại ngầm
                    }

                    _popupPanel.Controls.Remove(editBox);
                    OnSearching(null, null);
                    this.Control.BeginInvoke((MethodInvoker)delegate { this.TextBox.Focus(); });
                };

                editBox.KeyDown += (snd, args) => {
                    if (args.KeyCode == Keys.Enter) { args.Handled = true; args.SuppressKeyPress = true; commitRename(); }
                    else if (args.KeyCode == Keys.Escape)
                    {
                        isCommitted = true;
                        _popupPanel.Controls.Remove(editBox);
                        itemBtn.Visible = true;
                        this.Control.BeginInvoke((MethodInvoker)delegate { this.TextBox.Focus(); });
                    }
                };

                _popupPanel.BeginInvoke((MethodInvoker)delegate {
                    editBox.Focus();
                    editBox.SelectAll();
                    editBox.LostFocus += (snd, args) => commitRename();
                });
            };

            ToolStripMenuItem menuRemove = new ToolStripMenuItem("🗑️ Remove");
            menuRemove.ForeColor = clrError;
            menuRemove.Click += (s, ev) =>
            {
                CacheItem item = (CacheItem)itemBtn.Tag;
                _comaOwner.RemoveItem(item.TabName, item.ItemName);
                PreloadCacheAsync();
                OnSearching(null, null);
                this.Control.BeginInvoke((MethodInvoker)delegate { this.TextBox.Focus(); });
            };

            ctx.Items.Add(menuRename);
            ctx.Items.Add(menuRemove);
            itemBtn.ContextMenuStrip = ctx;

            itemBtn.MouseDown += (s, ev) =>
            {
                if (ev.Button == MouseButtons.Left)
                {
                    CacheItem item = (CacheItem)itemBtn.Tag;
                    _popupPanel.Visible = false;
                    
                    _isPlaceholder = true;
                    this.Text = "🔍 Search...";
                    this.ForeColor = clrFore;
                    this.BackColor = clrWeak;

                    string dropData = item.ItemData;
                    if (string.IsNullOrEmpty(dropData) && File.Exists(item.FilePath))
                    {
                        try
                        {
                            string text = File.ReadAllText(item.FilePath);
                            if (text.Trim().StartsWith("<Fragment"))
                            {
                                GH_LooseChunk chunk = new GH_LooseChunk("Settings");
                                chunk.Deserialize_Xml(text);
                                if (chunk.Items.Count > 0) dropData = chunk.Items[0].ToString();
                            }
                            else
                            {
                                dropData = text;
                            }
                        }
                        catch { }
                    }

                    ToolStripMenuItem dummyItem = new ToolStripMenuItem();
                    dummyItem.Tag = dropData;
                    _comaOwner.DroppingItem = dummyItem;
                    Instances.ActiveCanvas.ActiveInteraction = new GH_DumpInteraction(Instances.ActiveCanvas, Guid.NewGuid());
                }
            };

            _buttonPool.Add(itemBtn);
            _popupPanel.Controls.Add(itemBtn);
            return itemBtn;
        }

        private void OnSearching(object sender, EventArgs e)
        {
            if (_isPlaceholder) return;

            string keyword = this.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                _popupPanel.Visible = false;
                return;
            }

            // Cập nhật lại cache nếu có sự thay đổi file (ví dụ vừa rename/remove ở button)
            string folder = Extension.Instance.ComaFolderSetting;
            string currentState = GetFolderState(folder);
            if (currentState != _lastFolderState)
            {
                DoLoadCache(folder);
                _lastFolderState = currentState;
            }

            if (_cache.Count == 0) DoLoadCache(folder);

            _popupPanel.SuspendLayout();

            var matches = new List<CacheItem>();
            int maxBtnWidth = 370;

            foreach (var item in _cache)
            {
                if (item.ItemName.ToLower().Contains(keyword) || item.TabName.ToLower().Contains(keyword))
                {
                    matches.Add(item);
                    int w = TextRenderer.MeasureText("  " + item.ItemName, this.Font).Width + 50;
                    if (w > maxBtnWidth) maxBtnWidth = w;
                    if (matches.Count >= 50) break;
                }
            }

            for (int i = 0; i < matches.Count; i++)
            {
                var item = matches[i];
                Button btn = GetOrCreateButton(i);

                if (item.ItemImage == null && !string.IsNullOrEmpty(item.ImgStr))
                {
                    try
                    {
                        Image rawImg = _comaOwner.ConvertStringToImage(item.ImgStr);
                        item.ItemImage = ResizeImage(rawImg, 18, 18);
                    }
                    catch { }
                }

                btn.Text = "  " + item.ItemName;
                btn.Image = item.ItemImage;
                btn.Tag = item;
                btn.Width = maxBtnWidth;

                _sharedToolTip.SetToolTip(btn, $"Tab: {item.TabName}\n{item.Description}");

                if (!btn.Visible) btn.Visible = true;
            }

            for (int i = matches.Count; i < _buttonPool.Count; i++)
            {
                if (_buttonPool[i].Visible) _buttonPool[i].Visible = false;
            }

            if (matches.Count > 0)
            {
                int exactHeight = matches.Count * 28 + 4;
                int panelWidth = maxBtnWidth + 4;

                if (exactHeight > 450)
                {
                    exactHeight = 450;
                    panelWidth += SystemInformation.VerticalScrollBarWidth + 5;
                }
                if (panelWidth > 800) panelWidth = 800;

                _popupPanel.Size = new Size(panelWidth, exactHeight);
                ShowPopup();
            }
            else
            {
                _popupPanel.Visible = false;
            }

            _popupPanel.ResumeLayout();
        }
    }
}