using Rhino;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CommaTool
{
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
                                    //ComaOwner.RemoveItem(tab.Name, ItemOwner.Name);
                                    Extension.Instance.Deletexml(ItemOwner.Name);
                                    break;
                                }
                            }
                            break;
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
}
