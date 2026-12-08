namespace PrototypeApp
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
            panel1 = new Panel();
            numCopies = new NumericUpDown();
            label2 = new Label();
            label1 = new Label();
            btnClone = new Button();
            btnBuild = new Button();
            cmbEvent = new ComboBox();
            btnClear = new Button();
            picBouquet = new PictureBox();
            txtCopy = new TextBox();
            lstCopies = new ListBox();
            label3 = new Label();
            txtOriginal = new TextBox();
            label4 = new Label();
            lblCount = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCopies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBouquet).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(numCopies);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnClone);
            panel1.Controls.Add(btnBuild);
            panel1.Controls.Add(cmbEvent);
            panel1.Controls.Add(btnClear);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(782, 60);
            panel1.TabIndex = 0;
            // 
            // numCopies
            // 
            numCopies.Location = new Point(533, 18);
            numCopies.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numCopies.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCopies.Name = "numCopies";
            numCopies.Size = new Size(100, 27);
            numCopies.TabIndex = 10;
            numCopies.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(415, 20);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 9;
            label2.Text = "Кількість копій";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 20);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 7;
            label1.Text = "Тип";
            // 
            // btnClone
            // 
            btnClone.Enabled = false;
            btnClone.Location = new Point(315, 16);
            btnClone.Name = "btnClone";
            btnClone.Size = new Size(94, 29);
            btnClone.TabIndex = 6;
            btnClone.Text = "Клонувати";
            btnClone.UseVisualStyleBackColor = true;
            btnClone.Click += btnClone_Click;
            // 
            // btnBuild
            // 
            btnBuild.Location = new Point(12, 16);
            btnBuild.Name = "btnBuild";
            btnBuild.Size = new Size(115, 29);
            btnBuild.TabIndex = 5;
            btnBuild.Text = "Скласти букет";
            btnBuild.UseVisualStyleBackColor = true;
            btnBuild.Click += btnBuild_Click;
            // 
            // cmbEvent
            // 
            cmbEvent.FormattingEnabled = true;
            cmbEvent.Items.AddRange(new object[] { "Романтичний", "Весільний", "Весняний" });
            cmbEvent.Location = new Point(178, 17);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(125, 28);
            cmbEvent.TabIndex = 4;
            cmbEvent.Text = "Романтичний";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(639, 16);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(131, 29);
            btnClear.TabIndex = 8;
            btnClear.Text = "Очистити копії";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // picBouquet
            // 
            picBouquet.Location = new Point(20, 125);
            picBouquet.Name = "picBouquet";
            picBouquet.Size = new Size(250, 250);
            picBouquet.SizeMode = PictureBoxSizeMode.Zoom;
            picBouquet.TabIndex = 6;
            picBouquet.TabStop = false;
            // 
            // txtCopy
            // 
            txtCopy.Location = new Point(300, 307);
            txtCopy.Multiline = true;
            txtCopy.Name = "txtCopy";
            txtCopy.ReadOnly = true;
            txtCopy.Size = new Size(480, 130);
            txtCopy.TabIndex = 5;
            // 
            // lstCopies
            // 
            lstCopies.FormattingEnabled = true;
            lstCopies.Location = new Point(300, 105);
            lstCopies.Name = "lstCopies";
            lstCopies.Size = new Size(480, 164);
            lstCopies.TabIndex = 4;
            lstCopies.SelectedIndexChanged += lstCopies_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 385);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 10;
            label3.Text = "Оригінал";
            // 
            // txtOriginal
            // 
            txtOriginal.Location = new Point(20, 407);
            txtOriginal.Multiline = true;
            txtOriginal.Name = "txtOriginal";
            txtOriginal.ReadOnly = true;
            txtOriginal.ScrollBars = ScrollBars.Vertical;
            txtOriginal.Size = new Size(250, 130);
            txtOriginal.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(300, 285);
            label4.Name = "label4";
            label4.Size = new Size(111, 20);
            label4.TabIndex = 12;
            label4.Text = "Вибрана копія";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(300, 80);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(64, 20);
            lblCount.TabIndex = 13;
            lblCount.Text = "Копій: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(lblCount);
            Controls.Add(label4);
            Controls.Add(txtOriginal);
            Controls.Add(label3);
            Controls.Add(picBouquet);
            Controls.Add(txtCopy);
            Controls.Add(lstCopies);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCopies).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBouquet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnClone;
        private Button btnBuild;
        private ComboBox cmbEvent;
        private PictureBox picBouquet;
        private TextBox txtCopy;
        private ListBox lstCopies;
        private Label label2;
        private Button btnClear;
        private NumericUpDown numCopies;
        private Label label3;
        private TextBox txtOriginal;
        private Label label4;
        private Label lblCount;
    }
}
