using GH_IO.Serialization;
using GH_IO.Types;
using Grasshopper;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Special;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CommaTool
{
    public class ComaButton : ToolStripSplitButton
    {
        private EtoFormSelectDefinition mSelectDefForm;

        // ĐÃ XÓA: public EtoFormTabItemOptions OptionForm; (Không cần dùng tới form này nữa)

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
                                if (File.Exists(destinationPath))
                                {
                                    File.Delete(destinationPath);
                                }
                                CopyFileToTemp(filePath, destinationPath);
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                    }
                }
            };
            this.Instantiate();
            settings = Extension.Instance.ReadfileXml();
            Commafilenames = Extension.Instance.Getcommafilename();

            Instances.ActiveCanvas.MouseDown += DropBrickClick;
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
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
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
            base.DropDownOpened += DropOpen;
            base.DropDownClosed += DropClosed;

            base.DropDownOpening += ComaButton_DropDownOpening;

            Instances.DocumentEditor.Click += ClickElsewhere;
        }

        private void ComaButton_DropDownOpening(object sender, EventArgs e)
        {
            base.DropDownItems.Clear();
            string folder = Extension.Instance.ComaFolderSetting;
            if (!Directory.Exists(folder)) return;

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
                            AddItem(tabname, itemname, ItemImage, ItemData, description, false);
                        }
                    }
                }
                catch { }
            }
        }
        #endregion

        #region Add/Remove/Change
        public bool AddTab(string TabName)
        {
            if (base.DropDownItems.ContainsKey(TabName)) return false;
            base.DropDownItems.Add(CreateTab(TabName));
            return true;
        }

        public bool AddItem(string TabName, string ItemName, System.Drawing.Image ItemImage, string ItemData, string description, bool Save)
        {
            ToolStripMenuItem Item = new ToolStripMenuItem(ItemName, ItemImage);
            Item.MouseDown += ClickedItem;
            Item.Name = ItemName;
            Item.Tag = ItemData;
            Item.ToolTipText = description;
            Item.AutoToolTip = true;

            // ====================================================================
            // TẠO POPUP RENAME / REMOVE KHI TRỎ CHUỘT
            // ====================================================================
            System.Windows.Forms.FlowLayoutPanel actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            actionPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            actionPanel.Size = new System.Drawing.Size(90, 60);
            actionPanel.Padding = new System.Windows.Forms.Padding(2);
            actionPanel.BackColor = System.Drawing.Color.White;

            // 1. NÚT RENAME (CẢI TIẾN INLINE EDIT)
            System.Windows.Forms.Button btnRename = new System.Windows.Forms.Button();
            btnRename.Text = "Rename";
            btnRename.Size = new System.Drawing.Size(80, 24);
            btnRename.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRename.Click += (s, e) =>
            {
                Item.DropDown.Close(); // Chỉ đóng Menu con chứa 2 nút, giữ nguyên Menu chính đang mở

                ToolStrip parentDropDown = Item.Owner;
                if (parentDropDown == null) return;

                int index = parentDropDown.Items.IndexOf(Item);

                // Tạo một TextBox chèn thẳng vào Menu
                ToolStripTextBox editBox = new ToolStripTextBox();
                editBox.Text = Item.Text;
                editBox.TextBox.BorderStyle = BorderStyle.FixedSingle;
                editBox.BackColor = Color.LightYellow; // Đổi màu nền để dễ nhận diện đang nhập liệu
                editBox.Size = Item.Size;

                parentDropDown.Items.Insert(index, editBox);
                Item.Visible = false; // Tạm giấu Item cũ đi

                editBox.Focus();
                editBox.SelectAll();

                bool isCommitted = false;

                // Hàm thực thi lưu tên
                Action commitRename = () => {
                    if (isCommitted) return;
                    isCommitted = true;
                    string newName = editBox.Text.Trim();

                    if (!string.IsNullOrEmpty(newName) && newName != Item.Name)
                    {
                        this.ChangeItemName(TabName, Item.Name, newName);
                    }
                    parentDropDown.Items.Remove(editBox);
                    Item.Visible = true; // Hiện lại Item (tên đã tự động update)
                };

                // Bắt sự kiện bàn phím
                editBox.KeyDown += (snd, args) => {
                    if (args.KeyCode == Keys.Enter) commitRename(); // Nhấn Enter thì lưu
                    else if (args.KeyCode == Keys.Escape)
                    {
                        isCommitted = true; // Hủy lưu
                        parentDropDown.Items.Remove(editBox);
                        Item.Visible = true;
                    }
                };

                // Click chuột ra ngoài cũng tự động lưu
                editBox.LostFocus += (snd, args) => commitRename();
            };

            // 2. NÚT REMOVE (XÓA NGAY LẬP TỨC)
            System.Windows.Forms.Button btnRemove = new System.Windows.Forms.Button();
            btnRemove.Text = "Remove";
            btnRemove.ForeColor = System.Drawing.Color.Red;
            btnRemove.Size = new System.Drawing.Size(80, 24);
            btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRemove.Click += (s, e) =>
            {
                // Đóng sạch menu và XÓA NGAY KHÔNG CẦN HỎI
                if (Item.Owner is ToolStripDropDown dropDown) dropDown.Close();
                Extension.Instance.Deletexml(Item.Name);
                this.RemoveItem(TabName, ItemName);
            };

            actionPanel.Controls.Add(btnRename);
            actionPanel.Controls.Add(btnRemove);

            System.Windows.Forms.ToolStripControlHost host = new System.Windows.Forms.ToolStripControlHost(actionPanel);
            host.Margin = new System.Windows.Forms.Padding(0);
            Item.DropDownItems.Add(host);

            // ====================================================================

            if (base.DropDownItems.ContainsKey(TabName))
            {
                ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
                if (tab.DropDownItems.ContainsKey(ItemName))
                {
                    return false;
                }
                else
                {
                    tab.DropDownItems.Add(Item);
                }
            }
            else
            {
                ToolStripMenuItem Tab = CreateTab(TabName);
                Tab.DropDownItems.Add(Item);
                base.DropDownItems.Add(Tab);
            }

            if (Save)
            {
                string KeyName = SetKeySettings(TabName, ItemName);
                settings.SetValue(KeyName, ItemData);
                settings.SetValue(KeyName + ".description", description);
                if (ItemImage != null)
                {
                    settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
                }
                settings.WritePersistentSettings();
            }
            return true;
        }

        private ToolStripMenuItem CreateTab(string Name)
        {
            ToolStripMenuItem Tab = new ToolStripMenuItem(Name);
            Tab.Name = Name;
            Tab.MouseDown += ClickedTab;
            return Tab;
        }

        private string SetKeySettings(string TabName, string ItemName)
        {
            return string.Format("Comma.{0}.{1}", TabName, ItemName);
        }

        public void RemoveTab(string TabName)
        {
            base.DropDownItems.RemoveByKey(TabName);
            List<string> tabs = new List<string>();
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Comma") continue;
                if (split[1] != TabName) continue;
                settings.DeleteValue(st);
            }
        }

        public void RemoveItem(string TabName, string ItemName)
        {
            ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
            tab.DropDownItems.RemoveByKey(ItemName);
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Comma") continue;
                if (split[1] != TabName) continue;
                if (split[2] == ItemName)
                {
                    settings.DeleteValue(st);
                    settings.DeleteValue(st + ".Image");
                    break;
                }
            }
        }

        public void ChangeTabName(string PreviousName, string NewName)
        {
            ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(PreviousName, false)[0];
            tab.Name = NewName;
            tab.Text = NewName;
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
        }

        public void ChangeItemName(string TabName, string PreviousName, string NewName)
        {
            ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
            ToolStripMenuItem item = (ToolStripMenuItem)tab.DropDownItems.Find(PreviousName, false)[0];
            item.Name = NewName;
            item.Text = NewName;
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
                settings.SetValue(st, val);
                settings.SetValue(bn + ".Image", valImg);
                break;
            }
        }
        public void CustomSetting()
        {

        }
        #endregion

        #region Click
        private void ClickedButton(object sender, EventArgs e)
        {
            if (SelectDefForm == null)
                SelectDefForm = new EtoFormSelectDefinition(this);

            SelectDefForm.ShowModal();
        }

        // CHUỘT PHẢI LÊN TAB -> ĐỔI TÊN/XÓA TAB INLINE
        private void ClickedTab(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var tab = sender as ToolStripMenuItem;

                // Mở Menu chuôt phải tiện lợi cho Tab
                ContextMenuStrip ctx = new ContextMenuStrip();
                ctx.Items.Add("Rename Tab", null, (s, ev) =>
                {
                    ToolStrip parentDropDown = tab.Owner;
                    if (parentDropDown == null) return;

                    int index = parentDropDown.Items.IndexOf(tab);
                    ToolStripTextBox editBox = new ToolStripTextBox();
                    editBox.Text = tab.Text;
                    editBox.TextBox.BorderStyle = BorderStyle.FixedSingle;
                    editBox.BackColor = Color.LightYellow;

                    parentDropDown.Items.Insert(index, editBox);
                    tab.Visible = false;

                    editBox.Focus();
                    editBox.SelectAll();

                    bool isCommitted = false;
                    Action commitRename = () => {
                        if (isCommitted) return;
                        isCommitted = true;
                        string newName = editBox.Text.Trim();
                        if (!string.IsNullOrEmpty(newName) && newName != tab.Name)
                        {
                            this.ChangeTabName(tab.Name, newName);
                        }
                        parentDropDown.Items.Remove(editBox);
                        tab.Visible = true;
                    };

                    editBox.KeyDown += (snd, args) => {
                        if (args.KeyCode == Keys.Enter) commitRename();
                        else if (args.KeyCode == Keys.Escape)
                        {
                            isCommitted = true;
                            parentDropDown.Items.Remove(editBox);
                            tab.Visible = true;
                        }
                    };
                    editBox.LostFocus += (snd, args) => commitRename();
                });

                ctx.Items.Add("Remove Tab", null, (s, ev) =>
                {
                    this.RemoveTab(tab.Name); // Xóa ngay không cần hỏi
                });

                ctx.Show(Cursor.Position);
            }
        }

        private System.Windows.Forms.ToolStripMenuItem DroppingItem;

        // CHUỘT PHẢI LÊN ITEM (Chỉ mở DropDown ra để chọn nút Rename/Remove cho nhanh)
        private void ClickedItem(object sender, MouseEventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (e.Button == MouseButtons.Left)
            {
                DropDown.Close();
                var parent = item.OwnerItem as ToolStripMenuItem;
                parent.DropDown.Close();
                Instances.ActiveCanvas.ActiveInteraction = new Grasshopper.GUI.Canvas.Interaction.GH_DumpInteraction(Instances.ActiveCanvas, Guid.NewGuid());
                DroppingItem = item;
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Thay vì mở form, chuột phải giờ sẽ xổ cái bảng Rename/Remove ra cho nhanh
                item.ShowDropDown();
            }
        }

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
            Image = Resources.IconOpen;
        }

        private void DropClosed(object sender, EventArgs e)
        {
            Image = Resources.IconClosed;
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

            #region dịch chuyển document về vị trí con trỏ chuột

            PointF cursorPosition = Instances.ActiveCanvas.CursorCanvasPosition;

            float totalX = 0;
            float totalY = 0;
            int objectCount = 0;

            foreach (IGH_DocumentObject obj in DocIO.Document.Objects)
            {
                if (obj is GH_Group) continue;

                PointF pivot = obj.Attributes.Pivot;
                totalX += pivot.X;
                totalY += pivot.Y;
                objectCount++;
            }

            if (objectCount == 0) return;

            float centroidX = totalX / objectCount;
            float centroidY = totalY / objectCount;
            PointF centroid = new PointF(centroidX, centroidY);

            float offsetX = cursorPosition.X - centroid.X;
            float offsetY = cursorPosition.Y - centroid.Y;
            Size offset = new Size((int)Math.Round(offsetX), (int)Math.Round(offsetY));

            DocIO.Document.TranslateObjects(offset, false);

            #endregion

            DocIO.Document.SelectAll();
            DocIO.Document.ExpireSolution();
            DocIO.Document.MutateAllIds();

            Doc.DeselectAll();
            Doc.MergeDocument(DocIO.Document);

            List<IGH_DocumentObject> objects = DocIO.Document.Objects.ToList();
            Doc.UndoUtil.RecordAddObjectEvent("Paste", objects);
            Doc.ScheduleSolution(10);
        }

        private string ConvertImageToString(System.Drawing.Image ItemImage)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream())
            {
                ItemImage.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                string result = Convert.ToBase64String(memStream.ToArray());
                memStream.Close();
                return result;
            }
        }

        public System.Drawing.Image ConvertStringToImage(string ImgStr)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream(Convert.FromBase64String(ImgStr)))
            {
                System.Drawing.Image result = System.Drawing.Image.FromStream(memStream);
                memStream.Close();
                return result;
            }
        }

        public GH_Document Document
        {
            get
            {
                return Grasshopper.Instances.ActiveCanvas.Document;
            }
        }

        public EtoFormSelectDefinition SelectDefForm
        {
            get
            {
                return mSelectDefForm;
            }
            set
            {
                mSelectDefForm = value;
                if (value == null)
                {
                    base.Image = Resources.IconOpen;
                }
                else
                {
                    base.Image = Resources.IconClosed;
                }
            }
        }
    }
}