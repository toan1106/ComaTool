using Comma.GH.Container;
using GH_IO.Serialization;
using GH_IO.Types;
using Grasshopper;
using Grasshopper.GUI.Canvas.Interaction;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Special;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Comma.GH.Container
{
    public class ComaButton : ToolStripSplitButton
    {
        private EtoFormSelectDefinition mSelectDefForm;

        private GH_SettingsServer _settings = new GH_SettingsServer("Comma", true);
        public GH_SettingsServer settings
        {
            get { return _settings; }
            set { _settings = value; }
        }
        private List<string> _commafilenames;
        public List<string> Commafilenames
        {
            get { return _commafilenames; }
            set { _commafilenames = value; }
        }

        // BẢNG MÀU UI ĐỒNG BỘ 100%
        private Color clrBack = ColorTranslator.FromHtml("#FFFFFF");
        private Color clrWeak = ColorTranslator.FromHtml("#F5F5F5");
        private Color clrFore = ColorTranslator.FromHtml("#7F7F7F");
        private Color clrStark = ColorTranslator.FromHtml("#000000");
        private Color clrFirm = ColorTranslator.FromHtml("#333333");
        private Color clrTeal = ColorTranslator.FromHtml("#008C99");
        private Color clrSuccess = ColorTranslator.FromHtml("#20A39E");
        private Color clrError = ColorTranslator.FromHtml("#E30022");

        private string _lastFolderState = "";

        private class MenuItemData
        {
            public string TabName;
            public string ItemName;
            public Image ItemImage;
            public string ItemData;
            public string Description;
            public string FilePath;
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
                    sb.Append(f.Name).Append("|").Append(f.Length).Append("|").Append(f.LastWriteTimeUtc.Ticks).Append(";");
                }
                return sb.ToString();
            }
            catch
            {
                return "";
            }
        }

        #region New
        public ComaButton()
        {
            base.ButtonClick += this.ClickedButton;
            base.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    OpenFileDialog dialog = new OpenFileDialog
                    {
                        Title = "Select XML",
                        Filter = "XML (*.xml)|*.xml",
                        FilterIndex = 1,
                        Multiselect = true
                    };

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string destinationFolder = Extension.Instance.ComaFolderSetting;
                        foreach (string filePath in dialog.FileNames)
                        {
                            string fileName = Path.GetFileName(filePath);
                            string destinationPath = Path.Combine(destinationFolder, fileName);
                            try
                            {
                                if (File.Exists(destinationPath)) File.Delete(destinationPath);
                                CopyFileToTemp(filePath, destinationPath);
                            }
                            catch { }
                        }
                    }
                }
            };
            this.Instantiate();
            settings = Extension.Instance.ReadfileXml();
            Commafilenames = Extension.Instance.Getcommafilename();

            Instances.ActiveCanvas.MouseDown += DropBrickClick;

            PreloadMenuAsync();
        }

        private void PreloadMenuAsync()
        {
            string folder = Extension.Instance.ComaFolderSetting;
            if (!Directory.Exists(folder)) return;

            System.Threading.Tasks.Task.Run(() => {
                string currentState = GetFolderState(folder);
                var parsedData = new List<MenuItemData>();
                string[] files = Directory.GetFiles(folder, "*.xml");

                foreach (string filePath in files)
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(filePath);
                        string[] split = fileInfo.Name.Split('.');

                        if (split.Length >= 3)
                        {
                            string tabname = split[1];
                            string itemname = split[2];
                            string text = File.ReadAllText(filePath);
                            string ItemData = "";
                            System.Drawing.Image ItemImage = null;
                            string description = "";

                            if (text.Trim().StartsWith("<Fragment"))
                            {
                                GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                                try { gH_LooseChunk.Deserialize_Xml(text); } catch { continue; }
                                if (gH_LooseChunk.Items.Count >= 3)
                                {
                                    // Bỏ gán ItemData để tiết kiệm RAM khi duyệt load file
                                    // ItemData = gH_LooseChunk.Items[0].ToString();
                                    string imgStr = gH_LooseChunk.Items[1].ToString();
                                    if (!string.IsNullOrEmpty(imgStr)) ItemImage = ConvertStringToImage(imgStr);
                                    description = gH_LooseChunk.Items[2].ToString();
                                }
                            }
                            else if (text.Contains("<Archive"))
                            {
                                ItemData = text;
                            }

                            parsedData.Add(new MenuItemData
                            {
                                TabName = tabname,
                                ItemName = itemname,
                                ItemImage = ResizeImage(ItemImage, 18, 18),
                                ItemData = ItemData,
                                Description = description,
                                FilePath = filePath
                            });
                        }
                    }
                    catch { }
                }

                if (Instances.ActiveCanvas != null)
                {
                    try
                    {
                        Instances.ActiveCanvas.BeginInvoke((MethodInvoker)delegate {
                            if (_lastFolderState == currentState && base.DropDownItems.Count > 0) return;

                            _lastFolderState = currentState;
                            base.DropDownItems.Clear();
                            foreach (var item in parsedData)
                            {
                                AddItem(item.TabName, item.ItemName, item.ItemImage, item.ItemData, item.Description, false, item.FilePath);
                            }
                        });
                    }
                    catch { }
                }
            });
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

        private void CopyFileToTemp(string sourcePath, string destinationPath)
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                File.Copy(sourcePath, tempFile, overwrite: true);
                File.Move(tempFile, destinationPath);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        private void Instantiate()
        {
            base.Name = "Comma";
            base.Size = new Size(24, 24);
            base.DropDownButtonWidth = 14;
            base.ImageScaling = ToolStripItemImageScaling.None;
            base.Image = Properties.Resources.CommaBox;
            base.ToolTipText = "Manages Grasshopper snippets";

            base.DropDown.Renderer = new ComaMenuRenderer();
            base.DropDown.BackColor = clrBack;

            base.DropDownOpened += DropOpen;
            base.DropDownClosed += DropClosed;
            base.DropDownOpening += ComaButton_DropDownOpening;

            Instances.DocumentEditor.Click += ClickElsewhere;
        }

        private void ComaButton_DropDownOpening(object sender, EventArgs e)
        {
            string folder = Extension.Instance.ComaFolderSetting;
            if (!Directory.Exists(folder)) return;

            string currentState = GetFolderState(folder);
            if (currentState == _lastFolderState && base.DropDownItems.Count > 0)
            {
                return;
            }

            _lastFolderState = currentState;
            base.DropDownItems.Clear();

            string[] files = Directory.GetFiles(folder, "*.xml");
            foreach (string filePath in files)
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(filePath);
                    string[] split = fileInfo.Name.Split('.');

                    if (split.Length >= 3)
                    {
                        string tabname = split[1];
                        string itemname = split[2];
                        string text = File.ReadAllText(filePath);
                        string ItemData = "";
                        System.Drawing.Image ItemImage = null;
                        string description = "";

                        if (text.Trim().StartsWith("<Fragment"))
                        {
                            GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                            gH_LooseChunk.Deserialize_Xml(text);
                            if (gH_LooseChunk.Items.Count >= 3)
                            {
                                ItemData = gH_LooseChunk.Items[0].ToString();
                                string imgStr = gH_LooseChunk.Items[1].ToString();
                                if (!string.IsNullOrEmpty(imgStr)) ItemImage = ConvertStringToImage(imgStr);
                                description = gH_LooseChunk.Items[2].ToString();
                            }
                        }
                        else if (text.Contains("<Archive"))
                        {
                            ItemData = text;
                        }

                        if (!string.IsNullOrEmpty(ItemData))
                        {
                            AddItem(tabname, itemname, ResizeImage(ItemImage, 18, 18), ItemData, description, false);
                        }
                    }
                }
                catch { }
            }
        }
        #endregion

        #region Add/Remove/Change
        private ToolStripMenuItem CreateTab(string Name)
        {
            ToolStripMenuItem Tab = new ToolStripMenuItem("  " + Name);
            Tab.Name = Name;
            Tab.MouseDown += ClickedTab;
            Tab.ForeColor = clrFirm;
            Tab.BackColor = clrBack;

            ToolStripDropDown dropDown = new ToolStripDropDown();
            dropDown.Padding = Padding.Empty;
            dropDown.Margin = Padding.Empty;

            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Name = "Panel_" + Name;
            panel.AutoScroll = true;
            panel.FlowDirection = FlowDirection.TopDown;
            panel.WrapContents = false;
            panel.BackColor = clrBack;
            panel.Margin = Padding.Empty;
            panel.Padding = Padding.Empty;
            panel.MaximumSize = new Size(800, 600);

            ToolStripControlHost host = new ToolStripControlHost(panel);
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;
            host.AutoSize = false;

            dropDown.Items.Add(host);
            Tab.DropDown = dropDown;

            dropDown.Opening += (s, e) => {
                int count = panel.Controls.Count;
                if (count == 0) return;

                int maxW = 200;
                foreach (Control c in panel.Controls)
                {
                    int w = TextRenderer.MeasureText(c.Text, c.Font).Width + 50;
                    if (w > maxW) maxW = w;
                }

                foreach (Control c in panel.Controls) c.Width = maxW;

                int exactHeight = count * 28 + 4;
                int panelW = maxW + 4;

                if (exactHeight > 450)
                {
                    exactHeight = 450;
                    panelW += SystemInformation.VerticalScrollBarWidth + 5;
                }
                if (panelW > 800) panelW = 800;

                panel.Size = new Size(panelW, exactHeight);
                host.Size = panel.Size;
            };

            return Tab;
        }

        public bool AddTab(string TabName)
        {
            if (base.DropDownItems.ContainsKey(TabName)) return false;
            base.DropDownItems.Add(CreateTab(TabName));
            return true;
        }

        public bool AddItem(string TabName, string ItemName, System.Drawing.Image ItemImage, string ItemData, string description, bool Save, string filePath = "")
        {
            ToolStripMenuItem tab;
            if (base.DropDownItems.ContainsKey(TabName))
            {
                tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
            }
            else
            {
                tab = CreateTab(TabName);
                base.DropDownItems.Add(tab);
            }

            FlowLayoutPanel panel = (FlowLayoutPanel)((ToolStripControlHost)tab.DropDown.Items[0]).Control;

            if (panel.Controls.ContainsKey(ItemName)) return false;

            Button itemBtn = new Button();
            itemBtn.Name = ItemName;
            itemBtn.Text = "  " + ItemName;
            itemBtn.Image = ItemImage;
            itemBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            itemBtn.ImageAlign = ContentAlignment.MiddleLeft;
            itemBtn.TextAlign = ContentAlignment.MiddleLeft;
            itemBtn.FlatStyle = FlatStyle.Flat;
            itemBtn.FlatAppearance.BorderSize = 0;
            itemBtn.BackColor = clrBack;
            itemBtn.ForeColor = clrFirm;
            itemBtn.Height = 28;
            itemBtn.Margin = Padding.Empty;
            itemBtn.Cursor = Cursors.Hand;

            ToolTip tt = new ToolTip();
            tt.SetToolTip(itemBtn, $"Tab: {TabName}\n{description}");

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
            ctx.Renderer = new ComaMenuRenderer();

            ToolStripMenuItem menuRename = new ToolStripMenuItem("✏️ Rename");
            menuRename.ForeColor = clrSuccess;
            menuRename.Click += (s, ev) => {
                TextBox editBox = new TextBox();
                editBox.Text = itemBtn.Name;
                editBox.Width = itemBtn.Width;
                editBox.Height = itemBtn.Height;
                editBox.Margin = Padding.Empty;
                editBox.BorderStyle = BorderStyle.FixedSingle;
                editBox.BackColor = Color.LightYellow;
                editBox.Font = itemBtn.Font;

                int index = panel.Controls.IndexOf(itemBtn);
                itemBtn.Visible = false;
                panel.Controls.Add(editBox);
                panel.Controls.SetChildIndex(editBox, index);

                // =================================================================
                // ĐÃ SỬA LỖI ÉP KIỂU TẠI ĐÂY BẰNG CÁCH DÙNG TỪ KHÓA 'AS' AN TOÀN
                // =================================================================
                ToolStripDropDown rootDrop = tab.Owner as ToolStripDropDown;

                tab.DropDown.AutoClose = false;
                if (rootDrop != null) rootDrop.AutoClose = false;

                bool isCommitted = false;
                Action commitRename = () => {
                    if (isCommitted) return;
                    isCommitted = true;
                    string newName = editBox.Text.Trim();
                    if (!string.IsNullOrEmpty(newName) && newName != itemBtn.Name)
                    {
                        ChangeItemName(TabName, itemBtn.Name, newName);
                        _lastFolderState = "";
                    }
                    panel.Controls.Remove(editBox);
                    itemBtn.Visible = true;
                    tab.DropDown.AutoClose = true;
                    tab.DropDown.Close();
                    if (rootDrop != null) { rootDrop.AutoClose = true; rootDrop.Close(); }
                };

                editBox.KeyDown += (snd, args) => {
                    if (args.KeyCode == Keys.Enter) { args.Handled = true; args.SuppressKeyPress = true; commitRename(); }
                    else if (args.KeyCode == Keys.Escape)
                    {
                        isCommitted = true; panel.Controls.Remove(editBox); itemBtn.Visible = true;
                        tab.DropDown.AutoClose = true; if (rootDrop != null) rootDrop.AutoClose = true;
                    }
                };

                panel.BeginInvoke((MethodInvoker)delegate {
                    editBox.Focus();
                    editBox.SelectAll();
                    editBox.LostFocus += (snd, args) => commitRename();
                });
            };

            ToolStripMenuItem menuRemove = new ToolStripMenuItem("🗑️ Remove");
            menuRemove.ForeColor = clrError;
            menuRemove.Click += (s, ev) => {
                RemoveItem(TabName, itemBtn.Name);
                tab.DropDown.Close();

                // Sửa lỗi ép kiểu cho Remove
                ToolStripDropDown rootDrop = tab.Owner as ToolStripDropDown;
                if (rootDrop != null) rootDrop.Close();
                _lastFolderState = "";
            };

            ctx.Items.Add(menuRename);
            ctx.Items.Add(menuRemove);
            itemBtn.ContextMenuStrip = ctx;

            itemBtn.MouseDown += (s, ev) => {
                if (ev.Button == MouseButtons.Left)
                {
                    tab.DropDown.Close();
                    if (this.DropDown != null) this.DropDown.Close();

                    string dropData = ItemData;
                    if (string.IsNullOrEmpty(dropData) && !string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        try
                        {
                            string text = File.ReadAllText(filePath);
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
                    DroppingItem = dummyItem;
                    Instances.ActiveCanvas.ActiveInteraction = new GH_DumpInteraction(Instances.ActiveCanvas, Guid.NewGuid());
                }
            };

            panel.Controls.Add(itemBtn);

            if (Save)
            {
                string KeyName = SetKeySettings(TabName, ItemName);
                settings.SetValue(KeyName, ItemData);
                settings.SetValue(KeyName + ".description", description);
                if (ItemImage != null) settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
                settings.WritePersistentSettings();
            }
            return true;
        }

        private string SetKeySettings(string TabName, string ItemName)
        {
            return string.Format("Comma.{0}.{1}", TabName, ItemName);
        }

        public void RemoveTab(string TabName)
        {
            base.DropDownItems.RemoveByKey(TabName);
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Comma") continue;
                if (split[1] != TabName) continue;
                settings.DeleteValue(st);
            }
            RemoveTabFiles(TabName);
        }

        public void ChangeTabName(string PreviousName, string NewName)
        {
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Comma") continue;
                if (split[1] != PreviousName) continue;
                string val = settings.GetValue(st, string.Empty);
                settings.DeleteValue(st);
                var bn = st.Replace(PreviousName, NewName);
                settings.SetValue(bn, val);
            }
            RenameTabFiles(PreviousName, NewName);
        }

        public void RemoveItem(string TabName, string ItemName)
        {
            if (base.DropDownItems.ContainsKey(TabName))
            {
                ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
                if (tab.DropDown.Items.Count > 0 && tab.DropDown.Items[0] is ToolStripControlHost host)
                {
                    FlowLayoutPanel panel = host.Control as FlowLayoutPanel;
                    var btn = panel.Controls.Find(ItemName, false).FirstOrDefault();
                    if (btn != null) panel.Controls.Remove(btn);
                }
            }
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Comma") continue;
                if (split[1] != TabName) continue;
                if (split[2] != ItemName) continue;
                settings.DeleteValue(st);
                settings.DeleteValue(st + ".Image");
                break;
            }
            RemoveItemFile(TabName, ItemName);
        }

        public void ChangeItemName(string TabName, string PreviousName, string NewName)
        {
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Comma") continue;
                if (split[1] != TabName) continue;
                if (split[2] != PreviousName) continue;
                string val = settings.GetValue(st, string.Empty);
                string valImg = settings.GetValue(st + ".Image", string.Empty);
                settings.DeleteValue(st);
                settings.DeleteValue(st + ".Image");
                var bn = st.Replace(PreviousName, NewName);
                settings.SetValue(bn, val);
                settings.SetValue(bn + ".Image", valImg);
                break;
            }
            RenameItemFile(TabName, PreviousName, NewName);
        }

        public void RenameTabFiles(string oldTabName, string newTabName)
        {
            try
            {
                string folder = Extension.Instance.ComaFolderSetting;
                if (!Directory.Exists(folder)) return;
                string[] files = Directory.GetFiles(folder, $"*.{oldTabName}.*.xml");
                foreach (var oldFile in files)
                {
                    string fileName = Path.GetFileName(oldFile);
                    string newFileName = fileName.Replace($".{oldTabName}.", $".{newTabName}.");
                    string newFile = Path.Combine(folder, newFileName);
                    if (!File.Exists(newFile)) File.Move(oldFile, newFile);
                }
            }
            catch { }
        }

        public void RemoveTabFiles(string tabName)
        {
            try
            {
                string folder = Extension.Instance.ComaFolderSetting;
                if (!Directory.Exists(folder)) return;
                string[] files = Directory.GetFiles(folder, $"*.{tabName}.*.xml");
                foreach (var f in files) File.Delete(f);
            }
            catch { }
        }

        public void RenameItemFile(string tabName, string oldItemName, string newItemName)
        {
            try
            {
                string folder = Extension.Instance.ComaFolderSetting;
                if (!Directory.Exists(folder)) return;
                string[] files = Directory.GetFiles(folder, $"*.{tabName}.{oldItemName}.xml");
                foreach (var oldFile in files)
                {
                    string fileName = Path.GetFileName(oldFile);
                    string newFileName = fileName.Replace($".{tabName}.{oldItemName}.", $".{tabName}.{newItemName}.");
                    string newFile = Path.Combine(folder, newFileName);
                    if (!File.Exists(newFile)) File.Move(oldFile, newFile);
                }
            }
            catch { }
        }

        public void RemoveItemFile(string tabName, string itemName)
        {
            try
            {
                string folder = Extension.Instance.ComaFolderSetting;
                if (!Directory.Exists(folder)) return;
                string[] files = Directory.GetFiles(folder, $"*.{tabName}.{itemName}.xml");
                foreach (var f in files) File.Delete(f);
            }
            catch { }
        }
        #endregion

        #region Click
        private void ClickedButton(object sender, EventArgs e)
        {
            ComaButton_DropDownOpening(this, EventArgs.Empty);

            if (SelectDefForm != null)
            {
                SelectDefForm.Dispose();
                SelectDefForm = null;
            }

            SelectDefForm = new EtoFormSelectDefinition(this);
            SelectDefForm.ShowModal();
        }

        private void ClickedTab(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var tab = sender as ToolStripMenuItem;
                ToolStripDropDown parentDropDown = tab.Owner as ToolStripDropDown;
                if (parentDropDown == null) return;

                parentDropDown.AutoClose = false;

                ContextMenuStrip ctx = new ContextMenuStrip();
                ctx.BackColor = clrBack;
                ctx.Renderer = new ComaMenuRenderer();

                ToolStripMenuItem menuRenameTab = new ToolStripMenuItem("✏️ Rename Tab");
                menuRenameTab.ForeColor = clrSuccess;
                menuRenameTab.Click += (s, ev) =>
                {
                    tab.DropDown.Close();

                    int index = parentDropDown.Items.IndexOf(tab);
                    ToolStripTextBox editBox = new ToolStripTextBox();
                    editBox.Text = tab.Text;
                    editBox.TextBox.BorderStyle = BorderStyle.FixedSingle;
                    editBox.BackColor = Color.LightYellow;
                    editBox.AutoSize = false;
                    editBox.Size = tab.Size;

                    parentDropDown.SuspendLayout();
                    tab.Visible = false;
                    parentDropDown.Items.Insert(index, editBox);
                    parentDropDown.ResumeLayout();

                    bool isCommitted = false;
                    Action commitRename = () => {
                        if (isCommitted) return;
                        isCommitted = true;
                        string newName = editBox.Text.Trim();
                        if (!string.IsNullOrEmpty(newName) && newName != tab.Name)
                        {
                            ChangeTabName(tab.Name, newName);
                            _lastFolderState = "";
                        }

                        if (parentDropDown.IsHandleCreated)
                        {
                            parentDropDown.BeginInvoke((MethodInvoker)delegate {
                                parentDropDown.Items.Remove(editBox);
                                tab.Visible = true;
                                parentDropDown.AutoClose = true;
                                parentDropDown.Close();
                            });
                        }
                    };

                    editBox.TextBox.KeyDown += (snd, args) => {
                        if (args.KeyCode == Keys.Enter)
                        {
                            args.Handled = true; args.SuppressKeyPress = true;
                            commitRename();
                        }
                        else if (args.KeyCode == Keys.Escape)
                        {
                            isCommitted = true;
                            if (parentDropDown.IsHandleCreated)
                            {
                                parentDropDown.BeginInvoke((MethodInvoker)delegate {
                                    parentDropDown.Items.Remove(editBox);
                                    tab.Visible = true;
                                    parentDropDown.AutoClose = true;
                                });
                            }
                        }
                    };

                    parentDropDown.BeginInvoke((MethodInvoker)delegate {
                        editBox.Focus();
                        editBox.SelectAll();
                        editBox.TextBox.LostFocus += (snd, args) => commitRename();
                    });
                };

                ToolStripMenuItem menuRemoveTab = new ToolStripMenuItem("🗑️ Remove Tab");
                menuRemoveTab.ForeColor = clrError;
                menuRemoveTab.Click += (s, ev) =>
                {
                    RemoveTab(tab.Name);
                    parentDropDown.AutoClose = true;
                    parentDropDown.Close();
                    _lastFolderState = "";
                };

                ctx.Items.Add(menuRenameTab);
                ctx.Items.Add(menuRemoveTab);

                ctx.Closed += (s, ev) => {
                    if (tab.Visible) parentDropDown.AutoClose = true;
                };
                ctx.Show(Cursor.Position);
            }
        }

        public System.Windows.Forms.ToolStripMenuItem DroppingItem;

        private void DropBrickClick(object sender, MouseEventArgs e)
        {
            DropDown.Close();
            if (e.Button != MouseButtons.Left) return;
            if (DroppingItem != null)
            {
                DropBrick(DroppingItem);
                DroppingItem = null;
            }
        }

        private void DropOpen(object sender, EventArgs e)
        {
            Image = Properties.Resources.CommaBox;
        }

        private void DropClosed(object sender, EventArgs e)
        {
            Image = Properties.Resources.CommaBox;
        }

        private void ClickElsewhere(object sender, EventArgs e)
        {
            DropDown.Close(ToolStripDropDownCloseReason.AppClicked);
        }
        #endregion

        #region Capture/Drop
        public string CaptureObjects()
        {
            GH_DocumentIO DocIO = new GH_DocumentIO(Document);
            DocIO.Copy(GH_ClipboardType.System, true);

            return System.Windows.Forms.Clipboard.GetText();
        }

        public Bitmap CaptureImage(System.Windows.Forms.CheckState RhinoView)
        {
            Document.DeselectAll();

            Bitmap image = null;
            if (RhinoView == CheckState.Checked)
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

        #endregion

        public void DropBrick(System.Windows.Forms.ToolStripMenuItem Item)
        {
            GH_Document Doc = null;

            if (Instances.ActiveCanvas.IsDocument)
            {
                Doc = Document;
            }
            else
            {
                Doc = Instances.DocumentServer.AddNewDocument();
                Instances.ActiveCanvas.Document = Doc;
            }

            byte[] data = System.Text.Encoding.Default.GetBytes((string)Item.Tag);
            string xml = System.Text.ASCIIEncoding.ASCII.GetString(data);
            System.Windows.Forms.Clipboard.SetText(xml);

            GH_DocumentIO DocIO = new GH_DocumentIO();
            DocIO.Paste(GH_ClipboardType.System);
            System.Windows.Forms.Clipboard.Clear();

            PointF cursorPosition = Instances.ActiveCanvas.CursorCanvasPosition;
            float totalX = 0; float totalY = 0; int objectCount = 0;

            foreach (IGH_DocumentObject obj in DocIO.Document.Objects)
            {
                if (obj is GH_Group) continue;

                PointF pivot = obj.Attributes.Pivot;
                totalX += pivot.X; totalY += pivot.Y; objectCount++;
            }

            if (objectCount == 0) return;

            float centroidX = totalX / objectCount;
            float centroidY = totalY / objectCount;
            PointF centroid = new PointF(centroidX, centroidY);

            float offsetX = cursorPosition.X - centroid.X;
            float offsetY = cursorPosition.Y - centroid.Y;
            Size offset = new Size((int)Math.Round(offsetX), (int)Math.Round(offsetY));

            DocIO.Document.TranslateObjects(offset, false);

            DocIO.Document.SelectAll();
            DocIO.Document.ExpireSolution();
            DocIO.Document.MutateAllIds();

            Doc.DeselectAll();
            Doc.MergeDocument(DocIO.Document);

            List<IGH_DocumentObject> objects = DocIO.Document.Objects.ToList();
            Doc.UndoUtil.RecordAddObjectEvent("Paste", objects);
            Doc.ScheduleSolution(10);
        }

        public System.Drawing.Image ConvertStringToImage(string ImgStr)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream(Convert.FromBase64String(ImgStr)))
            {
                System.Drawing.Image result = System.Drawing.Image.FromStream(memStream);
                return result;
            }
        }

        private string ConvertImageToString(System.Drawing.Image ItemImage)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream())
            {
                ItemImage.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                string result = Convert.ToBase64String(memStream.ToArray());
                return result;
            }
        }

        public GH_Document Document
        {
            get { return Grasshopper.Instances.ActiveCanvas.Document; }
        }

        public EtoFormSelectDefinition SelectDefForm
        {
            get { return mSelectDefForm; }
            set { mSelectDefForm = value; base.Image = Properties.Resources.CommaBox; }
        }
    }

    public class ComaMenuRenderer : ToolStripProfessionalRenderer
    {
        private Color clrTeal = ColorTranslator.FromHtml("#008C99");
        private Color clrBack = ColorTranslator.FromHtml("#FFFFFF");

        public ComaMenuRenderer() : base(new ComaColorTable())
        {
            this.RoundedEdges = false;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected)
            {
                Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);
                using (SolidBrush brush = new SolidBrush(clrTeal))
                {
                    e.Graphics.FillRectangle(brush, rc);
                }
            }
            else
            {
                Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);
                using (SolidBrush brush = new SolidBrush(e.Item.BackColor))
                {
                    e.Graphics.FillRectangle(brush, rc);
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Selected)
            {
                e.TextColor = clrBack;
            }
            base.OnRenderItemText(e);
        }
    }

    public class ComaColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => ColorTranslator.FromHtml("#FFFFFF");
        public override Color ImageMarginGradientBegin => ColorTranslator.FromHtml("#FFFFFF");
        public override Color ImageMarginGradientMiddle => ColorTranslator.FromHtml("#FFFFFF");
        public override Color ImageMarginGradientEnd => ColorTranslator.FromHtml("#FFFFFF");
        public override Color MenuBorder => ColorTranslator.FromHtml("#A6A6A6");
        public override Color MenuItemBorder => Color.Transparent;
    }
}