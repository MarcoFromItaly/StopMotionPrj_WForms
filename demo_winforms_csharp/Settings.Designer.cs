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
            this.advancedPage = new System.Windows.Forms.TabPage();
            this.generalsPage = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.settingControl.SuspendLayout();
            this.generalsPage.SuspendLayout();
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
            // generalsPage
            // 
            this.generalsPage.Controls.Add(this.button1);
            this.generalsPage.Controls.Add(this.label1);
            this.generalsPage.Location = new System.Drawing.Point(23, 4);
            this.generalsPage.Name = "generalsPage";
            this.generalsPage.Padding = new System.Windows.Forms.Padding(3);
            this.generalsPage.Size = new System.Drawing.Size(773, 580);
            this.generalsPage.TabIndex = 0;
            this.generalsPage.Text = "Generali";
            this.generalsPage.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chose the device";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(309, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Apri...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            this.generalsPage.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl settingControl;
        private System.Windows.Forms.TabPage advancedPage;
        private System.Windows.Forms.TabPage generalsPage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
    }
}