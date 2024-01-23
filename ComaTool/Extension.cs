using Grasshopper;
using Grasshopper.Kernel;
using Rhino;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Resources;
using System.Xml.Linq;
using System.Linq;
using Grasshopper.GUI.Canvas;
using System.Reflection;

namespace ComaTool
{
    public class SetupComa : GH_AssemblyPriority
    {
        public override GH_LoadingInstruction PriorityLoad()
        {
            Instances.CanvasCreated += AppendBrickBox;
            return GH_LoadingInstruction.Proceed;
        }

        private void AppendBrickBox(GH_Canvas canvas)
        {
            Instances.CanvasCreated -= AppendBrickBox;
            Type editorType = typeof(Grasshopper.GUI.GH_DocumentEditor);
            BindingFlags binding = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField;
            FieldInfo field = editorType.GetField("_CanvasToolbar", binding);
            object fieldInstance = field.GetValue(Instances.DocumentEditor);
            ToolStrip toolstrip = fieldInstance as ToolStrip;

            if (toolstrip == null)
                return;

            toolstrip.Items.Add(new ToolStripSeparator());
            toolstrip.Items.Add(new ComaButton());
        }
    }
    public class ComaButton : ToolStripSplitButton
    {
        private FormSelectDefinition mSelectDefForm;
        public FormTabItemOptions OptionForm;
        public FormItemImage ImageForm;
        #region New
        public ComaButton()
        {
            Instantiate();
            Load();
            Instances.ActiveCanvas.MouseDown += DropBrickClick;
        }

        private void Instantiate()
        {
            base.Name = "Coma";
            base.Size = new Size(24, 24);
            base.DropDownButtonWidth = 14;
            base.ImageScaling = ToolStripItemImageScaling.None;
            base.Image = Properties.Resources.icon24x24closed;
            base.ToolTipText = "Manages Grasshopper snippets";
            base.DropDownOpened += DropOpen;
            base.DropDownClosed += DropClosed;
            Instances.DocumentEditor.Click += ClickElsewhere;
        }

        private void Load()
        {
            base.DropDownItems.Clear();
            foreach (string st in Grasshopper.Instances.Settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split.Length != 3) continue;
                if (split[0] != "Coma") continue;
                string TabName = split[1];
                string ItemName = split[2];
                string ItemData = Grasshopper.Instances.Settings.GetValue(st, string.Empty);
                if (ItemData != string.Empty)
                {
                    string ImgStr = Grasshopper.Instances.Settings.GetValue(st + ".Image", string.Empty);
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
                string KeyName = SetKeySettings(TabName, ItemName);
                Grasshopper.Instances.Settings.SetValue(KeyName, ItemData);
                Grasshopper.Instances.Settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
                Grasshopper.Instances.Settings.WritePersistentSettings();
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
            foreach (string st in Grasshopper.Instances.Settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Coma") continue;
                if (split[1] != TabName) continue;
                Grasshopper.Instances.Settings.DeleteValue(st);
            }
        }

        public void RemoveItem(string TabName, string ItemName)
        {
            ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
            tab.DropDownItems.RemoveByKey(ItemName);
            foreach (string st in Grasshopper.Instances.Settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Coma") continue;
                if (split[1] != TabName) continue;
                if (split[2] == ItemName)
                {
                    Grasshopper.Instances.Settings.DeleteValue(st);
                    Grasshopper.Instances.Settings.DeleteValue(st + ".Image");
                    break;
                }
            }
        }

        public void ChangeTabName(string PreviousName, string NewName)
        {
            ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(PreviousName, false)[0];
            tab.Name = NewName;
            tab.Text = NewName;
            foreach (string st in Grasshopper.Instances.Settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Coma") continue;
                if (split[1] != PreviousName) continue;
                string val = Grasshopper.Instances.Settings.GetValue(st, string.Empty);
                Grasshopper.Instances.Settings.DeleteValue(st);
                var bn = st.Replace(PreviousName, NewName);
                Grasshopper.Instances.Settings.SetValue(bn, val);
            }
        }

        public void ChangeItemName(string TabName, string PreviousName, string NewName)
        {
            ToolStripMenuItem tab = (ToolStripMenuItem)base.DropDownItems.Find(TabName, false)[0];
            ToolStripMenuItem item = (ToolStripMenuItem)tab.DropDownItems.Find(PreviousName, false)[0];
            item.Name = NewName;
            item.Text = NewName;
            foreach (string st in Grasshopper.Instances.Settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] != "Coma") continue;
                if (split[1] != TabName) continue;
                if (split[2] != PreviousName) continue;
                string val = Grasshopper.Instances.Settings.GetValue(st, string.Empty);
                string valImg = Grasshopper.Instances.Settings.GetValue(st + ".Image", string.Empty);
                Grasshopper.Instances.Settings.DeleteValue(st);
                Grasshopper.Instances.Settings.DeleteValue(st + ".Image");
                var bn = st.Replace(PreviousName, NewName);
                Grasshopper.Instances.Settings.SetValue(st, val);
                Grasshopper.Instances.Settings.SetValue(bn + ".Image", valImg);
                break;
            }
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
    public class FormTabItemOptions : System.Windows.Forms.Form
    {
        private ComaButton ComaOwner;
        private ToolStripMenuItem ItemOwner;
        private bool IsItem;

        private System.Windows.Forms.TextBox TextBox_Rename;
        private System.Windows.Forms.Button Button_Delete;
        private System.Windows.Forms.Button Button_Done;
        private ToolTip ToolTip1;

        public FormTabItemOptions(ComaButton BBB, ToolStripMenuItem Item, bool IsBrick)
        {
            IsItem = IsBrick;
            ComaOwner = BBB;
            ItemOwner = Item;
            InitializeComponent();

            if (IsBrick)
            {
                Text = "Brick options";
            }
            else
            {
                Text = "Tab options";
            }

            TextBox_Rename.Text = Item.Name;
            Show();
        }

        private void Form_Closed(object sender, FormClosedEventArgs e)
        {
            ComaOwner.OptionForm.Dispose();
            ComaOwner.OptionForm = null;
        }

        private void Button_Done_Click(object sender, EventArgs e)
        {
            if (TextBox_Rename.Text == "") return;

            if (ItemOwner.Name != TextBox_Rename.Text)
            {
                if (IsItem)
                {
                    ToolStripMenuItem parent = ItemOwner.OwnerItem as ToolStripMenuItem;
                    ComaOwner.ChangeItemName(parent.Name, ItemOwner.Name, TextBox_Rename.Text);
                }
                else
                {
                    ComaOwner.ChangeTabName(ItemOwner.Name, TextBox_Rename.Text);
                }
            }

            Close();
        }

        private void Button_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsItem)
                {
                    if (System.Windows.Forms.MessageBox.Show("Are you sure?", "Remove brick", System.Windows.Forms.MessageBoxButtons.YesNo, MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        foreach (ToolStripMenuItem tab in ComaOwner.DropDownItems)
                        {
                            for (int i = 0; i < tab.DropDownItems.Count; i++)
                            {
                                if (tab.DropDownItems[i].Name == ItemOwner.Name)
                                {
                                    ComaOwner.RemoveItem(tab.Name, ItemOwner.Name);
                                    break;
                                }
                            }
                        }

                        Close();
                    }
                }
                else
                {
                    if (System.Windows.Forms.MessageBox.Show("Are you sure?", "Remove tab", System.Windows.Forms.MessageBoxButtons.YesNo, MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        for (int i = 0; i < ComaOwner.DropDownItems.Count; i++)
                        {
                            if (ComaOwner.DropDownItems[i].Name == ItemOwner.Name)
                            {
                                ComaOwner.RemoveTab(ItemOwner.Name);
                                break;
                            }
                        }

                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                RhinoApp.WriteLine(ex.ToString());
            }
        }

        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components != null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        private System.ComponentModel.IContainer components;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.TextBox_Rename = new System.Windows.Forms.TextBox();
            this.Button_Delete = new System.Windows.Forms.Button();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Button_Done = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextBox_Rename
            // 
            this.TextBox_Rename.Location = new System.Drawing.Point(12, 12);
            this.TextBox_Rename.Name = "TextBox_Rename";
            this.TextBox_Rename.Size = new System.Drawing.Size(138, 20);
            this.TextBox_Rename.TabIndex = 0;
            this.TextBox_Rename.Text = "NOMBRE";
            // 
            // Button_Delete
            // 
            this.Button_Delete.Location = new System.Drawing.Point(12, 38);
            this.Button_Delete.Name = "Button_Delete";
            this.Button_Delete.Size = new System.Drawing.Size(57, 23);
            this.Button_Delete.TabIndex = 1;
            this.Button_Delete.Text = "Remove";
            this.ToolTip1.SetToolTip(this.Button_Delete, "Remove this brick");
            this.Button_Delete.UseVisualStyleBackColor = true;
            this.Button_Delete.Click += new System.EventHandler(this.Button_Delete_Click);
            // 
            // Button_Done
            // 
            this.Button_Done.Location = new System.Drawing.Point(75, 38);
            this.Button_Done.Name = "Button_Done";
            this.Button_Done.Size = new System.Drawing.Size(75, 23);
            this.Button_Done.TabIndex = 2;
            this.Button_Done.Text = "Done";
            this.Button_Done.UseVisualStyleBackColor = true;
            this.Button_Done.Click += new System.EventHandler(this.Button_Done_Click);
            // 
            // FormTabItemOptions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6.0F, 13.0F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(160, 71);
            this.Controls.Add(this.Button_Done);
            this.Controls.Add(this.Button_Delete);
            this.Controls.Add(this.TextBox_Rename);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormTabItemOptions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Location = Grasshopper.Instances.ActiveCanvas.PointToScreen(new System.Drawing.Point(0, 0));
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_Closed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
    public class FormSelectDefinition : System.Windows.Forms.Form
    {
        private ComaButton ComaOwner;
        private System.Windows.Forms.Button Button_OK;
        private System.Windows.Forms.Button Button_Cancel;
        private System.Windows.Forms.ComboBox ComboBox_TabNames;
        private System.Windows.Forms.TextBox TextBox_DefName;
        private System.Windows.Forms.CheckBox CheckBox_View;
        private ToolTip ToolTip1;

        public FormSelectDefinition(ComaButton BBB)
        {
            ComaOwner = BBB;
            InitializeComponent();

            foreach (ToolStripMenuItem Tab in BBB.DropDownItems)
            {
                ComboBox_TabNames.Items.Add(Tab.Name);
            }

            Show();
        }

        private void Form_Closed(object sender, FormClosedEventArgs e)
        {
            ComaOwner.SelectDefForm.Dispose();
            ComaOwner.SelectDefForm = null;
        }

        private void Button_OK_Click(object sender, EventArgs e)
        {
            if (ComaOwner.Document == null)
            {
                Close();
                return;
            }

            if (ComaOwner.Document.SelectedCount == 0)
            {
                System.Windows.Forms.MessageBox.Show("No selected component", "", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string TabName = ComboBox_TabNames.Text;
            if (string.IsNullOrEmpty(TabName)) return;

            string ItemName = TextBox_DefName.Text;
            if (string.IsNullOrEmpty(ItemName)) return;

            string ItemData = ComaOwner.CaptureObjects();
            if (string.IsNullOrEmpty(ItemData)) return;

            Image ItemImage = ComaOwner.CaptureImage(CheckBox_View.CheckState);
            if (ComaOwner.AddItem(TabName, ItemName, ItemImage, ItemData, true))
            {
                Close();
            }
        }

        private void Button_Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool FirstClick = true;

        private void TextBox_DefName_Click(object sender, EventArgs e)
        {
            if (FirstClick) TextBox_DefName.SelectAll();
            FirstClick = false;
        }

        #region Design

        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components != null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        private System.ComponentModel.IContainer components;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Button_OK = new System.Windows.Forms.Button();
            this.Button_Cancel = new System.Windows.Forms.Button();
            this.ComboBox_TabNames = new System.Windows.Forms.ComboBox();
            this.TextBox_DefName = new System.Windows.Forms.TextBox();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.CheckBox_View = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // Button_OK
            // 
            this.Button_OK.Location = new System.Drawing.Point(115, 65);
            this.Button_OK.Name = "Button_OK";
            this.Button_OK.Size = new System.Drawing.Size(123, 23);
            this.Button_OK.TabIndex = 1;
            this.Button_OK.Text = "Done";
            this.Button_OK.UseVisualStyleBackColor = true;
            this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
            // 
            // Button_Cancel
            // 
            this.Button_Cancel.Location = new System.Drawing.Point(34, 65);
            this.Button_Cancel.Name = "Button_Cancel";
            this.Button_Cancel.Size = new System.Drawing.Size(75, 23);
            this.Button_Cancel.TabIndex = 2;
            this.Button_Cancel.Text = "Cancel";
            this.Button_Cancel.UseVisualStyleBackColor = true;
            this.Button_Cancel.Click += new System.EventHandler(this.Button_Cancel_Click);
            // 
            // ComboBox_TabNames
            // 
            this.ComboBox_TabNames.FormattingEnabled = true;
            this.ComboBox_TabNames.Location = new System.Drawing.Point(12, 12);
            this.ComboBox_TabNames.Name = "ComboBox_TabNames";
            this.ComboBox_TabNames.Size = new System.Drawing.Size(226, 21);
            this.ComboBox_TabNames.TabIndex = 5;
            this.ComboBox_TabNames.Text = "Tab name";
            this.ToolTip1.SetToolTip(this.ComboBox_TabNames, "Name of tab.\r\nYou can select an existing or write a new one.");
            // 
            // TextBox_DefName
            // 
            this.TextBox_DefName.Location = new System.Drawing.Point(12, 39);
            this.TextBox_DefName.Name = "TextBox_DefName";
            this.TextBox_DefName.Size = new System.Drawing.Size(226, 20);
            this.TextBox_DefName.TabIndex = 6;
            this.TextBox_DefName.Text = "Brick name";
            this.ToolTip1.SetToolTip(this.TextBox_DefName, "Identifier name for the definition.");
            this.TextBox_DefName.Click += new System.EventHandler(this.TextBox_DefName_Click);
            // 
            // CheckBox_View
            // 
            this.CheckBox_View.AutoSize = true;
            this.CheckBox_View.Location = new System.Drawing.Point(13, 68);
            this.CheckBox_View.Name = "CheckBox_View";
            this.CheckBox_View.Size = new System.Drawing.Size(15, 14);
            this.CheckBox_View.TabIndex = 7;
            this.ToolTip1.SetToolTip(this.CheckBox_View, "Check for capture Rhino view, otherwise GH canvas will be captured");
            this.CheckBox_View.UseVisualStyleBackColor = true;
            // 
            // FormSelectDefinition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(250, 97);
            this.ControlBox = false;
            this.Controls.Add(this.CheckBox_View);
            this.Controls.Add(this.TextBox_DefName);
            this.Controls.Add(this.ComboBox_TabNames);
            this.Controls.Add(this.Button_Cancel);
            this.Controls.Add(this.Button_OK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormSelectDefinition";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Location = Grasshopper.Instances.ActiveCanvas.PointToScreen(new System.Drawing.Point(0, 0));
            this.Text = "Add new brick";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_Closed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
    public class FormItemImage : System.Windows.Forms.Form
    {
        private PictureBox PictureBox_Item;

        public FormItemImage(ComaButton BBB, ToolStripMenuItem Item)
        {
            InitializeComponent();
            Point loc = BBB.DropDown.Bounds.Location;
            Image img = Item.Image;
            double Ratio = (double)img.Height / img.Width;
            int Max = loc.X - Grasshopper.Instances.DocumentEditor.Location.X - 10;
            int w = Math.Min(Max, img.Width);
            int h = (int)(w * Ratio);
            loc.X -= w;
            Location = loc;
            Size = new Size(w, h);
            PictureBox_Item.Image = img;
            Show();
        }

        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components != null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        private System.ComponentModel.IContainer components;

        private void InitializeComponent()
        {
            this.PictureBox_Item = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox_Item)).BeginInit();
            this.SuspendLayout();
            // 
            // PictureBox_Item
            // 
            this.PictureBox_Item.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PictureBox_Item.Location = new System.Drawing.Point(0, 0);
            this.PictureBox_Item.Name = "PictureBox_Item";
            this.PictureBox_Item.Size = new System.Drawing.Size(284, 261);
            this.PictureBox_Item.TabIndex = 0;
            this.PictureBox_Item.TabStop = false;
            this.PictureBox_Item.SizeMode = PictureBoxSizeMode.StretchImage;
            // 
            // Form_ItemImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.ControlBox = false;
            this.Controls.Add(this.PictureBox_Item);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.StartPosition = FormStartPosition.Manual;
            this.Name = "Form_ItemImage";
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox_Item)).EndInit();
            this.ResumeLayout(false);

        }

    }
}
