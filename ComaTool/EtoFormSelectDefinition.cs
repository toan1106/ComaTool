using Eto.Forms;
using Grasshopper.Kernel;
using Grasshopper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Eto.Drawing;

namespace CommaTool
{
    public class EtoFormSelectDefinition : Eto.Forms.Dialog
    {
        private EtoCommaButton ComaOwner;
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

        //public EtoFormSelectDefinition(EtoCommaButton BBB)
        //{
        //    ComaOwner = BBB;
        //    InitializeComponent();

        //    foreach (System.Windows.Forms.ToolStripMenuItem Tab in BBB.DropDownItems)
        //    {
        //        ComboBox_TabNames.Items.Add(Tab.Name);
        //    }

        //   ShowModal(); 
        //}

        //private void Form_Closed(object sender, EventArgs e)
        //{
        //    ComaOwner.SelectDefForm.Dispose();
        //    ComaOwner.SelectDefForm = null;
        //}

        //private void Button_OK_Click(object sender, EventArgs e)
        //{
        //    if (ComaOwner.Document == null)
        //    {
        //        Close();
        //        return;
        //    }

        //    if (ComaOwner.Document.SelectedCount == 0)
        //    {
        //        MessageBox.Show("No selected component", "", MessageBoxButtons.OK, MessageBoxType.Information);
        //        return;
        //    }

        //    string TabName = ComboBox_TabNames.Text;
        //    if (string.IsNullOrEmpty(TabName)) return;

        //    string ItemName = TextBox_DefName.Text;
        //    if (string.IsNullOrEmpty(ItemName)) return;

        //    string ItemData = ComaOwner.CaptureObjects();
        //    if (string.IsNullOrEmpty(ItemData)) return;

        //    string description = txt_description.Text;
        //    if (string.IsNullOrEmpty(TabName)) return;

        //    // Capture the image and add the item.
        //    Image ItemImage = CaptureImage(false);
        //    AddItem(TabName, ItemName, ItemImage, ItemData, description);
        //    Close();
        //}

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

        public Bitmap CaptureImage(bool? isRhinoViewChecked)
        {
            Document.DeselectAll();

            Bitmap image = null;

            if (isRhinoViewChecked == true)  // Khi RhinoView được chọn
            {
                using (var stream = new MemoryStream())
                {
                    var _bitmap = Rhino.RhinoDoc.ActiveDoc.Views.ActiveView.CaptureToBitmap(false, false, false);
                    image = new Eto.Drawing.Bitmap(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    // 2. Tạo Eto.Drawing.Bitmap từ stream
                    var etoBitmap = new Eto.Drawing.Bitmap(stream);
                }
            }
            else  // Khi RhinoView không được chọn hoặc trạng thái không xác định
            {
                var acanvas = Grasshopper.Instances.ActiveCanvas;
                using (var stream = new MemoryStream())
                {
                    var _bitmap = acanvas.GetCanvasScreenBuffer(Grasshopper.GUI.Canvas.GH_CanvasMode.Export);
                    image = new Eto.Drawing.Bitmap(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    // 2. Tạo Eto.Drawing.Bitmap từ stream
                    var etoBitmap = new Eto.Drawing.Bitmap(stream);
                }
            }

            Instances.ActiveCanvas.Refresh();
            return image;
        }

        private string ConvertImageToString(Eto.Drawing.Image ItemImage)
        {
            using (var memStream = new MemoryStream())
            {
                if (ItemImage is Eto.Drawing.Bitmap bitmap)
                {
                    bitmap.Save(memStream, Eto.Drawing.ImageFormat.Png); // Eto's Save method
                    string result = Convert.ToBase64String(memStream.ToArray());
                    memStream.Close();
                    return result;
                }
                else
                {
                    throw new InvalidOperationException("The provided image is not a Bitmap.");
                }
            }
        }

        public string CaptureObjects()
        {
            GH_DocumentIO DocIO = new GH_DocumentIO(Document);
            DocIO.Copy(GH_ClipboardType.System, true);

            // Sử dụng Eto.Forms Clipboard với GetString() và loại "text/plain"
            var clipboard = new Eto.Forms.Clipboard();
            return clipboard.GetString("text/plain");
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
            ClientSize = new Eto.Drawing.Size(250, 203);
            Padding = 10;
            Topmost = true;

            // Buttons
            Button_OK = new Button { Text = "Done" };
            //Button_OK.Click += Button_OK_Click;

            Button_Cancel = new Button { Text = "Cancel" };
            Button_Cancel.Click += Button_Cancel_Click;

            // Textboxes and ComboBox
            ComboBox_TabNames = new Eto.Forms.ComboBox();
            ComboBox_TabNames.Items.Add("Tab name");
            ComboBox_TabNames.SelectedIndex = 0;
            TextBox_DefName = new TextBox { Text = "Group name" };
            TextBox_DefName.GotFocus += TextBox_DefName_GotFocus;

            txt_description = new TextBox { Text = "rhi", Height = 100 };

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
