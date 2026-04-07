namespace Comma.GH.Container
{
    partial class FormSelectDefinition
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSelectDefinition));
            this.TextBox_DefName = new System.Windows.Forms.TextBox();
            this.ComboBox_TabNames = new System.Windows.Forms.ComboBox();
            this.txt_description = new System.Windows.Forms.TextBox();
            this.Button_Cancel = new System.Windows.Forms.Button();
            this.Button_OK = new System.Windows.Forms.Button();
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // TextBox_DefName
            // 
            this.TextBox_DefName.Location = new System.Drawing.Point(12, 39);
            this.TextBox_DefName.Name = "TextBox_DefName";
            this.TextBox_DefName.Size = new System.Drawing.Size(215, 20);
            this.TextBox_DefName.TabIndex = 0;
            this.TextBox_DefName.Text = "Group Name";
            this.ToolTip1.SetToolTip(this.TextBox_DefName, "Identifier name for the definition.");
            this.TextBox_DefName.Click += new System.EventHandler(this.TextBox_DefName_Click);
            // 
            // ComboBox_TabNames
            // 
            this.ComboBox_TabNames.FormattingEnabled = true;
            this.ComboBox_TabNames.Location = new System.Drawing.Point(12, 12);
            this.ComboBox_TabNames.Name = "ComboBox_TabNames";
            this.ComboBox_TabNames.Size = new System.Drawing.Size(215, 21);
            this.ComboBox_TabNames.TabIndex = 1;
            this.ComboBox_TabNames.Text = "Tab name";
            this.ToolTip1.SetToolTip(this.ComboBox_TabNames, "Name of tab.\r\nYou can select an existing or write a new one.");
            // 
            // txt_description
            // 
            this.txt_description.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_description.Location = new System.Drawing.Point(12, 65);
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new System.Drawing.Size(215, 113);
            this.txt_description.TabIndex = 2;
            this.txt_description.Text = "Description";
            // 
            // Button_Cancel
            // 
            this.Button_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Button_Cancel.Location = new System.Drawing.Point(21, 184);
            this.Button_Cancel.Name = "Button_Cancel";
            this.Button_Cancel.Size = new System.Drawing.Size(100, 23);
            this.Button_Cancel.TabIndex = 3;
            this.Button_Cancel.Text = "Cancel";
            this.Button_Cancel.UseVisualStyleBackColor = true;
            this.Button_Cancel.Click += new System.EventHandler(this.Button_Cancel_Click);
            // 
            // Button_OK
            // 
            this.Button_OK.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Button_OK.Location = new System.Drawing.Point(127, 184);
            this.Button_OK.Name = "Button_OK";
            this.Button_OK.Size = new System.Drawing.Size(100, 23);
            this.Button_OK.TabIndex = 3;
            this.Button_OK.Text = "Done";
            this.Button_OK.UseVisualStyleBackColor = true;
            this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
            // 
            // FormSelectDefinition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(234, 215);
            this.Controls.Add(this.Button_OK);
            this.Controls.Add(this.Button_Cancel);
            this.Controls.Add(this.txt_description);
            this.Controls.Add(this.ComboBox_TabNames);
            this.Controls.Add(this.TextBox_DefName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSelectDefinition";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add New Group";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormSelectDefinition1_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBox_DefName;
        private System.Windows.Forms.ComboBox ComboBox_TabNames;
        private System.Windows.Forms.TextBox txt_description;
        private System.Windows.Forms.Button Button_Cancel;
        private System.Windows.Forms.Button Button_OK;
        private System.Windows.Forms.ToolTip ToolTip1;
    }
}