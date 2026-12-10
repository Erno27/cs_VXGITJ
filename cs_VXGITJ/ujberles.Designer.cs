namespace cs_VXGITJ
{
    partial class ujberles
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            comboBox1 = new ComboBox();
            lakoBindingSource = new BindingSource(components);
            comboBox2 = new ComboBox();
            eszkozBindingSource = new BindingSource(components);
            dateTimePicker1 = new DateTimePicker();
            buttonno = new Button();
            buttonyes = new Button();
            numericUpDown1 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)lakoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eszkozBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(60, 45);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(60, 83);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 1;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(60, 115);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 2;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Location = new Point(60, 149);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 3;
            label4.Text = "label4";
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Left;
            comboBox1.DataSource = lakoBindingSource;
            comboBox1.DisplayMember = "Nev";
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(120, 45);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 4;
            comboBox1.ValueMember = "LakoId";
            // 
            // lakoBindingSource
            // 
            lakoBindingSource.DataSource = typeof(Models.Lako);
            // 
            // comboBox2
            // 
            comboBox2.Anchor = AnchorStyles.Left;
            comboBox2.DataSource = eszkozBindingSource;
            comboBox2.DisplayMember = "Nev";
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(120, 83);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 23);
            comboBox2.TabIndex = 5;
            comboBox2.ValueMember = "EszkozId";
            // 
            // eszkozBindingSource
            // 
            eszkozBindingSource.DataSource = typeof(Models.Eszkoz);
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Anchor = AnchorStyles.Left;
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(120, 115);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(137, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // buttonno
            // 
            buttonno.Anchor = AnchorStyles.Left;
            buttonno.DialogResult = DialogResult.Cancel;
            buttonno.Location = new Point(60, 268);
            buttonno.Name = "buttonno";
            buttonno.Size = new Size(86, 58);
            buttonno.TabIndex = 8;
            buttonno.Text = "Cancel";
            buttonno.UseVisualStyleBackColor = true;
            // 
            // buttonyes
            // 
            buttonyes.Anchor = AnchorStyles.Left;
            buttonyes.DialogResult = DialogResult.OK;
            buttonyes.Location = new Point(182, 268);
            buttonyes.Name = "buttonyes";
            buttonyes.Size = new Size(89, 58);
            buttonyes.TabIndex = 9;
            buttonyes.Text = "OK";
            buttonyes.UseVisualStyleBackColor = true;
            buttonyes.Click += buttonyes_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Anchor = AnchorStyles.Left;
            numericUpDown1.Location = new Point(120, 149);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(123, 23);
            numericUpDown1.TabIndex = 11;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged_1;
            // 
            // ujberles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numericUpDown1);
            Controls.Add(buttonyes);
            Controls.Add(buttonno);
            Controls.Add(dateTimePicker1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ujberles";
            Text = "ujberles";
            Load += ujberles_Load;
            ((System.ComponentModel.ISupportInitialize)lakoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)eszkozBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox comboBox1;
        private BindingSource lakoBindingSource;
        private ComboBox comboBox2;
        private BindingSource eszkozBindingSource;
        private DateTimePicker dateTimePicker1;
        private Button buttonno;
        private Button buttonyes;
        private NumericUpDown numericUpDown1;
    }
}