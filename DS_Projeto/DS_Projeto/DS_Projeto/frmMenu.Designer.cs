namespace DS_Projeto
{
    partial class frmMenu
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            configuraçõesToolStripMenuItem = new ToolStripMenuItem();
            sobreNósToolStripMenuItem = new ToolStripMenuItem();
            sobreNósToolStripMenuItem1 = new ToolStripMenuItem();
            lbl_DataHora = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lbl_bemvindo = new Label();
            pictureBox1 = new PictureBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { configuraçõesToolStripMenuItem, sobreNósToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // configuraçõesToolStripMenuItem
            // 
            configuraçõesToolStripMenuItem.Name = "configuraçõesToolStripMenuItem";
            configuraçõesToolStripMenuItem.Size = new Size(96, 20);
            configuraçõesToolStripMenuItem.Text = "Configurações";
            // 
            // sobreNósToolStripMenuItem
            // 
            sobreNósToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sobreNósToolStripMenuItem1 });
            sobreNósToolStripMenuItem.Name = "sobreNósToolStripMenuItem";
            sobreNósToolStripMenuItem.Size = new Size(50, 20);
            sobreNósToolStripMenuItem.Text = "Ajuda";
            sobreNósToolStripMenuItem.Click += sobreNósToolStripMenuItem_Click;
            // 
            // sobreNósToolStripMenuItem1
            // 
            sobreNósToolStripMenuItem1.Name = "sobreNósToolStripMenuItem1";
            sobreNósToolStripMenuItem1.Size = new Size(128, 22);
            sobreNósToolStripMenuItem1.Text = "Sobre Nós";
            // 
            // lbl_DataHora
            // 
            lbl_DataHora.AutoSize = true;
            lbl_DataHora.Font = new Font("Mongolian Baiti", 28F);
            lbl_DataHora.Location = new Point(225, 136);
            lbl_DataHora.Name = "lbl_DataHora";
            lbl_DataHora.Size = new Size(365, 40);
            lbl_DataHora.TabIndex = 1;
            lbl_DataHora.Text = "dd/mm/aaaa hh/mm/ss";
            lbl_DataHora.Click += label1_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lbl_bemvindo
            // 
            lbl_bemvindo.AutoSize = true;
            lbl_bemvindo.Font = new Font("Segoe UI", 18F);
            lbl_bemvindo.Location = new Point(314, 71);
            lbl_bemvindo.Name = "lbl_bemvindo";
            lbl_bemvindo.Size = new Size(168, 32);
            lbl_bemvindo.TabIndex = 2;
            lbl_bemvindo.Text = "lbl_boasvindas";
            lbl_bemvindo.Click += lbl_bemvindo_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.日本語を勉強して;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(12, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 74);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(lbl_bemvindo);
            Controls.Add(lbl_DataHora);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmMenu";
            Text = "frmMenu";
            Load += frmMenu_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem configuraçõesToolStripMenuItem;
        private ToolStripMenuItem sobreNósToolStripMenuItem;
        private ToolStripMenuItem sobreNósToolStripMenuItem1;
        private Label lbl_DataHora;
        private System.Windows.Forms.Timer timer1;
        public Label lbl_bemvindo;
        private PictureBox pictureBox1;
    }
}