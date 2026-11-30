using System.ComponentModel;

namespace demo_winforms_csharp
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Watch_Dir_fSW = new System.IO.FileSystemWatcher();
            this.Fotocamera_PB = new System.Windows.Forms.PictureBox();
            this.Photo_Btn = new System.Windows.Forms.Button();
            this.Camera_Lbl = new System.Windows.Forms.Label();
            this.LiveView_Btn = new System.Windows.Forms.Button();
            this.FPS_nUD = new System.Windows.Forms.NumericUpDown();
            this.FPS_Lbl = new System.Windows.Forms.Label();
            this.Batteria_Lbl = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.ISO_Lbl = new System.Windows.Forms.Label();
            this.test = new System.Windows.Forms.RichTextBox();
            this.ISOAuto_btn = new System.Windows.Forms.Button();
            this.ISO_cmb = new System.Windows.Forms.ComboBox();
            this.Message_TT = new System.Windows.Forms.ToolTip(this.components);
            this.Mode_cmb = new System.Windows.Forms.ComboBox();
            this.Mode_lbl = new System.Windows.Forms.Label();
            this.Connect_btn = new System.Windows.Forms.Button();
            this.ReportCapabilities_btn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.PlayPause_btn = new System.Windows.Forms.Button();
            this.timerFPS = new System.Windows.Forms.Timer(this.components);
            this.Focus_btn = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ciaoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveProject_MenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.importProject_MenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importPhoto_MenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.esportaToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mp4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.preferences_MenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchToolStripMenuItem = new System.Windows.Forms.ToolStripTextBox();
            this.NameProj_TS = new System.Windows.Forms.ToolStripTextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.timeline = new demo_winforms_csharp.ImageTimeline();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.Watch_Dir_fSW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Fotocamera_PB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FPS_nUD)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Watch_Dir_fSW
            // 
            this.Watch_Dir_fSW.EnableRaisingEvents = true;
            this.Watch_Dir_fSW.SynchronizingObject = this;
            // 
            // Fotocamera_PB
            // 
            this.Fotocamera_PB.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Fotocamera_PB.Dock = System.Windows.Forms.DockStyle.Top;
            this.Fotocamera_PB.Location = new System.Drawing.Point(0, 0);
            this.Fotocamera_PB.Margin = new System.Windows.Forms.Padding(2);
            this.Fotocamera_PB.Name = "Fotocamera_PB";
            this.Fotocamera_PB.Size = new System.Drawing.Size(465, 269);
            this.Fotocamera_PB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Fotocamera_PB.TabIndex = 0;
            this.Fotocamera_PB.TabStop = false;
            // 
            // Photo_Btn
            // 
            this.Photo_Btn.Location = new System.Drawing.Point(482, 92);
            this.Photo_Btn.Margin = new System.Windows.Forms.Padding(2);
            this.Photo_Btn.Name = "Photo_Btn";
            this.Photo_Btn.Size = new System.Drawing.Size(74, 29);
            this.Photo_Btn.TabIndex = 2;
            this.Photo_Btn.Text = "scatta foto";
            this.Photo_Btn.UseVisualStyleBackColor = true;
            this.Photo_Btn.Click += new System.EventHandler(this.button_capture_Click);
            // 
            // Camera_Lbl
            // 
            this.Camera_Lbl.AutoSize = true;
            this.Camera_Lbl.Location = new System.Drawing.Point(482, 58);
            this.Camera_Lbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Camera_Lbl.Name = "Camera_Lbl";
            this.Camera_Lbl.Size = new System.Drawing.Size(52, 13);
            this.Camera_Lbl.TabIndex = 3;
            this.Camera_Lbl.Text = "CAMERA";
            // 
            // LiveView_Btn
            // 
            this.LiveView_Btn.Location = new System.Drawing.Point(482, 124);
            this.LiveView_Btn.Margin = new System.Windows.Forms.Padding(2);
            this.LiveView_Btn.Name = "LiveView_Btn";
            this.LiveView_Btn.Size = new System.Drawing.Size(104, 29);
            this.LiveView_Btn.TabIndex = 4;
            this.LiveView_Btn.Text = "Attiva LiveView";
            this.LiveView_Btn.UseVisualStyleBackColor = true;
            this.LiveView_Btn.Click += new System.EventHandler(this.button_toggleLiveView_Click);
            // 
            // FPS_nUD
            // 
            this.FPS_nUD.Location = new System.Drawing.Point(488, 190);
            this.FPS_nUD.Margin = new System.Windows.Forms.Padding(2);
            this.FPS_nUD.Maximum = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.FPS_nUD.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FPS_nUD.Name = "FPS_nUD";
            this.FPS_nUD.Size = new System.Drawing.Size(90, 20);
            this.FPS_nUD.TabIndex = 5;
            this.FPS_nUD.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.FPS_nUD.ValueChanged += new System.EventHandler(this.NudFps_ValueChanged);
            // 
            // FPS_Lbl
            // 
            this.FPS_Lbl.AutoSize = true;
            this.FPS_Lbl.Location = new System.Drawing.Point(485, 172);
            this.FPS_Lbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.FPS_Lbl.Name = "FPS_Lbl";
            this.FPS_Lbl.Size = new System.Drawing.Size(27, 13);
            this.FPS_Lbl.TabIndex = 6;
            this.FPS_Lbl.Text = "FPS";
            // 
            // Batteria_Lbl
            // 
            this.Batteria_Lbl.AutoSize = true;
            this.Batteria_Lbl.Location = new System.Drawing.Point(1095, 49);
            this.Batteria_Lbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Batteria_Lbl.Name = "Batteria_Lbl";
            this.Batteria_Lbl.Size = new System.Drawing.Size(49, 13);
            this.Batteria_Lbl.TabIndex = 10;
            this.Batteria_Lbl.Text = "Batteria: ";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // ISO_Lbl
            // 
            this.ISO_Lbl.AutoSize = true;
            this.ISO_Lbl.Location = new System.Drawing.Point(485, 227);
            this.ISO_Lbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ISO_Lbl.Name = "ISO_Lbl";
            this.ISO_Lbl.Size = new System.Drawing.Size(25, 13);
            this.ISO_Lbl.TabIndex = 14;
            this.ISO_Lbl.Text = "ISO";
            // 
            // test
            // 
            this.test.Location = new System.Drawing.Point(12, 679);
            this.test.Name = "test";
            this.test.Size = new System.Drawing.Size(525, 96);
            this.test.TabIndex = 15;
            this.test.Text = "Tipo ISOControl:";
            // 
            // ISOAuto_btn
            // 
            this.ISOAuto_btn.Location = new System.Drawing.Point(602, 58);
            this.ISOAuto_btn.Margin = new System.Windows.Forms.Padding(2);
            this.ISOAuto_btn.Name = "ISOAuto_btn";
            this.ISOAuto_btn.Size = new System.Drawing.Size(98, 44);
            this.ISOAuto_btn.TabIndex = 16;
            this.ISOAuto_btn.Text = "Attiva Iso-Auto";
            this.ISOAuto_btn.UseVisualStyleBackColor = true;
            this.ISOAuto_btn.Click += new System.EventHandler(this.ISOAuto_btn_Click);
            // 
            // ISO_cmb
            // 
            this.ISO_cmb.FormattingEnabled = true;
            this.ISO_cmb.Location = new System.Drawing.Point(488, 243);
            this.ISO_cmb.Name = "ISO_cmb";
            this.ISO_cmb.Size = new System.Drawing.Size(121, 21);
            this.ISO_cmb.TabIndex = 17;
            this.ISO_cmb.SelectedIndexChanged += new System.EventHandler(this.ISO_cmb_SelectedIndexChanged);
            // 
            // Message_TT
            // 
            this.Message_TT.AutoPopDelay = 5000;
            this.Message_TT.InitialDelay = 0;
            this.Message_TT.ReshowDelay = 100;
            // 
            // Mode_cmb
            // 
            this.Mode_cmb.FormattingEnabled = true;
            this.Mode_cmb.Location = new System.Drawing.Point(488, 292);
            this.Mode_cmb.Name = "Mode_cmb";
            this.Mode_cmb.Size = new System.Drawing.Size(121, 21);
            this.Mode_cmb.TabIndex = 19;
            this.Mode_cmb.SelectedIndexChanged += new System.EventHandler(this.Mode_cmb_SelectedIndexChanged);
            // 
            // Mode_lbl
            // 
            this.Mode_lbl.AutoSize = true;
            this.Mode_lbl.Location = new System.Drawing.Point(485, 276);
            this.Mode_lbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Mode_lbl.Name = "Mode_lbl";
            this.Mode_lbl.Size = new System.Drawing.Size(34, 13);
            this.Mode_lbl.TabIndex = 18;
            this.Mode_lbl.Text = "Mode";
            // 
            // Connect_btn
            // 
            this.Connect_btn.Location = new System.Drawing.Point(739, 59);
            this.Connect_btn.Name = "Connect_btn";
            this.Connect_btn.Size = new System.Drawing.Size(87, 22);
            this.Connect_btn.TabIndex = 20;
            this.Connect_btn.Text = "Connect";
            this.Connect_btn.UseVisualStyleBackColor = true;
            this.Connect_btn.Click += new System.EventHandler(this.Connect_btn_Click);
            // 
            // ReportCapabilities_btn
            // 
            this.ReportCapabilities_btn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ReportCapabilities_btn.Location = new System.Drawing.Point(0, 21);
            this.ReportCapabilities_btn.Name = "ReportCapabilities_btn";
            this.ReportCapabilities_btn.Size = new System.Drawing.Size(200, 79);
            this.ReportCapabilities_btn.TabIndex = 22;
            this.ReportCapabilities_btn.Text = "Cartella :     D:\\Projects\\VisualStudio2022\\Stop_Motion_App\\nikoncswrapper_v2.1\\s" +
    "rc\\demo_winforms_csharp\\bin\\Debug\\Reports";
            this.ReportCapabilities_btn.UseVisualStyleBackColor = true;
            this.ReportCapabilities_btn.Click += new System.EventHandler(this.ReportCapabilities_btn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "Report Capabilities";
            // 
            // PlayPause_btn
            // 
            this.PlayPause_btn.Location = new System.Drawing.Point(615, 190);
            this.PlayPause_btn.Name = "PlayPause_btn";
            this.PlayPause_btn.Size = new System.Drawing.Size(75, 23);
            this.PlayPause_btn.TabIndex = 24;
            this.PlayPause_btn.Text = "Play";
            this.PlayPause_btn.UseVisualStyleBackColor = true;
            this.PlayPause_btn.Click += new System.EventHandler(this.PlayPause_btn_Click);
            // 
            // Focus_btn
            // 
            this.Focus_btn.Location = new System.Drawing.Point(602, 124);
            this.Focus_btn.Name = "Focus_btn";
            this.Focus_btn.Size = new System.Drawing.Size(75, 23);
            this.Focus_btn.TabIndex = 25;
            this.Focus_btn.Text = "Focus";
            this.Focus_btn.UseVisualStyleBackColor = true;
            this.Focus_btn.Click += new System.EventHandler(this.Focus_btn_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ciaoToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(97, 26);
            // 
            // ciaoToolStripMenuItem
            // 
            this.ciaoToolStripMenuItem.Name = "ciaoToolStripMenuItem";
            this.ciaoToolStripMenuItem.Size = new System.Drawing.Size(96, 22);
            this.ciaoToolStripMenuItem.Text = "ciao";
            // 
            // pToolStripMenuItem
            // 
            this.pToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveProject_MenuItem,
            this.toolStripSeparator1,
            this.importProject_MenuItem,
            this.importPhoto_MenuItem,
            this.esportaToolStripMenuItem1,
            this.preferences_MenuItem});
            this.pToolStripMenuItem.Name = "pToolStripMenuItem";
            this.pToolStripMenuItem.Size = new System.Drawing.Size(37, 23);
            this.pToolStripMenuItem.Text = "&File";
            // 
            // saveProject_MenuItem
            // 
            this.saveProject_MenuItem.Name = "saveProject_MenuItem";
            this.saveProject_MenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveProject_MenuItem.Size = new System.Drawing.Size(206, 22);
            this.saveProject_MenuItem.Text = "&Salva";
            this.saveProject_MenuItem.Click += new System.EventHandler(this.saveProject_MenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(203, 6);
            // 
            // importProject_MenuItem
            // 
            this.importProject_MenuItem.Name = "importProject_MenuItem";
            this.importProject_MenuItem.Size = new System.Drawing.Size(206, 22);
            this.importProject_MenuItem.Text = "&Importa cartella Progetto";
            this.importProject_MenuItem.Click += new System.EventHandler(this.importProject_MenuItem_Click);
            // 
            // importPhoto_MenuItem
            // 
            this.importPhoto_MenuItem.Name = "importPhoto_MenuItem";
            this.importPhoto_MenuItem.Size = new System.Drawing.Size(206, 22);
            this.importPhoto_MenuItem.Text = "&Importa foto";
            this.importPhoto_MenuItem.Click += new System.EventHandler(this.importPhoto_MenuItem_Click);
            // 
            // esportaToolStripMenuItem1
            // 
            this.esportaToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mp4ToolStripMenuItem});
            this.esportaToolStripMenuItem1.Name = "esportaToolStripMenuItem1";
            this.esportaToolStripMenuItem1.Size = new System.Drawing.Size(206, 22);
            this.esportaToolStripMenuItem1.Text = "&Esporta...";
            // 
            // mp4ToolStripMenuItem
            // 
            this.mp4ToolStripMenuItem.Name = "mp4ToolStripMenuItem";
            this.mp4ToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.mp4ToolStripMenuItem.Text = ".mp4";
            this.mp4ToolStripMenuItem.Click += new System.EventHandler(this.mp4ToolStripMenuItem_Click);
            // 
            // preferences_MenuItem
            // 
            this.preferences_MenuItem.Name = "preferences_MenuItem";
            this.preferences_MenuItem.Size = new System.Drawing.Size(206, 22);
            this.preferences_MenuItem.Text = "&Preferenze";
            this.preferences_MenuItem.Click += new System.EventHandler(this.preferences_MenuItem_Click);
            // 
            // modifyToolStripMenuItem
            // 
            this.modifyToolStripMenuItem.Name = "modifyToolStripMenuItem";
            this.modifyToolStripMenuItem.Size = new System.Drawing.Size(57, 23);
            this.modifyToolStripMenuItem.Text = "&Modify";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 23);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // searchToolStripMenuItem
            // 
            this.searchToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            this.searchToolStripMenuItem.Size = new System.Drawing.Size(57, 23);
            this.searchToolStripMenuItem.Text = "Search";
            this.searchToolStripMenuItem.Click += new System.EventHandler(this.searchToolStripMenuItem_Click);
            // 
            // NameProj_TS
            // 
            this.NameProj_TS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.NameProj_TS.Name = "NameProj_TS";
            this.NameProj_TS.Size = new System.Drawing.Size(24, 23);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pToolStripMenuItem,
            this.modifyToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.searchToolStripMenuItem,
            this.NameProj_TS});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1183, 27);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // timeline
            // 
            this.timeline.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.timeline.CacheThumbHeight = 300;
            this.timeline.CacheThumbWidth = 400;
            this.timeline.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.timeline.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.timeline.LabelHeight = 5;
            this.timeline.Location = new System.Drawing.Point(0, 285);
            this.timeline.MarkerColor = System.Drawing.Color.Red;
            this.timeline.MarkerWidth = 3;
            this.timeline.Name = "timeline";
            this.timeline.PreserveAspect = true;
            this.timeline.Size = new System.Drawing.Size(465, 181);
            this.timeline.SortMode = TimelineSortMode.ByName;
            this.timeline.Spacing = 4;
            this.timeline.TabIndex = 26;
            this.timeline.TabStop = true;
            this.timeline.ThumbHeight = 80;
            this.timeline.ThumbWidth = 120;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ReportCapabilities_btn);
            this.panel1.Location = new System.Drawing.Point(852, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 27;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.Fotocamera_PB);
            this.panel2.Controls.Add(this.timeline);
            this.panel2.Location = new System.Drawing.Point(12, 44);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(465, 466);
            this.panel2.TabIndex = 28;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1183, 787);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Focus_btn);
            this.Controls.Add(this.PlayPause_btn);
            this.Controls.Add(this.Connect_btn);
            this.Controls.Add(this.Mode_cmb);
            this.Controls.Add(this.Mode_lbl);
            this.Controls.Add(this.ISO_cmb);
            this.Controls.Add(this.ISOAuto_btn);
            this.Controls.Add(this.test);
            this.Controls.Add(this.ISO_Lbl);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Batteria_Lbl);
            this.Controls.Add(this.FPS_Lbl);
            this.Controls.Add(this.FPS_nUD);
            this.Controls.Add(this.LiveView_Btn);
            this.Controls.Add(this.Camera_Lbl);
            this.Controls.Add(this.Photo_Btn);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "App StopMotion";
            ((System.ComponentModel.ISupportInitialize)(this.Watch_Dir_fSW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Fotocamera_PB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FPS_nUD)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.FileSystemWatcher Watch_Dir_fSW;
        private System.Windows.Forms.PictureBox Fotocamera_PB;
        private System.Windows.Forms.Button LiveView_Btn;
        private System.Windows.Forms.Label Camera_Lbl;
        private System.Windows.Forms.Button Photo_Btn;
        private System.Windows.Forms.Label FPS_Lbl;
        private System.Windows.Forms.NumericUpDown FPS_nUD;
        private System.Windows.Forms.Label Batteria_Lbl;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Label ISO_Lbl;
        private System.Windows.Forms.RichTextBox test;
        private System.Windows.Forms.Button ISOAuto_btn;
        private System.Windows.Forms.ComboBox ISO_cmb;
        private System.Windows.Forms.ToolTip Message_TT;
        private System.Windows.Forms.ComboBox Mode_cmb;
        private System.Windows.Forms.Label Mode_lbl;
        private System.Windows.Forms.Button Connect_btn;
        private System.Windows.Forms.Button ReportCapabilities_btn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button PlayPause_btn;
        private System.Windows.Forms.Timer timerFPS;
        private System.Windows.Forms.Button Focus_btn;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ciaoToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem pToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveProject_MenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem importProject_MenuItem;
        private System.Windows.Forms.ToolStripMenuItem importPhoto_MenuItem;
        private System.Windows.Forms.ToolStripMenuItem esportaToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mp4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem preferences_MenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox searchToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox NameProj_TS;
        private demo_winforms_csharp.ImageTimeline timeline;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
    }
}

