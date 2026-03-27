using Eto.Drawing;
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
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Bitmap = System.Drawing.Bitmap;
using PointF = System.Drawing.PointF;
using Size = System.Drawing.Size;

namespace CommaTool
{
    public class ComaButton : ToolStripSplitButton
    {
        private FormSelectDefinition mSelectDefForm;
        public FormTabItemOptions OptionForm;
        //public FormItemImage ImageForm;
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

            // Xóa gọi Load() ở đây, vì ta đã chuyển sang Lazy Loading bằng DropDownOpening

            Instances.ActiveCanvas.MouseDown += DropBrickClick;
        }

        private void CopyFileToTemp(string sourcePath, string destinationPath)
        {
            string tempFile = Path.GetTempFileName(); // Tạo file tạm

            try
            {
                File.Copy(sourcePath, tempFile, overwrite: true); // Sao chép tới file tạm
                File.Move(tempFile, destinationPath); // Di chuyển file tạm tới đích
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile); // Xóa file tạm nếu tồn tại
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

            // ĐĂNG KÝ SỰ KIỆN LAZY LOADING TẠI ĐÂY
            base.DropDownOpening += ComaButton_DropDownOpening;

            Instances.DocumentEditor.Click += ClickElsewhere;
        }

        // HÀM AUTOLOAD THÔNG MINH (Quét thư mục mỗi lần bấm mở Menu)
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

                        // Bóc tách XML dựa trên định dạng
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

                        // Nếu có dữ liệu hợp lệ thì AddItem
                        if (!string.IsNullOrEmpty(ItemData))
                        {
                            AddItem(tabname, itemname, ItemImage, ItemData, description, false);
                        }
                    }
                }
                catch { } // Lỗi file nào thì bỏ qua file đó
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
                settings.SetValue(KeyName + ".description", description); // Đã sửa lỗi lưu ItemData thành description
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
                SelectDefForm = new FormSelectDefinition(this);
            SelectDefForm.ShowDialog();
        }

        private void ClickedTab(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var tab = sender as System.Windows.Forms.ToolStripMenuItem;
                if (OptionForm == null)
                    OptionForm = new FormTabItemOptions(this, tab, false);
            }
        }

        private System.Windows.Forms.ToolStripMenuItem DroppingItem;

        private void ClickedItem(object sender, MouseEventArgs e)
        {
            var item = sender as System.Windows.Forms.ToolStripMenuItem;
            if (e.Button == MouseButtons.Left)
            {
                DropDown.Close();
                var parent = item.OwnerItem as System.Windows.Forms.ToolStripMenuItem;
                parent.DropDown.Close();
                Instances.ActiveCanvas.ActiveInteraction = new Grasshopper.GUI.Canvas.Interaction.GH_DumpInteraction(Instances.ActiveCanvas, Guid.NewGuid());
                DroppingItem = item;
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (OptionForm == null)
                    OptionForm = new FormTabItemOptions(this, item, true);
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
            DropDown.Close(System.Windows.Forms.ToolStripDropDownCloseReason.AppClicked);
        }
        #endregion

        #region Capture/Drop
        public string CaptureObjects()
        {
            GH_DocumentIO DocIO = new GH_DocumentIO(Document);
            DocIO.Copy(GH_ClipboardType.System, true);
            return System.Text.Encoding.Default.GetString(System.Text.ASCIIEncoding.ASCII.GetBytes(System.Windows.Forms.Clipboard.GetText()));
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

        // HÀM DROPBRICK ĐÃ ĐƯỢC CẢI TIẾN - CHỐNG LỖI PASTE
        public void DropBrick(System.Windows.Forms.ToolStripMenuItem Item)
        {
            GH_Document activeDoc = Instances.ActiveCanvas.Document;
            if (activeDoc == null)
            {
                activeDoc = Instances.DocumentServer.AddNewDocument();
                Instances.ActiveCanvas.Document = activeDoc;
            }

            string rawText = Item.Tag as string;
            if (string.IsNullOrEmpty(rawText))
            {
                System.Windows.Forms.MessageBox.Show("Lỗi: Dữ liệu Tag trống hoặc không phải chuỗi văn bản!");
                return;
            }

            string finalGhXml = rawText;

            // Xử lý bóc vỏ Fragment nếu có
            if (rawText.Trim().StartsWith("<Fragment"))
            {
                try
                {
                    System.Xml.XmlDocument xDoc = new System.Xml.XmlDocument();
                    xDoc.LoadXml(rawText);
                    System.Xml.XmlNode dataNode = xDoc.SelectSingleNode("//item[not(contains(@name, '.Image')) and not(contains(@name, '.description'))]");
                    if (dataNode != null) finalGhXml = dataNode.InnerText.Trim();
                }
                catch { }
            }

            // Nếu không phải Archive, thử Decrypt (Nhớ uncomment mã Decrypt nếu cần thiết)
            if (!finalGhXml.Contains("<Archive"))
            {
                try
                {
                    // Đổi tên class CommaSecurity nếu project của bạn đặt tên khác
                    // string decryptedXml = CommaSecurity.Decrypt(finalGhXml, "abc#d%^A&(!gW");
                    // if (!string.IsNullOrEmpty(decryptedXml) && decryptedXml.Contains("<Archive"))
                    // {
                    //     finalGhXml = decryptedXml;
                    // }
                }
                catch { }
            }

            // Chốt chặn cuối cùng
            if (!finalGhXml.Contains("<Archive"))
            {
                System.Windows.Forms.MessageBox.Show("Dữ liệu XML không hợp lệ hoặc giải mã thất bại!");
                return;
            }

            HashSet<Guid> existingIds = new HashSet<Guid>();
            foreach (IGH_DocumentObject obj in activeDoc.Objects)
            {
                existingIds.Add(obj.InstanceGuid);
            }

            try
            {
                System.Windows.Forms.Clipboard.SetText(finalGhXml);
                GH_DocumentIO docIO = new GH_DocumentIO(activeDoc);
                docIO.Paste(GH_ClipboardType.System);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi Clipboard: " + ex.Message);
                return;
            }
            finally
            {
                try { System.Windows.Forms.Clipboard.Clear(); } catch { }
            }

            List<IGH_DocumentObject> newObjects = new List<IGH_DocumentObject>();
            foreach (IGH_DocumentObject obj in activeDoc.Objects)
            {
                if (!existingIds.Contains(obj.InstanceGuid))
                {
                    newObjects.Add(obj);
                }
            }

            if (newObjects.Count == 0) return;

            float totalX = 0;
            float totalY = 0;
            int validObjectCount = 0;

            activeDoc.DeselectAll();

            foreach (IGH_DocumentObject obj in newObjects)
            {
                obj.Attributes.Selected = true;

                if (obj is Grasshopper.Kernel.Special.GH_Group) continue;

                PointF pivot = obj.Attributes.Pivot;
                totalX += pivot.X;
                totalY += pivot.Y;
                validObjectCount++;
            }

            if (validObjectCount > 0)
            {
                float centroidX = totalX / validObjectCount;
                float centroidY = totalY / validObjectCount;

                PointF cursorPosition = Instances.ActiveCanvas.CursorCanvasPosition;
                float offsetX = cursorPosition.X - centroidX;
                float offsetY = cursorPosition.Y - centroidY;

                Size offset = new Size((int)Math.Round(offsetX), (int)Math.Round(offsetY));

                activeDoc.TranslateObjects(offset, true);
            }

            activeDoc.UndoUtil.RecordAddObjectEvent("Drop Brick", newObjects);
            activeDoc.ScheduleSolution(10);
        }
        #endregion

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

        public FormSelectDefinition SelectDefForm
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