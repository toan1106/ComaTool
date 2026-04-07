using Eto.Forms;
using Eto.Drawing;
using Grasshopper.Kernel;
using Grasshopper;
using System.Collections.Generic;
using System.IO;
using System;
using Comma.GH.Container;
using System.Linq;

public class EtoCommaButton : ButtonToolItem
{
    private EtoFormSelectDefinition mSelectDefForm;
    private EtoFormTabItemOptions OptionForm;
    private GH_SettingsServer _settings = new GH_SettingsServer("Comma", true);

    public GH_SettingsServer settings
    {
        get { return _settings; }
        set { _settings = value; }
    }

    private ContextMenu contextMenu;

    #region Constructor
    public EtoCommaButton()
    {
        this.Instantiate();
        settings = Extension.Instance.ReadfileXml();
        Load();

        // Gắn sự kiện chuột
        Instances.ActiveCanvas.MouseDown += DropBrickClick;
    }

    private void DropBrickClick(object sender, System.Windows.Forms.MouseEventArgs e)
    {
        // Kiểm tra và ẩn ContextMenu nếu nó đang hiển thị
        var form = Application.Instance.MainForm;

        // if (e.Button == MouseButtons.Alternate)
        // {
        //    // Xử lý việc thả item
        // }
    }

    private void Instantiate()
    {
        this.Text = "Comma";
        this.Image = ConvertStreamToEtoImage("CommaBox.png"); // Giả sử ảnh đã tồn tại
        this.ToolTip = "Manages Grasshopper snippets";
        this.Click += ClickedButton;

        contextMenu = new ContextMenu();
        contextMenu.Opening += DropOpen;
        contextMenu.Closed += DropClosed;
    }

    private void Load()
    {
        contextMenu.Items.Clear();
        foreach (string st in settings.EntryNames())
        {
            string[] split = st.Split('.');
            if (split.Length != 3 || split[0] != "Comma") continue;

            string TabName = split[1];
            string ItemName = split[2];
            string ItemData = settings.GetValue(st, string.Empty);
            if (!string.IsNullOrEmpty(ItemData))
            {
                string ImgStr = settings.GetValue(st + ".Image", string.Empty);
                Image ItemImage = null;
                if (!string.IsNullOrEmpty(ImgStr))
                    ItemImage = ConvertStringToEtoImage(ImgStr);

                string description = settings.GetValue(st + ".description", string.Empty);
                AddItem(TabName, ItemName, ItemImage, ItemData, description, false);
            }
        }
    }
    #endregion

    #region Add/Remove/Change
    public bool AddTab(string TabName)
    {
        if (contextMenu.Items.Any(x => x.Text == TabName)) return false;

        var tabMenu = new ButtonMenuItem { Text = TabName };
        contextMenu.Items.Add(tabMenu);
        return true;
    }

    public bool AddItem(string TabName, string ItemName, Image ItemImage, string ItemData, string description, bool Save)
    {
        return true;
    }

    public void RemoveTab(string TabName)
    {
        var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == TabName);
        if (tabMenu != null)
        {
            contextMenu.Items.Remove(tabMenu);
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] == "Comma" && split[1] == TabName)
                    settings.DeleteValue(st);
            }
        }
    }

    public void RemoveItem(string TabName, string ItemName)
    {
        var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == TabName) as ButtonMenuItem;
        if (tabMenu != null)
        {
            var item = tabMenu.Items.FirstOrDefault(x => x.Text == ItemName);
            if (item != null)
            {
                tabMenu.Items.Remove(item);
                foreach (string st in settings.EntryNames())
                {
                    string[] split = st.Split('.');
                    if (split[0] == "Comma" && split[1] == TabName && split[2] == ItemName)
                    {
                        settings.DeleteValue(st);
                        settings.DeleteValue(st + ".Image");
                        break;
                    }
                }
            }
        }
    }

    public void ChangeTabName(string PreviousName, string NewName)
    {
        var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == PreviousName);
        if (tabMenu != null)
        {
            tabMenu.Text = NewName;
            foreach (string st in settings.EntryNames())
            {
                string[] split = st.Split('.');
                if (split[0] == "Comma" && split[1] == PreviousName)
                {
                    string val = settings.GetValue(st, string.Empty);
                    settings.DeleteValue(st);
                    settings.SetValue(st.Replace(PreviousName, NewName), val);
                }
            }
        }
    }

    public void ChangeItemName(string TabName, string PreviousName, string NewName)
    {
        var tabMenu = contextMenu.Items.FirstOrDefault(x => x.Text == TabName) as ButtonMenuItem;
        if (tabMenu != null)
        {
            var item = tabMenu.Items.FirstOrDefault(x => x.Text == PreviousName);
            if (item != null)
            {
                item.Text = NewName;
                foreach (string st in settings.EntryNames())
                {
                    string[] split = st.Split('.');
                    if (split[0] == "Comma" && split[1] == TabName && split[2] == PreviousName)
                    {
                        string val = settings.GetValue(st, string.Empty);
                        string valImg = settings.GetValue(st + ".Image", string.Empty);
                        settings.DeleteValue(st);
                        settings.DeleteValue(st + ".Image");
                        settings.SetValue(st.Replace(PreviousName, NewName), val);
                        settings.SetValue(st.Replace(PreviousName, NewName) + ".Image", valImg);
                        break;
                    }
                }
            }
        }
    }
    #endregion

    #region Event Handlers
    private void ClickedButton(object sender, EventArgs e)
    {
        // Lấy vị trí chuột để hiển thị ContextMenu
        var mousePosition = Mouse.Position;
        contextMenu.Show(mousePosition);
    }

    private void DropOpen(object sender, EventArgs e)
    {
        this.Image = ConvertStreamToEtoImage("CommaBox.png");
    }

    private void DropClosed(object sender, EventArgs e)
    {
        this.Image = ConvertStreamToEtoImage("CommaBox.png");
    }

    private void OnItemClick(string itemName, string itemData)
    {
        // Xử lý sự kiện click item
    }
    #endregion

    #region Helpers
    private string SetKeySettings(string TabName, string ItemName)
    {
        return $"Comma.{TabName}.{ItemName}";
    }

    public string ConvertImageToString(Image itemImage)
    {
        using (var memStream = new MemoryStream())
        {
            var bitmap = itemImage as Bitmap;
            bitmap?.Save(memStream, ImageFormat.Png);
            return Convert.ToBase64String(memStream.ToArray());
        }
    }

    public Image ConvertStringToEtoImage(string ImgStr)
    {
        using (var memStream = new MemoryStream(Convert.FromBase64String(ImgStr)))
        {
            return new Bitmap(memStream);
        }
    }

    public Image ConvertStreamToEtoImage(string resourceName)
    {
        var assembly = typeof(EtoCommaButton).Assembly;
        foreach (var resource in assembly.GetManifestResourceNames())
        {
            Console.WriteLine(resource); // In ra các tài nguyên nhúng
        }
        using (var stream = assembly.GetManifestResourceStream(resourceName))
        {
            return new Bitmap(stream);
        }
        
    }
    #endregion
}