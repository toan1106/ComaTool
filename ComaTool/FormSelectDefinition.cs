using Eto.Forms;
using GH_IO.Serialization;
using GH_IO.Types;
using Grasshopper;
using Grasshopper.Kernel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ComaTool
{
    public class FormSelectDefinition : System.Windows.Forms.Form
    {
        private ComaButton ComaOwner;
        private System.Windows.Forms.Button Button_OK;
        private System.Windows.Forms.Button Button_Cancel;
        private System.Windows.Forms.ComboBox ComboBox_TabNames;
        private System.Windows.Forms.TextBox TextBox_DefName;
        private System.Windows.Forms.CheckBox CheckBox_View;
        private ToolTip ToolTip1;
        public GH_Document Document
        {
            get
            {
                return Grasshopper.Instances.ActiveCanvas.Document;
            }
        }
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

            //Image ItemImage = ComaOwner.CaptureImage(CheckBox_View.CheckState);
            //if (ComaOwner.AddItem(TabName, ItemName, ItemImage, ItemData, true))
            //{
            //    Close();
            //}
            Image ItemImage = CaptureImage(CheckBox_View.CheckState);
            AddItem(TabName, ItemName, ItemImage, ItemData);
            ComaOwner.settings.Clear();
            ComaOwner.settings = Extension.ReadfileXml();
            Close();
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
            ComaOwner.settings = newsettings;
        }
        private void AddItem(string TabName,string ItemName, Image ItemImage, string ItemData)
        {
            string KeyName = SetKeySettings(TabName, ItemName);
            GH_SettingsServer settings = new GH_SettingsServer(KeyName);
            settings.SetValue(KeyName, ItemData);
            settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
            settings.WritePersistentSettings();
            MoveFile(KeyName);
        }
        private void MoveFile(string name)
        {
            string settingFolder = Folders.SettingsFolder;
            string filename = name + ".xml";
            string path = Path.Combine(settingFolder, filename);
            string newpath = Path.Combine(settingFolder + "Coma",filename);
            File.Move(path,newpath);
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
        public string CaptureObjects()
        {
            GH_DocumentIO DocIO = new GH_DocumentIO(Document);
            DocIO.Copy(GH_ClipboardType.System, true);
            return System.Text.Encoding.Default.GetString(System.Text.ASCIIEncoding.ASCII.GetBytes(System.Windows.Forms.Clipboard.GetText()));
        }

        private string SetKeySettings(string TabName, string ItemName)
        {
            return string.Format("Coma.{0}.{1}", TabName, ItemName);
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
            this.Text = "Add new group";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_Closed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
