namespace cs_VXGITJ
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelbal = new Panel();
            buttonstat = new Button();
            buttonlakok = new Button();
            buttonberles = new Button();
            paneljobb = new Panel();
            panelbal.SuspendLayout();
            SuspendLayout();
            // 
            // panelbal
            // 
            panelbal.Controls.Add(buttonstat);
            panelbal.Controls.Add(buttonlakok);
            panelbal.Controls.Add(buttonberles);
            panelbal.Dock = DockStyle.Left;
            panelbal.Location = new Point(0, 0);
            panelbal.Name = "panelbal";
            panelbal.Size = new Size(200, 450);
            panelbal.TabIndex = 0;
            // 
            // buttonstat
            // 
            buttonstat.Anchor = AnchorStyles.Left;
            buttonstat.Location = new Point(35, 307);
            buttonstat.Name = "buttonstat";
            buttonstat.Size = new Size(92, 76);
            buttonstat.TabIndex = 2;
            buttonstat.Text = "Statisztika";
            buttonstat.UseVisualStyleBackColor = true;
            buttonstat.Click += buttonstat_Click;
            // 
            // buttonlakok
            // 
            buttonlakok.Anchor = AnchorStyles.Left;
            buttonlakok.Location = new Point(35, 179);
            buttonlakok.Name = "buttonlakok";
            buttonlakok.Size = new Size(92, 76);
            buttonlakok.TabIndex = 1;
            buttonlakok.Text = "Lakók";
            buttonlakok.UseVisualStyleBackColor = true;
            buttonlakok.Click += buttonlakok_Click;
            // 
            // buttonberles
            // 
            buttonberles.Anchor = AnchorStyles.Left;
            buttonberles.Location = new Point(35, 58);
            buttonberles.Name = "buttonberles";
            buttonberles.Size = new Size(92, 76);
            buttonberles.TabIndex = 0;
            buttonberles.Text = "Bérlések";
            buttonberles.UseVisualStyleBackColor = true;
            buttonberles.Click += buttonberles_Click;
            // 
            // paneljobb
            // 
            paneljobb.Dock = DockStyle.Fill;
            paneljobb.Location = new Point(200, 0);
            paneljobb.Name = "paneljobb";
            paneljobb.Size = new Size(600, 450);
            paneljobb.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(paneljobb);
            Controls.Add(panelbal);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            panelbal.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelbal;
        private Panel paneljobb;
        private Button buttonstat;
        private Button buttonlakok;
        private Button buttonberles;
    }
}
