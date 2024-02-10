namespace CommaTool
{
    partial class FormTooltip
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
            this.Txt_description = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Txt_description
            // 
            this.Txt_description.Location = new System.Drawing.Point(1, 0);
            this.Txt_description.Multiline = true;
            this.Txt_description.Name = "Txt_description";
            this.Txt_description.Size = new System.Drawing.Size(306, 236);
            this.Txt_description.TabIndex = 0;
            // 
            // FormTooltip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(306, 232);
            this.ControlBox = false;
            this.Controls.Add(this.Txt_description);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTooltip";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Txt_description;
    }
}