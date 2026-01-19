namespace IdealWeight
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
            label1 = new Label();
            numericUpDownAge = new NumericUpDown();
            label2 = new Label();
            comboBoxGender = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            numericUpDownHeight = new NumericUpDown();
            numericUpDownWeight = new NumericUpDown();
            textBoxBMI = new TextBox();
            comboBoxPAL = new ComboBox();
            ButtonStart = new Button();
            textBoxResult = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeight).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 26);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 0;
            label1.Text = "Age";
            // 
            // numericUpDownAge
            // 
            numericUpDownAge.Location = new Point(32, 47);
            numericUpDownAge.Maximum = new decimal(new int[] { 150, 0, 0, 0 });
            numericUpDownAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownAge.Name = "numericUpDownAge";
            numericUpDownAge.Size = new Size(196, 23);
            numericUpDownAge.TabIndex = 1;
            numericUpDownAge.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 83);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 2;
            label2.Text = "Gender";
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(32, 101);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(199, 23);
            comboBoxGender.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 139);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 4;
            label3.Text = "Height";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 195);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 5;
            label4.Text = "Weight";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 256);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 6;
            label5.Text = "BMI";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 316);
            label6.Name = "label6";
            label6.Size = new Size(117, 15);
            label6.TabIndex = 7;
            label6.Text = "PhysicalActivityLevel";
            // 
            // numericUpDownHeight
            // 
            numericUpDownHeight.Location = new Point(32, 157);
            numericUpDownHeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numericUpDownHeight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownHeight.Name = "numericUpDownHeight";
            numericUpDownHeight.Size = new Size(193, 23);
            numericUpDownHeight.TabIndex = 8;
            numericUpDownHeight.Value = new decimal(new int[] { 175, 0, 0, 0 });
            // 
            // numericUpDownWeight
            // 
            numericUpDownWeight.Location = new Point(32, 213);
            numericUpDownWeight.Name = "numericUpDownWeight";
            numericUpDownWeight.Size = new Size(190, 23);
            numericUpDownWeight.TabIndex = 9;
            numericUpDownWeight.Value = new decimal(new int[] { 74, 0, 0, 0 });
            // 
            // textBoxBMI
            // 
            textBoxBMI.Location = new Point(32, 274);
            textBoxBMI.Name = "textBoxBMI";
            textBoxBMI.ReadOnly = true;
            textBoxBMI.Size = new Size(188, 23);
            textBoxBMI.TabIndex = 10;
            // 
            // comboBoxPAL
            // 
            comboBoxPAL.FormattingEnabled = true;
            comboBoxPAL.Items.AddRange(new object[] { "1", "2", "3", "4" });
            comboBoxPAL.Location = new Point(32, 333);
            comboBoxPAL.Name = "comboBoxPAL";
            comboBoxPAL.Size = new Size(190, 23);
            comboBoxPAL.TabIndex = 11;
            // 
            // ButtonStart
            // 
            ButtonStart.Location = new Point(32, 374);
            ButtonStart.Name = "ButtonStart";
            ButtonStart.Size = new Size(196, 31);
            ButtonStart.TabIndex = 12;
            ButtonStart.Text = "Start";
            ButtonStart.UseVisualStyleBackColor = true;
            ButtonStart.Click += ButtonStart_Click;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(32, 423);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(183, 23);
            textBoxResult.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(253, 526);
            Controls.Add(textBoxResult);
            Controls.Add(ButtonStart);
            Controls.Add(comboBoxPAL);
            Controls.Add(textBoxBMI);
            Controls.Add(numericUpDownWeight);
            Controls.Add(numericUpDownHeight);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(comboBoxGender);
            Controls.Add(label2);
            Controls.Add(numericUpDownAge);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IdealWeight";
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numericUpDownAge;
        private Label label2;
        private ComboBox comboBoxGender;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private NumericUpDown numericUpDownHeight;
        private NumericUpDown numericUpDownWeight;
        private TextBox textBoxBMI;
        private ComboBox comboBoxPAL;
        private Button ButtonStart;
        private TextBox textBoxResult;
    }
}
