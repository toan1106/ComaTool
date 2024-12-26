namespace CommaTool
{
    partial class FormSelectDefinition1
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
            this.TextBox_DefName = new System.Windows.Forms.TextBox();
            this.ComboBox_TabNames = new System.Windows.Forms.ComboBox();
            this.txt_description = new System.Windows.Forms.TextBox();
            this.Button_Cancel = new System.Windows.Forms.Button();
            this.Button_OK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextBox_DefName
            // 
            this.TextBox_DefName.Location = new System.Drawing.Point(12, 39);
            this.TextBox_DefName.Name = "TextBox_DefName";
            this.TextBox_DefName.Size = new System.Drawing.Size(215, 20);
            this.TextBox_DefName.TabIndex = 0;
            // 
            // ComboBox_TabNames
            // 
            this.ComboBox_TabNames.FormattingEnabled = true;
            this.ComboBox_TabNames.Location = new System.Drawing.Point(12, 12);
            this.ComboBox_TabNames.Name = "ComboBox_TabNames";
            this.ComboBox_TabNames.Size = new System.Drawing.Size(215, 21);
            this.ComboBox_TabNames.TabIndex = 1;
            // 
            // txt_description
            // 
            this.txt_description.Location = new System.Drawing.Point(12, 65);
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new System.Drawing.Size(215, 113);
            this.txt_description.TabIndex = 2;
            // 
            // Button_Cancel
            // 
            this.Button_Cancel.Location = new System.Drawing.Point(21, 184);
            this.Button_Cancel.Name = "Button_Cancel";
            this.Button_Cancel.Size = new System.Drawing.Size(100, 23);
            this.Button_Cancel.TabIndex = 3;
            this.Button_Cancel.Text = "Cancel";
            this.Button_Cancel.UseVisualStyleBackColor = true;
            // 
            // Button_OK
            // 
            this.Button_OK.Location = new System.Drawing.Point(127, 184);
            this.Button_OK.Name = "Button_OK";
            this.Button_OK.Size = new System.Drawing.Size(100, 23);
            this.Button_OK.TabIndex = 3;
            this.Button_OK.Text = "Done";
            this.Button_OK.UseVisualStyleBackColor = true;
            // 
            // FormSelectDefinition1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(234, 215);
            this.Controls.Add(this.Button_OK);
            this.Controls.Add(this.Button_Cancel);
            this.Controls.Add(this.txt_description);
            this.Controls.Add(this.ComboBox_TabNames);
            this.Controls.Add(this.TextBox_DefName);
            this.Name = "FormSelectDefinition1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBox_DefName;
        private System.Windows.Forms.ComboBox ComboBox_TabNames;
        private System.Windows.Forms.TextBox txt_description;
        private System.Windows.Forms.Button Button_Cancel;
        private System.Windows.Forms.Button Button_OK;
    }
}