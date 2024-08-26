using Eto.Forms;
using Grasshopper.Kernel;
using Grasshopper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommaTool
{
    public class EtoFormSelectDefinition : Dialog
    {
        private ComaButton ComaOwner;
        private Button Button_OK;
        private Button Button_Cancel;
        private ComboBox ComboBox_TabNames;
        private TextBox TextBox_DefName;
        private TextBox txt_description;

        public GH_Document Document
        {
            get
            {
                return Grasshopper.Instances.ActiveCanvas.Document;
            }
        }

        public EtoFormSelectDefinition(ComaButton BBB)
        {
            ComaOwner = BBB;
            InitializeComponent();

            foreach (System.Windows.Forms.ToolStripMenuItem Tab in BBB.DropDownItems)
            {
                ComboBox_TabNames.Items.Add(Tab.Name);
            }

            Show();
        }

        private void Form_Closed(object sender, EventArgs e)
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
                MessageBox.Show("No selected component", "", MessageBoxButtons.OK, MessageBoxType.Exclamation);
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

            // Capture the image and add the item.
            Image ItemImage = CaptureImage(CheckState.Unchecked);
            AddItem(TabName, ItemName, ItemImage, ItemData, description);
            Close();
        }

        private void AddItem(string TabName, string ItemName, Image ItemImage, string ItemData, string description)
        {
            string KeyName = SetKeySettings(TabName, ItemName);
            GH_SettingsServer settings = new GH_SettingsServer(KeyName);
            settings.SetValue(KeyName, ItemData);
            settings.SetValue(KeyName + ".Image", ConvertImageToString(ItemImage));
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
                var flag = MessageBox.Show("A block already exists with that name", "Invalid name", MessageBoxButtons.YesNo, MessageBoxType.Warning);
                if (flag == DialogResult.Yes)
                {
                    string backuppath = newpath;
                    File.Delete(newpath);
                    File.Move(path, backuppath);
                }
            }
            else
            {
                File.Move(path, newpath);
            }
        }

        public Bitmap CaptureImage(CheckState RhinoView)
        {
            Document.DeselectAll();

            Bitmap image = null;
            if (RhinoView == CheckState.Checked)
            {
                image = Rhino.RhinoDoc.ActiveDoc.Views.ActiveView.CaptureToBitmap(false, false, false);
            }
            else
            {
                var acanvas = Grasshopper.Instances.ActiveCanvas;
                image = acanvas.GetCanvasScreenBuffer(Grasshopper.GUI.Canvas.GH_CanvasMode.Export);
            }

            Instances.ActiveCanvas.Refresh();
            return image;
        }

        private string ConvertImageToString(Image ItemImage)
        {
            using (var memStream = new MemoryStream())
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
            return System.Text.Encoding.Default.GetString(System.Text.ASCIIEncoding.ASCII.GetBytes(Clipboard.GetText()));
        }

        private string SetKeySettings(string TabName, string ItemName)
        {
            return string.Format("Comma.{0}.{1}", TabName, ItemName);
        }

        private void Button_Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TextBox_DefName_GotFocus(object sender, EventArgs e)
        {
            TextBox_DefName.SelectAll();
        }

        private void InitializeComponent()
        {
            Title = "Add new group";
            ClientSize = new Size(250, 203);
            Padding = 10;
            Topmost = true;

            // Buttons
            Button_OK = new Button { Text = "Done" };
            Button_OK.Click += Button_OK_Click;

            Button_Cancel = new Button { Text = "Cancel" };
            Button_Cancel.Click += Button_Cancel_Click;

            // Textboxes and ComboBox
            ComboBox_TabNames = new ComboBox { PlaceholderText = "Tab name" };
            TextBox_DefName = new TextBox { Text = "Group name" };
            TextBox_DefName.GotFocus += TextBox_DefName_GotFocus;

            txt_description = new TextBox { Text = "rhi", Multiline = true, Height = 100 };

            // Layout
            var layout = new DynamicLayout { DefaultSpacing = new Size(5, 5), Padding = 10 };
            layout.Add(ComboBox_TabNames);
            layout.Add(TextBox_DefName);
            layout.Add(txt_description);
            layout.AddSeparateRow(null, Button_Cancel, Button_OK);

            Content = layout;
        }
    }
}
