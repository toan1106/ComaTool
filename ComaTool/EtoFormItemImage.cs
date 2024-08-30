using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommaTool
{
    //internal class EtoFormItemImage:Eto.Forms.Dialog
    //{
    //    private Eto.Forms.ImageView ImageView_Item;
    //    private ComaButton ComaOwner;
    //    private Eto.Forms.MenuItem ItemOwner;

    //    public EtoFormItemImage(ComaButton BBB, Eto.Forms.MenuItem Item)
    //    {
    //        ComaOwner = BBB;
    //        ItemOwner = Item;
    //        InitializeComponent();

    //        var img = Item.Image;
    //        double ratio = (double)img.Height / img.Width;
    //        var loc = BBB.DropDown.Bounds.Location;
    //        int max = loc.X - Grasshopper.Instances.DocumentEditor.Location.X - 10;
    //        int w = Math.Min(max, img.Width);
    //        int h = (int)(w * ratio);
    //        loc.X -= w;

    //        // Set location and size
    //        this.Location = new Eto.Drawing.Point(loc.X, loc.Y);
    //        this.ClientSize = new Eto.Drawing.Size(w, h);

    //        // Set image to ImageView
    //        ImageView_Item.Image = img;
    //    }

    //    private void InitializeComponent()
    //    {
    //        ImageView_Item = new Eto.Forms.ImageView
    //        {
    //            Image = null,
    //            Size = new Eto.Drawing.Size(284, 261),
    //            Stretch = Eto.Drawing.Stretch.Fill
    //        };

    //        var layout = new Eto.Forms.DynamicLayout
    //        {
    //            Padding = 0,
    //            Spacing = new Eto.Drawing.Size(0, 0)
    //        };
    //        layout.Add(ImageView_Item);

    //        Content = layout;
    //        Title = "Item Image"; // Set the dialog title
    //        Resizable = false;
    //        Topmost = true;
    //        // Optionally, you can set the default button or other properties
    //    }
    //}
}
