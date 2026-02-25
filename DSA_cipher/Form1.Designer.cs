namespace DSA_cipher
{
    partial class Form1
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxPrvocisloQ = new System.Windows.Forms.TextBox();
            this.textBoxPrvocisloP = new System.Windows.Forms.TextBox();
            this.Random_button = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.Check_button = new System.Windows.Forms.Button();
            this.ChooseKey_button = new System.Windows.Forms.Button();
            this.ExportKeys_button = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Change_button = new System.Windows.Forms.Button();
            this.Sign_button = new System.Windows.Forms.Button();
            this.CheckSign_button = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.FileName_label = new System.Windows.Forms.Label();
            this.Size_label = new System.Windows.Forms.Label();
            this.DateCreation_label = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.TypeOfFile_label = new System.Windows.Forms.Label();
            this.CheckSign_textBox = new System.Windows.Forms.TextBox();
            this.Sign_textBox = new System.Windows.Forms.TextBox();
            this.FileNameText_label = new System.Windows.Forms.Label();
            this.SizeLabelText_label = new System.Windows.Forms.Label();
            this.FileCreationText_label = new System.Windows.Forms.Label();
            this.TypeText_label = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxPrvocisloQ
            // 
            this.textBoxPrvocisloQ.Location = new System.Drawing.Point(34, 55);
            this.textBoxPrvocisloQ.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxPrvocisloQ.Name = "textBoxPrvocisloQ";
            this.textBoxPrvocisloQ.Size = new System.Drawing.Size(221, 20);
            this.textBoxPrvocisloQ.TabIndex = 0;
            // 
            // textBoxPrvocisloP
            // 
            this.textBoxPrvocisloP.Location = new System.Drawing.Point(34, 21);
            this.textBoxPrvocisloP.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxPrvocisloP.Name = "textBoxPrvocisloP";
            this.textBoxPrvocisloP.Size = new System.Drawing.Size(221, 20);
            this.textBoxPrvocisloP.TabIndex = 1;
            // 
            // Random_button
            // 
            this.Random_button.Location = new System.Drawing.Point(271, 19);
            this.Random_button.Name = "Random_button";
            this.Random_button.Size = new System.Drawing.Size(84, 23);
            this.Random_button.TabIndex = 2;
            this.Random_button.Text = "Random";
            this.Random_button.UseVisualStyleBackColor = true;
            this.Random_button.Click += new System.EventHandler(this.Random_button_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(464, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(53, 26);
            this.button1.TabIndex = 3;
            this.button1.Text = "Info";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Check_button
            // 
            this.Check_button.Location = new System.Drawing.Point(271, 55);
            this.Check_button.Name = "Check_button";
            this.Check_button.Size = new System.Drawing.Size(84, 23);
            this.Check_button.TabIndex = 4;
            this.Check_button.Text = "Check primary";
            this.Check_button.UseVisualStyleBackColor = true;
            this.Check_button.Click += new System.EventHandler(this.Check_button_Click);
            // 
            // ChooseKey_button
            // 
            this.ChooseKey_button.Location = new System.Drawing.Point(361, 55);
            this.ChooseKey_button.Name = "ChooseKey_button";
            this.ChooseKey_button.Size = new System.Drawing.Size(88, 23);
            this.ChooseKey_button.TabIndex = 7;
            this.ChooseKey_button.Text = "Choose key";
            this.ChooseKey_button.UseVisualStyleBackColor = true;
            this.ChooseKey_button.Click += new System.EventHandler(this.ChooseKey_button_Click);
            // 
            // ExportKeys_button
            // 
            this.ExportKeys_button.Location = new System.Drawing.Point(302, 84);
            this.ExportKeys_button.Name = "ExportKeys_button";
            this.ExportKeys_button.Size = new System.Drawing.Size(100, 23);
            this.ExportKeys_button.TabIndex = 8;
            this.ExportKeys_button.Text = "Export keys";
            this.ExportKeys_button.UseVisualStyleBackColor = true;
            this.ExportKeys_button.Click += new System.EventHandler(this.ExportKeys_button_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "P:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Q:";
            // 
            // Change_button
            // 
            this.Change_button.Location = new System.Drawing.Point(361, 19);
            this.Change_button.Name = "Change_button";
            this.Change_button.Size = new System.Drawing.Size(88, 23);
            this.Change_button.TabIndex = 11;
            this.Change_button.Text = "Reset";
            this.Change_button.UseVisualStyleBackColor = true;
            this.Change_button.Click += new System.EventHandler(this.Change_button_Click);
            // 
            // Sign_button
            // 
            this.Sign_button.Location = new System.Drawing.Point(449, 259);
            this.Sign_button.Name = "Sign_button";
            this.Sign_button.Size = new System.Drawing.Size(75, 24);
            this.Sign_button.TabIndex = 12;
            this.Sign_button.Text = "Sign";
            this.Sign_button.UseVisualStyleBackColor = true;
            this.Sign_button.Click += new System.EventHandler(this.Sign_button_Click);
            // 
            // CheckSign_button
            // 
            this.CheckSign_button.Location = new System.Drawing.Point(449, 223);
            this.CheckSign_button.Name = "CheckSign_button";
            this.CheckSign_button.Size = new System.Drawing.Size(75, 23);
            this.CheckSign_button.TabIndex = 13;
            this.CheckSign_button.Text = "Check Sign";
            this.CheckSign_button.UseVisualStyleBackColor = true;
            this.CheckSign_button.Click += new System.EventHandler(this.CheckSign_button_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TypeText_label);
            this.groupBox1.Controls.Add(this.FileCreationText_label);
            this.groupBox1.Controls.Add(this.SizeLabelText_label);
            this.groupBox1.Controls.Add(this.FileNameText_label);
            this.groupBox1.Controls.Add(this.TypeOfFile_label);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.DateCreation_label);
            this.groupBox1.Controls.Add(this.Size_label);
            this.groupBox1.Controls.Add(this.FileName_label);
            this.groupBox1.Location = new System.Drawing.Point(15, 84);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(221, 130);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "File info";
            // 
            // FileName_label
            // 
            this.FileName_label.AutoSize = true;
            this.FileName_label.Location = new System.Drawing.Point(16, 26);
            this.FileName_label.Name = "FileName_label";
            this.FileName_label.Size = new System.Drawing.Size(55, 13);
            this.FileName_label.TabIndex = 15;
            this.FileName_label.Text = "File name:";
            // 
            // Size_label
            // 
            this.Size_label.AutoSize = true;
            this.Size_label.Location = new System.Drawing.Point(16, 52);
            this.Size_label.Name = "Size_label";
            this.Size_label.Size = new System.Drawing.Size(30, 13);
            this.Size_label.TabIndex = 16;
            this.Size_label.Text = "Size:";
            // 
            // DateCreation_label
            // 
            this.DateCreation_label.AutoSize = true;
            this.DateCreation_label.Location = new System.Drawing.Point(16, 77);
            this.DateCreation_label.Name = "DateCreation_label";
            this.DateCreation_label.Size = new System.Drawing.Size(91, 13);
            this.DateCreation_label.TabIndex = 17;
            this.DateCreation_label.Text = "File creation date:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 103);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "label6";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // TypeOfFile_label
            // 
            this.TypeOfFile_label.AutoSize = true;
            this.TypeOfFile_label.Location = new System.Drawing.Point(16, 103);
            this.TypeOfFile_label.Name = "TypeOfFile_label";
            this.TypeOfFile_label.Size = new System.Drawing.Size(34, 13);
            this.TypeOfFile_label.TabIndex = 18;
            this.TypeOfFile_label.Text = "Type:";
            this.TypeOfFile_label.Click += new System.EventHandler(this.label6_Click);
            // 
            // CheckSign_textBox
            // 
            this.CheckSign_textBox.Location = new System.Drawing.Point(15, 226);
            this.CheckSign_textBox.Name = "CheckSign_textBox";
            this.CheckSign_textBox.Size = new System.Drawing.Size(428, 20);
            this.CheckSign_textBox.TabIndex = 15;
            // 
            // Sign_textBox
            // 
            this.Sign_textBox.Location = new System.Drawing.Point(15, 259);
            this.Sign_textBox.Name = "Sign_textBox";
            this.Sign_textBox.Size = new System.Drawing.Size(428, 20);
            this.Sign_textBox.TabIndex = 16;
            // 
            // FileNameText_label
            // 
            this.FileNameText_label.AutoSize = true;
            this.FileNameText_label.Location = new System.Drawing.Point(69, 26);
            this.FileNameText_label.Name = "FileNameText_label";
            this.FileNameText_label.Size = new System.Drawing.Size(55, 13);
            this.FileNameText_label.TabIndex = 17;
            this.FileNameText_label.Text = "some_text";
            // 
            // SizeLabelText_label
            // 
            this.SizeLabelText_label.AutoSize = true;
            this.SizeLabelText_label.Location = new System.Drawing.Point(44, 52);
            this.SizeLabelText_label.Name = "SizeLabelText_label";
            this.SizeLabelText_label.Size = new System.Drawing.Size(55, 13);
            this.SizeLabelText_label.TabIndex = 19;
            this.SizeLabelText_label.Text = "some_text";
            // 
            // FileCreationText_label
            // 
            this.FileCreationText_label.AutoSize = true;
            this.FileCreationText_label.Location = new System.Drawing.Point(105, 77);
            this.FileCreationText_label.Name = "FileCreationText_label";
            this.FileCreationText_label.Size = new System.Drawing.Size(55, 13);
            this.FileCreationText_label.TabIndex = 20;
            this.FileCreationText_label.Text = "some_text";
            // 
            // TypeText_label
            // 
            this.TypeText_label.AutoSize = true;
            this.TypeText_label.Location = new System.Drawing.Point(48, 103);
            this.TypeText_label.Name = "TypeText_label";
            this.TypeText_label.Size = new System.Drawing.Size(55, 13);
            this.TypeText_label.TabIndex = 21;
            this.TypeText_label.Text = "some_text";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 295);
            this.Controls.Add(this.Sign_textBox);
            this.Controls.Add(this.CheckSign_textBox);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CheckSign_button);
            this.Controls.Add(this.Sign_button);
            this.Controls.Add(this.Change_button);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ExportKeys_button);
            this.Controls.Add(this.ChooseKey_button);
            this.Controls.Add(this.Check_button);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Random_button);
            this.Controls.Add(this.textBoxPrvocisloP);
            this.Controls.Add(this.textBoxPrvocisloQ);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "DSA";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPrvocisloQ;
        private System.Windows.Forms.TextBox textBoxPrvocisloP;
        private System.Windows.Forms.Button Random_button;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button Check_button;
        private System.Windows.Forms.Button ChooseKey_button;
        private System.Windows.Forms.Button ExportKeys_button;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Change_button;
        private System.Windows.Forms.Button Sign_button;
        private System.Windows.Forms.Button CheckSign_button;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label DateCreation_label;
        private System.Windows.Forms.Label Size_label;
        private System.Windows.Forms.Label FileName_label;
        private System.Windows.Forms.Label TypeOfFile_label;
        private System.Windows.Forms.TextBox CheckSign_textBox;
        private System.Windows.Forms.TextBox Sign_textBox;
        private System.Windows.Forms.Label TypeText_label;
        private System.Windows.Forms.Label FileCreationText_label;
        private System.Windows.Forms.Label SizeLabelText_label;
        private System.Windows.Forms.Label FileNameText_label;
    }
}

