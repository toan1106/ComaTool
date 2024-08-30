using CommaTool.Properties;
using Eto.Drawing;
using Eto.Forms;
using Grasshopper.Kernel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommaTool
{
    internal class EtoCommaButton : ContextMenu
    {
        private FormSelectDefinition mSelectDefForm;
        public FormTabItemOptions OptionForm;
        private GH_SettingsServer _settings = new GH_SettingsServer("Comma", true);

        public GH_SettingsServer Settings
        {
            get { return _settings; }
            set { _settings = value; }
        }

        private Button mainButton;
        private ContextMenu contextMenu;

        public EtoCommaButton()
        {
            mainButton = new Button
            {
                Image = ConvertStreamToEtoImage("CommaBox.png"),
                ToolTip = "Manages Grasshopper snippets"
            };
            mainButton.Click += OnButtonClick;

            contextMenu = new ContextMenu();
            contextMenu.Opening += OnMenuOpening;

            var layout = new DynamicLayout
            {
                Padding = 10,
                Spacing = new Size(5, 5)
            };
            layout.Add(mainButton);

            Content = layout;

            Settings = Extension.Instance.ReadfileXml();
            Load();
           
        }
        private void Load()
        {
            base.DropDownItems.Clear();
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split.Length != 3) continue;
                if (split[0] != "Comma") continue;
                string TabName = split[1];
                string ItemName = split[2];
                string ItemData = settings.GetValue(st, string.Empty);
                if (ItemData != string.Empty)
                {
                    string ImgStr = settings.GetValue(st + ".Image", string.Empty);
                    System.Drawing.Image ItemImage = null;
                    if (ImgStr != string.Empty) ItemImage = ConvertStringToImage(ImgStr);
                    string description = settings.GetValue(st + ".description", string.Empty);
                    AddItem(TabName, ItemName, ItemImage, ItemData, description, false);
                }
            }
        }
        private void OnMenuOpening(object sender, EventArgs e)
        {
            contextMenu.Items.Clear();
            foreach (string st in Settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split.Length != 3) continue;
                if (split[0] != "Comma") continue;
                string tabName = split[1];
                string itemName = split[2];
                string itemData = Settings.GetValue(st, string.Empty);
                if (itemData != string.Empty)
                {
                    string imgStr = Settings.GetValue(st + ".Image", string.Empty);
                    Image itemImage = null;
                    if (imgStr != string.Empty) itemImage = ConvertStringToImage(imgStr);
                    string description = Settings.GetValue(st + ".description", string.Empty);
                    AddItem(tabName, itemName, itemImage, itemData, description, false);
                }
            }
        }

        public Eto.Drawing.Image ConvertStreamToEtoImage(string resourceName)
        {
            var assembly = typeof(ComaButton).Assembly;
            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                var bitmap = new Eto.Drawing.Bitmap(stream);
               return bitmap;
            }
            // Tạo một Eto.Drawing.Bitmap từ luồng dữ liệu
        }
      
        private void OnButtonClick(object sender, EventArgs e)
        {
            if (SelectDefForm == null)
                SelectDefForm = new EtoFormSelectDefinition(this);
            // Hiển thị ContextMenu
            contextMenu.Show(mainButton, new Point(0, mainButton.Height));
        }
        private void AddItem(string tabName, string itemName, Image itemImage, string itemData, string description, bool save)
        {
            var item = new MenuItem { Text = itemName, Image = itemImage, ToolTip = description };
            item.Click += (sender, e) => OnItemClick(itemName, itemData);

            if (contextMenu.Items.All(x => x.Text != tabName))
            {
                var tab = new MenuItem { Text = tabName };
                contextMenu.Items.Add(tab);
            }

            var tabMenu = contextMenu.Items.First(x => x.Text == tabName);
            tabMenu.Items.Add(item);

            if (save)
            {
                string keyName = SetKeySettings(tabName, itemName);
                Settings.SetValue(keyName, itemData);
                Settings.SetValue(keyName + ".description", itemData);
                Settings.SetValue(keyName + ".Image", ConvertImageToString(itemImage));
                Settings.WritePersistentSettings();
            }
        }

        private void OnItemClick(string itemName, string itemData)
        {
            // Xử lý sự kiện nhấp vào mục menu
        }

        private string SetKeySettings(string tabName, string itemName)
        {
            return $"Comma.{tabName}.{itemName}";
        }

        public void RemoveTab(string tabName)
        {
            var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == tabName);
            if (tabMenu != null)
            {
                contextMenu.Items.Remove(tabMenu);
                foreach (string st in Settings.EntryNames())
                {
                    string[] split = st.Split('.');
                    if (split[0] != "Comma") continue;
                    if (split[1] != tabName) continue;
                    Settings.DeleteValue(st);
                }
            }
        }

        public void RemoveItem(string tabName, string itemName)
        {
            var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == tabName);
            if (tabMenu != null)
            {
                var item = tabMenu.Items.FirstOrDefault(x => x.Text == itemName);
                if (item != null)
                {
                    tabMenu.Items.Remove(item);
                    foreach (string st in Settings.EntryNames())
                    {
                        string[] split = st.Split('.');
                        if (split[0] != "Comma") continue;
                        if (split[1] != tabName) continue;
                        if (split[2] == itemName)
                        {
                            Settings.DeleteValue(st);
                            Settings.DeleteValue(st + ".Image");
                            break;
                        }
                    }
                }
            }
        }

        public void ChangeTabName(string previousName, string newName)
        {
            var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == previousName);
            if (tabMenu != null)
            {
                tabMenu.Text = newName;
                foreach (string st in Settings.EntryNames())
                {
                    string[] split = st.Split('.');
                    if (split[0] != "Comma") continue;
                    if (split[1] != previousName) continue;
                    string val = Settings.GetValue(st, string.Empty);
                    Settings.DeleteValue(st);
                    var newKey = st.Replace(previousName, newName);
                    Settings.SetValue(newKey, val);
                }
            }
        }

        public void ChangeItemName(string tabName, string previousName, string newName)
        {
            var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == tabName);
            if (tabMenu != null)
            {
                var item = tabMenu.Items.FirstOrDefault(x => x.Text == previousName);
                if (item != null)
                {
                    item.Text = newName;
                    foreach (string st in Settings.EntryNames())
                    {
                        string[] split = st.Split('.');
                        if (split[0] != "Comma") continue;
                        if (split[1] != tabName) continue;
                        if (split[2] != previousName) continue;
                        string val = Settings.GetValue(st, string.Empty);
                        string valImg = Settings.GetValue(st + ".Image", string.Empty);
                        Settings.DeleteValue(st);
                        Settings.DeleteValue(st + ".Image");
                        var newKey = st.Replace(previousName, newName);
                        Settings.SetValue(newKey, val);
                        Settings.SetValue(newKey + ".Image", valImg);
                        break;
                    }
                }
            }
        }

        public string ConvertImageToString(Image itemImage)
        {
            using (MemoryStream memStream = new MemoryStream())
            {
                itemImage.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                return Convert.ToBase64String(memStream.ToArray());
            }
        }

        public Image ConvertStringToImage(string imgStr)
        {
            using (MemoryStream memStream = new MemoryStream(Convert.FromBase64String(imgStr)))
            {
                return Image.FromStream(memStream);
            }
        }

        public FormSelectDefinition SelectDefForm
        {
            get { return mSelectDefForm; }
            set
            {
                mSelectDefForm = value;
                mainButton.Image = value == null ? Image.FromResource("IconClosed.png") : Image.FromResource("IconOpen.png");
            }
        }
    }
}
