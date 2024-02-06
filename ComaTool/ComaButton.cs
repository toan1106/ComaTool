using Grasshopper;
using Grasshopper.Kernel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Linq;
using GH_IO.Serialization;
using GH_IO.Types;


namespace ComaTool
{
    public class ComaButton : ToolStripSplitButton
    {
        private FormSelectDefinition mSelectDefForm;
        public FormTabItemOptions OptionForm;
        public FormItemImage ImageForm;
        private GH_SettingsServer _settings= new GH_SettingsServer("Coma", true);
        public GH_SettingsServer settings
        { get { return _settings; }
           set { _settings = value; Load(); }
        }
        #region New
        public ComaButton()
        {
            base.ButtonClick += this.ClickedButton;
            this.Instantiate();
            ReadfileXml();
            this.Load();
            Instances.ActiveCanvas.MouseDown += DropBrickClick;
        }

        private void Instantiate()
        {
            base.Name = "Coma";
            base.Size = new Size(24, 24);
            base.DropDownButtonWidth = 14;
            base.ImageScaling = ToolStripItemImageScaling.None;
            base.Image = Properties.Resources.ComaBox;
            base.ToolTipText = "Manages Grasshopper snippets";
            base.DropDownOpened += DropOpen;
            base.DropDownClosed += DropClosed;
            Instances.DocumentEditor.Click += ClickElsewhere;
        }
        public void ReadfileXml()
        {
            GH_SettingsServer newsettings = new GH_SettingsServer("newsetting", true);
            string settingsFolder = Folders.SettingsFolder;
            string newpath = settingsFolder + "Coma";
            string[] fileArray = Directory.GetFiles(newpath);
            foreach (var item in fileArray)
            {
                FileInfo fileInfo = new FileInfo(item);
                string KeyName = fileInfo.Name.Replace(".xml", "");
                string text = File.ReadAllText(item);
                if (string.IsNullOrEmpty(text))
                {
                    return;
                }

                GH_LooseChunk gH_LooseChunk = new GH_LooseChunk("Settings");
                gH_LooseChunk.Deserialize_Xml(text);
                newsettings.SetValue(KeyName, gH_LooseChunk.Items[0].ToString());
                newsettings.SetValue(KeyName + ".Image", gH_LooseChunk.Items[1].ToString());
                //newsettings.WritePersistentSettings();
            }
            settings = newsettings;
        }
        private void Load()
        {
            base.DropDownItems.Clear();
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split.Length != 3) continue;
                if (split[0] != "Coma") continue;
                string TabName = split[1];
                string ItemName = split[2];
                string ItemData = settings.GetValue(st, string.Empty);
                if (ItemData != string.Empty)
                {
                    string ImgStr = settings.GetValue(st + ".Image", string.Empty);
                    Image ItemImage = null;
                    if (ImgStr != string.Empty) ItemImage = ConvertStringToImage(ImgStr);
                    AddItem(TabName, ItemName, ItemImage, ItemData, false);
                }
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

        public bool AddItem(string TabName, string ItemName, System.Drawing.Image ItemImage, string ItemData, bool Save)
        {
            ToolStripMenuItem Item = new ToolStripMenuItem(ItemName, ItemImage);
            Item.MouseDown += ClickedItem;
            Item.MouseHover += HoverItem;
            Item.MouseLeave += LeaveItem;
            Item.Name = ItemName;
            Item.Tag = ItemData;

            if (base.DropDownItems.ContainsKey(TabName))
            {
                ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
                if (tab.DropDownItems.ContainsKey(ItemName))
                {
                    MessageBox.Show("A block already exists with that name, try another please.", "Invalid name", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                //string KeyName = SetKeySettings(TabName, ItemName);
                //Grasshopper.Instances.Settings.SetValue(KeyName, ItemData);
                //Grasshopper.Instances.Settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
                //Grasshopper.Instances.Settings.WritePersistentSettings();

                string KeyName = SetKeySettings(TabName, ItemName);
                settings.SetValue(KeyName, ItemData);
                settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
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
            return string.Format("Coma.{0}.{1}", TabName, ItemName);
        }

        public void RemoveTab(string TabName)
        {
            base.DropDownItems.RemoveByKey(TabName);
            List<string> tabs = new List<string>();
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Coma") continue;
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
                if (split[0] != "Coma") continue;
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
                if (split[0] != "Coma") continue;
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
                if (split[0] != "Coma") continue;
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
                Instances.ActiveCanvas.ActiveInteraction = new Grasshopper.GUI.Canvas.Interaction.GH_DumpInteraction(Instances.ActiveCanvas);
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

        private void HoverItem(object sender, EventArgs e)
        {
            var item = sender as System.Windows.Forms.ToolStripMenuItem;
            var tab = item.OwnerItem as System.Windows.Forms.ToolStripMenuItem;
            tab.DropDown.AutoClose = false;
            if (ImageForm == null)
            {
                ImageForm = new FormItemImage(this, item);
            }
        }

        private void LeaveItem(object sender, EventArgs e)
        {
            var item = sender as System.Windows.Forms.ToolStripMenuItem;
            var tab = item.OwnerItem as System.Windows.Forms.ToolStripMenuItem;
            tab.DropDown.AutoClose = true;
            if (ImageForm != null)
            {
                ImageForm.Dispose();
                ImageForm.Close();
                ImageForm = null;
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

            GH_DocumentIO DocIO = new GH_DocumentIO(Doc);
            DocIO.Paste(GH_ClipboardType.System);
            System.Windows.Forms.Clipboard.Clear();

            PointF Mypivot = Instances.ActiveCanvas.CursorCanvasPosition;
            int mayorX = int.MaxValue;
            int mayorY = int.MaxValue;

            foreach (IGH_DocumentObject obj in DocIO.Document.Objects)
            {
                // If Not (obj.Name.Equals("Group")) Then
                PointF pivot = obj.Attributes.Pivot;
                if (pivot.X < mayorX) mayorX = (int)pivot.X;
                if (pivot.Y < mayorY) mayorY = (int)pivot.Y;
                // End If
            }

            Size offset = new Size((int)(Mypivot.X - mayorX), (int)(Mypivot.Y - mayorY));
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
        #endregion
        private string ConvertImageToString(Image ItemImage)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream())
            {
                ItemImage.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                string result = Convert.ToBase64String(memStream.ToArray());
                memStream.Close();
                return result;
            }
        }

        private Image ConvertStringToImage(string ImgStr)
        {
            using (MemoryStream memStream = new System.IO.MemoryStream(Convert.FromBase64String(ImgStr)))
            {
                Image result = Image.FromStream(memStream);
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
                    base.Image = ComaTool.Resources.IconClosed;
                }
                else
                {
                    base.Image = ComaTool.Resources.IconOpen;
                }
            }
        }

    }

}
