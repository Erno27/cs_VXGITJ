namespace cs_VXGITJ
{
    partial class UCBerlesek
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            lakoIdDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            lakoBindingSource = new BindingSource(components);
            eszkozIdDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            eszkozBindingSource = new BindingSource(components);
            kiadasDatumDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            napokDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            berlesBindingSource = new BindingSource(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            buttonmentes = new Button();
            buttonuj = new Button();
            buttontorles = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lakoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eszkozBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)berlesBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Left;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { lakoIdDataGridViewTextBoxColumn, eszkozIdDataGridViewTextBoxColumn, kiadasDatumDataGridViewTextBoxColumn, napokDataGridViewTextBoxColumn });
            dataGridView1.DataSource = berlesBindingSource;
            dataGridView1.Location = new Point(22, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(564, 198);
            dataGridView1.TabIndex = 0;
            // 
            // lakoIdDataGridViewTextBoxColumn
            // 
            lakoIdDataGridViewTextBoxColumn.DataPropertyName = "LakoId";
            lakoIdDataGridViewTextBoxColumn.DataSource = lakoBindingSource;
            lakoIdDataGridViewTextBoxColumn.DisplayMember = "Nev";
            lakoIdDataGridViewTextBoxColumn.HeaderText = "LakoId";
            lakoIdDataGridViewTextBoxColumn.Name = "lakoIdDataGridViewTextBoxColumn";
            lakoIdDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            lakoIdDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            lakoIdDataGridViewTextBoxColumn.ValueMember = "LakoId";
            // 
            // lakoBindingSource
            // 
            lakoBindingSource.DataSource = typeof(Models.Lako);
            // 
            // eszkozIdDataGridViewTextBoxColumn
            // 
            eszkozIdDataGridViewTextBoxColumn.DataPropertyName = "EszkozId";
            eszkozIdDataGridViewTextBoxColumn.DataSource = eszkozBindingSource;
            eszkozIdDataGridViewTextBoxColumn.DisplayMember = "Nev";
            eszkozIdDataGridViewTextBoxColumn.HeaderText = "EszkozId";
            eszkozIdDataGridViewTextBoxColumn.Name = "eszkozIdDataGridViewTextBoxColumn";
            eszkozIdDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            eszkozIdDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            eszkozIdDataGridViewTextBoxColumn.ValueMember = "EszkozId";
            // 
            // eszkozBindingSource
            // 
            eszkozBindingSource.DataSource = typeof(Models.Eszkoz);
            // 
            // kiadasDatumDataGridViewTextBoxColumn
            // 
            kiadasDatumDataGridViewTextBoxColumn.DataPropertyName = "KiadasDatum";
            kiadasDatumDataGridViewTextBoxColumn.HeaderText = "KiadasDatum";
            kiadasDatumDataGridViewTextBoxColumn.Name = "kiadasDatumDataGridViewTextBoxColumn";
            // 
            // napokDataGridViewTextBoxColumn
            // 
            napokDataGridViewTextBoxColumn.DataPropertyName = "Napok";
            napokDataGridViewTextBoxColumn.HeaderText = "Napok";
            napokDataGridViewTextBoxColumn.Name = "napokDataGridViewTextBoxColumn";
            // 
            // berlesBindingSource
            // 
            berlesBindingSource.DataSource = typeof(Models.Berles);
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(36, 300);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 1;
            label1.Text = "Név:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(139, 300);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 2;
            label2.Text = "Eszköz: ";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(244, 300);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 3;
            label3.Text = "Napok: ";
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Left;
            comboBox1.DataBindings.Add(new Binding("SelectedValue", berlesBindingSource, "LakoId", true));
            comboBox1.DataSource = lakoBindingSource;
            comboBox1.DisplayMember = "Nev";
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(22, 330);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(71, 23);
            comboBox1.TabIndex = 4;
            comboBox1.ValueMember = "LakoId";
            // 
            // comboBox2
            // 
            comboBox2.Anchor = AnchorStyles.Left;
            comboBox2.DataBindings.Add(new Binding("SelectedValue", berlesBindingSource, "EszkozId", true));
            comboBox2.DataSource = eszkozBindingSource;
            comboBox2.DisplayMember = "Nev";
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(125, 330);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(71, 23);
            comboBox2.TabIndex = 5;
            comboBox2.ValueMember = "EszkozId";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Anchor = AnchorStyles.Left;
            numericUpDown1.DataBindings.Add(new Binding("Value", berlesBindingSource, "Napok", true));
            numericUpDown1.Location = new Point(235, 327);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(80, 23);
            numericUpDown1.TabIndex = 6;
            // 
            // buttonmentes
            // 
            buttonmentes.Anchor = AnchorStyles.Left;
            buttonmentes.Location = new Point(337, 295);
            buttonmentes.Name = "buttonmentes";
            buttonmentes.Size = new Size(84, 37);
            buttonmentes.TabIndex = 7;
            buttonmentes.Text = "Mentés";
            buttonmentes.UseVisualStyleBackColor = true;
            buttonmentes.Click += buttonmentes_Click;
            // 
            // buttonuj
            // 
            buttonuj.Anchor = AnchorStyles.Left;
            buttonuj.Location = new Point(460, 300);
            buttonuj.Name = "buttonuj";
            buttonuj.Size = new Size(126, 71);
            buttonuj.TabIndex = 8;
            buttonuj.Text = "Új bérlés";
            buttonuj.UseVisualStyleBackColor = true;
            buttonuj.Click += buttonuj_Click;
            // 
            // buttontorles
            // 
            buttontorles.Anchor = AnchorStyles.Left;
            buttontorles.Location = new Point(337, 338);
            buttontorles.Name = "buttontorles";
            buttontorles.Size = new Size(82, 33);
            buttontorles.TabIndex = 9;
            buttontorles.Text = "Törlés";
            buttontorles.UseVisualStyleBackColor = true;
            buttontorles.Click += buttontorles_Click;
            // 
            // UCBerlesek
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttontorles);
            Controls.Add(buttonuj);
            Controls.Add(buttonmentes);
            Controls.Add(numericUpDown1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "UCBerlesek";
            Size = new Size(775, 466);
            Load += UCBerlesek_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)lakoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)eszkozBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)berlesBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewComboBoxColumn lakoIdDataGridViewTextBoxColumn;
        private BindingSource lakoBindingSource;
        private DataGridViewComboBoxColumn eszkozIdDataGridViewTextBoxColumn;
        private BindingSource eszkozBindingSource;
        private DataGridViewTextBoxColumn kiadasDatumDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn napokDataGridViewTextBoxColumn;
        private BindingSource berlesBindingSource;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private NumericUpDown numericUpDown1;
        private Button buttonmentes;
        private Button buttonuj;
        private Button buttontorles;
    }
}
