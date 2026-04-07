using Grasshopper.Kernel;
using Grasshopper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace Comma.GH.Container
{
    public partial class FormSelectDefinition : Form
    {
        private ComaButton ComaOwner;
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
            this.TextBox_DefName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.TextBox_DefName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection autoCompleteCollection = new AutoCompleteStringCollection();
            autoCompleteCollection.AddRange(ComaOwner.Commafilenames.ToArray());
            this.TextBox_DefName.AutoCompleteCustomSource = autoCompleteCollection;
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
            //string Sc_Data = CommaSecurity.Encrypt(ItemData, "abc#d%^A&(!gW");
            settings.SetValue(KeyName, ItemData);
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
                if (flag == System.Windows.Forms.DialogResult.Yes)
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
        private bool FirstClick = true;

        private void Button_Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TextBox_DefName_Click(object sender, EventArgs e)
        {
            if (FirstClick) TextBox_DefName.SelectAll();
            FirstClick = false;
        }

        private void FormSelectDefinition1_FormClosed(object sender, FormClosedEventArgs e)
        {
            ComaOwner.SelectDefForm.Dispose();
            ComaOwner.SelectDefForm = null;
        }
    }
}
