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

namespace CommaTool
{
    public class FormSelectDefinition : System.Windows.Forms.Form
    {
        private ComaButton ComaOwner;
        private System.Windows.Forms.Button Button_OK;
        private System.Windows.Forms.Button Button_Cancel;
        private System.Windows.Forms.ComboBox ComboBox_TabNames;
        private System.Windows.Forms.TextBox TextBox_DefName;
        private System.Windows.Forms.TextBox txt_description;
        private ToolTip ToolTip1;
        private AutoCompleteStringCollection autoCompleteCollection;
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
            autoCompleteCollection = new AutoCompleteStringCollection();
            autoCompleteCollection.AddRange(ComaOwner.Commafilenames.ToArray());
            this.TextBox_DefName.AutoCompleteCustomSource = autoCompleteCollection;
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

            string description = txt_description.Text;
            if (string.IsNullOrEmpty(TabName)) return;

            //Image ItemImage = ComaOwner.CaptureImage(CheckBox_View.CheckState);
            //if (ComaOwner.AddItem(TabName, ItemName, ItemImage, ItemData, true))
            //{
            //    Close();
            //}
            //Image ItemImage = CaptureImage(CheckBox_View.CheckState);
            Image ItemImage = CaptureImage(CheckState.Unchecked);
            AddItem(TabName, ItemName, ItemImage, ItemData, description);
            Close();
        }
        private void AddItem(string TabName, string ItemName, Image ItemImage, string ItemData, string description)
        {
            string KeyName = SetKeySettings(TabName, ItemName);
            GH_SettingsServer settings = new GH_SettingsServer(KeyName);
            string Sc_Data = CommaSecurity.Encrypt(ItemData, "abc#d%^A&(!gW");
            settings.SetValue(KeyName, Sc_Data);
            settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
            //string Sc_description = CommaSecurity.Encrypt(description, "abc#d%^A&(!gW");
            //settings.SetValue(KeyName + ".description", Sc_description);
            settings.SetValue(KeyName + ".description", description);
            settings.WritePersistentSettings();
            MoveFile(KeyName);
        }
        private void MoveFile(string name)
        {
            string settingFolder = Folders.SettingsFolder;
            string filename = name + ".xml";
            string path = Path.Combine(settingFolder, filename);
            string newpath = Path.Combine(settingFolder + "Comma", filename);
            if (File.Exists(newpath))
            {
                var flag = System.Windows.Forms.MessageBox.Show("A block already exists with that name", "Invalid name", System.Windows.Forms.MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if(flag==System.Windows.Forms.DialogResult.Yes)
                {
                    string backuppath = newpath;
                    File.Delete(newpath);
                    File.Move(path, backuppath);
                }    
            }
            else { File.Move(path, newpath); }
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
            return string.Format("Comma.{0}.{1}", TabName, ItemName);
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
            this.txt_description = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Button_OK
            // 
            this.Button_OK.Location = new System.Drawing.Point(126, 169);
            this.Button_OK.Name = "Button_OK";
            this.Button_OK.Size = new System.Drawing.Size(100, 23);
            this.Button_OK.TabIndex = 1;
            this.Button_OK.Text = "Done";
            this.Button_OK.UseVisualStyleBackColor = true;
            this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
            // 
            // Button_Cancel
            // 
            this.Button_Cancel.Location = new System.Drawing.Point(20, 169);
            this.Button_Cancel.Name = "Button_Cancel";
            this.Button_Cancel.Size = new System.Drawing.Size(100, 23);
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
            this.TextBox_DefName.AllowDrop = true;
            this.TextBox_DefName.AutoCompleteCustomSource.AddRange(new string[] {
            "d",
            "a",
            "Revit",
            "rhino"});
            this.TextBox_DefName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.TextBox_DefName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TextBox_DefName.Location = new System.Drawing.Point(12, 39);
            this.TextBox_DefName.Multiline = true;
            this.TextBox_DefName.Name = "TextBox_DefName";
            this.TextBox_DefName.Size = new System.Drawing.Size(226, 20);
            this.TextBox_DefName.TabIndex = 6;
            this.TextBox_DefName.Text = "Group Name";
            this.ToolTip1.SetToolTip(this.TextBox_DefName, "Identifier name for the definition.");
            this.TextBox_DefName.Click += new System.EventHandler(this.TextBox_DefName_Click);
            this.TextBox_DefName.TextChanged += new System.EventHandler(this.TextBox_DefName_TextChanged);
            // 
            // txt_description
            // 
            this.txt_description.Location = new System.Drawing.Point(12, 65);
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new System.Drawing.Size(226, 98);
            this.txt_description.TabIndex = 10;
            this.txt_description.Text = "rhi";
            // 
            // FormSelectDefinition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(250, 203);
            this.Controls.Add(this.txt_description);
            this.Controls.Add(this.TextBox_DefName);
            this.Controls.Add(this.ComboBox_TabNames);
            this.Controls.Add(this.Button_Cancel);
            this.Controls.Add(this.Button_OK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FormSelectDefinition";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add new group";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_Closed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void TextBox_DefName_TextChanged(object sender, EventArgs e)
        {
            //string searchTerm = this.TextBox_DefName.Text.ToLower();

            //var filteredSuggestions = ComaOwner.Commafilenames
            //    .Where(item => item.ToLower().Contains(searchTerm))
            //    .ToArray();
            var d = autoCompleteCollection;
           
        }
    }
}
