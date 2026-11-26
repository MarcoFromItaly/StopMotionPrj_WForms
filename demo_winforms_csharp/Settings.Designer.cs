namespace demo_winforms_csharp
{
    partial class Settings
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
            this.settingControl = new System.Windows.Forms.TabControl();
            this.generalsPage = new System.Windows.Forms.TabPage();
            this.advancedPage = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.settingControl.SuspendLayout();
            this.generalsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // settingControl
            // 
            this.settingControl.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.settingControl.AllowDrop = true;
            this.settingControl.Controls.Add(this.generalsPage);
            this.settingControl.Controls.Add(this.advancedPage);
            this.settingControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingControl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.settingControl.Location = new System.Drawing.Point(0, 0);
            this.settingControl.Multiline = true;
            this.settingControl.Name = "settingControl";
            this.settingControl.SelectedIndex = 0;
            this.settingControl.Size = new System.Drawing.Size(800, 588);
            this.settingControl.TabIndex = 0;
            // 
            // generalsPage
            // 
            this.generalsPage.Controls.Add(this.splitContainer1);
            this.generalsPage.Location = new System.Drawing.Point(23, 4);
            this.generalsPage.Name = "generalsPage";
            this.generalsPage.Padding = new System.Windows.Forms.Padding(3);
            this.generalsPage.Size = new System.Drawing.Size(773, 580);
            this.generalsPage.TabIndex = 0;
            this.generalsPage.Text = "Generali";
            this.generalsPage.UseVisualStyleBackColor = true;
            // 
            // advancedPage
            // 
            this.advancedPage.Location = new System.Drawing.Point(23, 4);
            this.advancedPage.Name = "advancedPage";
            this.advancedPage.Padding = new System.Windows.Forms.Padding(3);
            this.advancedPage.Size = new System.Drawing.Size(773, 580);
            this.advancedPage.TabIndex = 1;
            this.advancedPage.Text = "Avanzate";
            this.advancedPage.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Cursor = System.Windows.Forms.Cursors.Default;
            this.splitContainer1.Size = new System.Drawing.Size(767, 574);
            this.splitContainer1.SplitterDistance = 255;
            this.splitContainer1.TabIndex = 0;
            // 
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 588);
            this.Controls.Add(this.settingControl);
            this.Name = "Settings";
            this.Text = "Settings";
            this.settingControl.ResumeLayout(false);
            this.generalsPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl settingControl;
        private System.Windows.Forms.TabPage generalsPage;
        private System.Windows.Forms.TabPage advancedPage;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}