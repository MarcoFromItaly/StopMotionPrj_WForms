namespace demo_winforms_csharp
{
    partial class StartWin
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
            this.recent_panel = new System.Windows.Forms.Panel();
            this.recent_lbl = new System.Windows.Forms.Label();
            this.appName_lbl = new System.Windows.Forms.Label();
            this.lvRecenti = new System.Windows.Forms.ListView();
            this.txtCerca = new System.Windows.Forms.TextBox();
            this.createPrj_btn = new System.Windows.Forms.Button();
            this.create_panel = new System.Windows.Forms.Panel();
            this.txtNomeProgetto = new System.Windows.Forms.TextBox();
            this.name_lbl = new System.Windows.Forms.Label();
            this.create_btn = new System.Windows.Forms.Button();
            this.txtPercorso = new System.Windows.Forms.TextBox();
            this.Dir_btn = new System.Windows.Forms.Button();
            this.back_btn = new System.Windows.Forms.Button();
            this.recent_panel.SuspendLayout();
            this.create_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // recent_panel
            // 
            this.recent_panel.Controls.Add(this.createPrj_btn);
            this.recent_panel.Controls.Add(this.txtCerca);
            this.recent_panel.Controls.Add(this.lvRecenti);
            this.recent_panel.Controls.Add(this.recent_lbl);
            this.recent_panel.Controls.Add(this.appName_lbl);
            this.recent_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.recent_panel.Location = new System.Drawing.Point(0, 0);
            this.recent_panel.Name = "recent_panel";
            this.recent_panel.Size = new System.Drawing.Size(800, 450);
            this.recent_panel.TabIndex = 0;
            // 
            // recent_lbl
            // 
            this.recent_lbl.AutoSize = true;
            this.recent_lbl.Location = new System.Drawing.Point(12, 80);
            this.recent_lbl.Name = "recent_lbl";
            this.recent_lbl.Size = new System.Drawing.Size(60, 13);
            this.recent_lbl.TabIndex = 3;
            this.recent_lbl.Text = "Apri recenti";
            // 
            // appName_lbl
            // 
            this.appName_lbl.AutoSize = true;
            this.appName_lbl.Font = new System.Drawing.Font("Lucida Console", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appName_lbl.Location = new System.Drawing.Point(12, 9);
            this.appName_lbl.Name = "appName_lbl";
            this.appName_lbl.Size = new System.Drawing.Size(40, 16);
            this.appName_lbl.TabIndex = 2;
            this.appName_lbl.Text = "App";
            // 
            // lvRecenti
            // 
            this.lvRecenti.HideSelection = false;
            this.lvRecenti.Location = new System.Drawing.Point(15, 141);
            this.lvRecenti.Name = "lvRecenti";
            this.lvRecenti.Size = new System.Drawing.Size(344, 306);
            this.lvRecenti.TabIndex = 4;
            this.lvRecenti.UseCompatibleStateImageBehavior = false;
            // 
            // txtCerca
            // 
            this.txtCerca.Location = new System.Drawing.Point(36, 105);
            this.txtCerca.Name = "txtCerca";
            this.txtCerca.Size = new System.Drawing.Size(100, 20);
            this.txtCerca.TabIndex = 5;
            // 
            // createPrj_btn
            // 
            this.createPrj_btn.Location = new System.Drawing.Point(547, 73);
            this.createPrj_btn.Name = "createPrj_btn";
            this.createPrj_btn.Size = new System.Drawing.Size(145, 52);
            this.createPrj_btn.TabIndex = 6;
            this.createPrj_btn.Text = "Crea Progetto";
            this.createPrj_btn.UseVisualStyleBackColor = true;
            this.createPrj_btn.Click += new System.EventHandler(this.createPrj_btn_Click);
            // 
            // create_panel
            // 
            this.create_panel.Controls.Add(this.back_btn);
            this.create_panel.Controls.Add(this.Dir_btn);
            this.create_panel.Controls.Add(this.txtPercorso);
            this.create_panel.Controls.Add(this.create_btn);
            this.create_panel.Controls.Add(this.name_lbl);
            this.create_panel.Controls.Add(this.txtNomeProgetto);
            this.create_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.create_panel.Location = new System.Drawing.Point(0, 0);
            this.create_panel.Name = "create_panel";
            this.create_panel.Size = new System.Drawing.Size(800, 450);
            this.create_panel.TabIndex = 7;
            this.create_panel.Visible = false;
            // 
            // txtNomeProgetto
            // 
            this.txtNomeProgetto.Location = new System.Drawing.Point(36, 57);
            this.txtNomeProgetto.Name = "txtNomeProgetto";
            this.txtNomeProgetto.Size = new System.Drawing.Size(100, 20);
            this.txtNomeProgetto.TabIndex = 0;
            // 
            // name_lbl
            // 
            this.name_lbl.AutoSize = true;
            this.name_lbl.Location = new System.Drawing.Point(36, 29);
            this.name_lbl.Name = "name_lbl";
            this.name_lbl.Size = new System.Drawing.Size(77, 13);
            this.name_lbl.TabIndex = 1;
            this.name_lbl.Text = "Nome progetto";
            // 
            // create_btn
            // 
            this.create_btn.Location = new System.Drawing.Point(60, 183);
            this.create_btn.Name = "create_btn";
            this.create_btn.Size = new System.Drawing.Size(147, 23);
            this.create_btn.TabIndex = 2;
            this.create_btn.Text = "Crea Progetto";
            this.create_btn.UseVisualStyleBackColor = true;
            this.create_btn.Click += new System.EventHandler(this.create_btn_Click);
            // 
            // txtPercorso
            // 
            this.txtPercorso.Location = new System.Drawing.Point(36, 115);
            this.txtPercorso.Name = "txtPercorso";
            this.txtPercorso.Size = new System.Drawing.Size(374, 20);
            this.txtPercorso.TabIndex = 3;
            // 
            // Dir_btn
            // 
            this.Dir_btn.Location = new System.Drawing.Point(404, 115);
            this.Dir_btn.Name = "Dir_btn";
            this.Dir_btn.Size = new System.Drawing.Size(30, 20);
            this.Dir_btn.TabIndex = 4;
            this.Dir_btn.Text = "...";
            this.Dir_btn.UseVisualStyleBackColor = true;
            this.Dir_btn.Click += new System.EventHandler(this.Dir_btn_Click);
            // 
            // back_btn
            // 
            this.back_btn.Location = new System.Drawing.Point(12, 415);
            this.back_btn.Name = "back_btn";
            this.back_btn.Size = new System.Drawing.Size(147, 23);
            this.back_btn.TabIndex = 5;
            this.back_btn.Text = "Indietro";
            this.back_btn.UseVisualStyleBackColor = true;
            this.back_btn.Click += new System.EventHandler(this.back_btn_Click);
            // 
            // StartWin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.create_panel);
            this.Controls.Add(this.recent_panel);
            this.Name = "StartWin";
            this.Text = "StartWin";
            this.recent_panel.ResumeLayout(false);
            this.recent_panel.PerformLayout();
            this.create_panel.ResumeLayout(false);
            this.create_panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel recent_panel;
        private System.Windows.Forms.TextBox txtCerca;
        private System.Windows.Forms.ListView lvRecenti;
        private System.Windows.Forms.Label recent_lbl;
        private System.Windows.Forms.Label appName_lbl;
        private System.Windows.Forms.Button createPrj_btn;
        private System.Windows.Forms.Panel create_panel;
        private System.Windows.Forms.Button create_btn;
        private System.Windows.Forms.Label name_lbl;
        private System.Windows.Forms.TextBox txtNomeProgetto;
        private System.Windows.Forms.Button Dir_btn;
        private System.Windows.Forms.TextBox txtPercorso;
        private System.Windows.Forms.Button back_btn;
    }
}