using Rhino;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace CommaTool
{
    internal class EtoFormTabItemOptions: Eto.Forms.Dialog    {
        private ComaButton ComaOwner;
        private Eto.Forms.MenuItem ItemOwner;
        private bool IsItem;

        private Eto.Forms.TextBox TextBox_Rename;
        private Eto.Forms.Button Button_Delete;
        private Eto.Forms.Button Button_Done;
        

        public EtoFormTabItemOptions(ComaButton BBB, Eto.Forms.MenuItem Item, bool IsBrick)
        {
            IsItem = IsBrick;
            ComaOwner = BBB;
            ItemOwner = Item;
            InitializeComponent();

            Title = IsBrick ? "Brick options" : "Tab options";

            TextBox_Rename.Text = Item.Text;
            ShowModal();
        }

        private void Form_Closed(object sender, EventArgs e)
        {
            ComaOwner.OptionForm.Dispose();
            ComaOwner.OptionForm = null;
        }

        private void Button_Done_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TextBox_Rename.Text)) return;

            if (ItemOwner.Text != TextBox_Rename.Text)
            {
                if (IsItem)
                {
                    var parent = ItemOwner.Parent as Eto.Forms.MenuItem;
                    ComaOwner.ChangeItemName(parent.Text, ItemOwner.Text, TextBox_Rename.Text);
                }
                else
                {
                    ComaOwner.ChangeTabName(ItemOwner.Text, TextBox_Rename.Text);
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
                    if (Eto.Forms.MessageBox.Show("Are you sure?", "Remove item", Eto.Forms.MessageBoxButtons.YesNo, Eto.Forms.MessageBoxType.Warning, Eto.Forms.MessageBoxDefaultButton.No) == Eto.Forms.DialogResult.Yes)
                    {
                        Extension.Instance.Deletexml(ItemOwner.Text);
                        Close();
                    }
                }
                else
                {
                    if (Eto.Forms.MessageBox.Show("Are you sure?", "Remove tab", Eto.Forms.MessageBoxButtons.YesNo, Eto.Forms.MessageBoxType.Warning, Eto.Forms.MessageBoxDefaultButton.No) == Eto.Forms.DialogResult.Yes)
                    {
                        for (int i = 0; i < ComaOwner.DropDownItems.Count; i++)
                        {
                            if (ComaOwner.DropDownItems[i].Text == ItemOwner.Text)
                            {
                                ComaOwner.RemoveTab(ItemOwner.Text);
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

        private void InitializeComponent()
        {
            TextBox_Rename = new Eto.Forms.TextBox { PlaceholderText = "NOMBRE" };
            Button_Delete = new Eto.Forms.Button { Text = "Remove" };
            Button_Done = new Eto.Forms.Button { Text = "Done" };

            Button_Delete.Click += Button_Delete_Click;
            Button_Done.Click += Button_Done_Click;

            var layout = new Eto.Forms.DynamicLayout { Padding = 10, Spacing = new Eto.Drawing.Size(5, 5) };
            layout.Add(TextBox_Rename);
            layout.AddSeparateRow(Button_Delete, Button_Done);

            Content = layout;
            ClientSize = new Eto.Drawing.Size(200, 100);
            Resizable = false;
            Topmost = true;
            Closed += Form_Closed;
        }
    }
}
