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

        private Color clrBack = ColorTranslator.FromHtml("#FFFFFF");
        private Color clrWeak = ColorTranslator.FromHtml("#F5F5F5");
        private Color clrFore = ColorTranslator.FromHtml("#7F7F7F");
        private Color clrStark = ColorTranslator.FromHtml("#000000");
        private Color clrFirm = ColorTranslator.FromHtml("#333333");
        private Color clrTeal = ColorTranslator.FromHtml("#008C99");
        private Color clrSuccess = ColorTranslator.FromHtml("#20A39E");
        private Color clrError = ColorTranslator.FromHtml("#E30022");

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
                LoadCache(runAsync: true);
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

            this.TextChanged += OnSearching;
        }

        private void LoadCache(bool runAsync)
        {
            if (runAsync) System.Threading.Tasks.Task.Run(() => DoLoadCache());
            else DoLoadCache();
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

        private void OnSearching(object sender, EventArgs e)
        {
            if (_isPlaceholder) return;

            string keyword = this.Text.Trim().ToLower();

            _popupPanel.SuspendLayout();
            foreach (Control ctrl in _popupPanel.Controls) ctrl.Dispose();
            _popupPanel.Controls.Clear();

            if (string.IsNullOrEmpty(keyword))
            {
                _popupPanel.Visible = false;
                _popupPanel.ResumeLayout();
                return;
            }

            if (_cache.Count == 0) LoadCache(runAsync: false);

            int maxBtnWidth = 370;
            int tempCount = 0;

            foreach (var item in _cache)
            {
                if (item.ItemName.ToLower().Contains(keyword) || item.TabName.ToLower().Contains(keyword))
                {
                    int w = TextRenderer.MeasureText("  " + item.ItemName, this.Font).Width + 50;
                    if (w > maxBtnWidth) maxBtnWidth = w;

                    tempCount++;
                    if (tempCount >= 50) break; 
                }
            }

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

                    itemBtn.BackColor = clrBack;
                    itemBtn.ForeColor = clrFirm;
                    itemBtn.Width = maxBtnWidth;
                    itemBtn.Height = 28;
                    itemBtn.Margin = new Padding(0);
                    itemBtn.Cursor = Cursors.Hand;

                    ToolTip tt = new ToolTip();
                    tt.SetToolTip(itemBtn, $"Tab: {item.TabName}\n{item.Description}");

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
                        TextBox editBox = new TextBox();
                        editBox.Text = item.ItemName;
                        editBox.Width = itemBtn.Width;
                        editBox.Height = itemBtn.Height;
                        editBox.Margin = new Padding(0);
                        editBox.BorderStyle = BorderStyle.FixedSingle;
                        editBox.BackColor = Color.LightYellow;
                        editBox.Font = itemBtn.Font;

                        int index = _popupPanel.Controls.IndexOf(itemBtn);

                        itemBtn.Visible = false;
                        _popupPanel.Controls.Add(editBox);
                        _popupPanel.Controls.SetChildIndex(editBox, index);

                        bool isCommitted = false;
                        Action commitRename = () => {
                            if (isCommitted) return;
                            isCommitted = true;
                            string newName = editBox.Text.Trim();

                            if (!string.IsNullOrEmpty(newName) && newName != item.ItemName)
                            {
                                _comaOwner.ChangeItemName(item.TabName, item.ItemName, newName);
                                LoadCache(runAsync: false);
                            }

                            _popupPanel.Controls.Remove(editBox);
                            OnSearching(null, null);

                            this.Control.BeginInvoke((MethodInvoker)delegate {
                                this.TextBox.Focus();
                            });
                        };

                        editBox.KeyDown += (snd, args) => {
                            if (args.KeyCode == Keys.Enter)
                            {
                                args.Handled = true;
                                args.SuppressKeyPress = true;
                                commitRename();
                            }
                            else if (args.KeyCode == Keys.Escape)
                            {
                                isCommitted = true;
                                _popupPanel.Controls.Remove(editBox);
                                itemBtn.Visible = true;
                                this.Control.BeginInvoke((MethodInvoker)delegate {
                                    this.TextBox.Focus();
                                });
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
                        _comaOwner.RemoveItem(item.TabName, item.ItemName);
                        LoadCache(runAsync: false);
                        OnSearching(null, null);

                        this.Control.BeginInvoke((MethodInvoker)delegate {
                            this.TextBox.Focus();
                        });
                    };

                    ctx.Items.Add(menuRename);
                    ctx.Items.Add(menuRemove);
                    itemBtn.ContextMenuStrip = ctx;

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
                    if (resultCount >= 50) break; 
                }
            }

            if (resultCount > 0)
            {
                int exactHeight = resultCount * 28 + 4; 
                int panelWidth = maxBtnWidth + 4; 

                if (exactHeight > 450)
                {
                    exactHeight = 450; 
                    panelWidth += SystemInformation.VerticalScrollBarWidth + 5;
                }

                if (panelWidth > 800) panelWidth = 800; 

                _popupPanel.Size = new Size(panelWidth, exactHeight);
            }

            _popupPanel.ResumeLayout();

            if (resultCount > 0) ShowPopup();
            else _popupPanel.Visible = false;
        }
    }
}