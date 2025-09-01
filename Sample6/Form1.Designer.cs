namespace Sample6
{
    partial class Form1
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
            this.writeLicenseButton = new System.Windows.Forms.Button();
            this.openSecureDongleButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.HIDTextBox = new System.Windows.Forms.TextBox();
            this.statusTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // writeLicenseButton
            // 
            this.writeLicenseButton.Enabled = false;
            this.writeLicenseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.writeLicenseButton.Location = new System.Drawing.Point(300, 189);
            this.writeLicenseButton.Name = "writeLicenseButton";
            this.writeLicenseButton.Size = new System.Drawing.Size(155, 28);
            this.writeLicenseButton.TabIndex = 8;
            this.writeLicenseButton.Text = "Write License";
            this.writeLicenseButton.UseVisualStyleBackColor = true;
            this.writeLicenseButton.Click += new System.EventHandler(this.buttonWriteLicense_Click);
            // 
            // openSecureDongleButton
            // 
            this.openSecureDongleButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.openSecureDongleButton.Location = new System.Drawing.Point(82, 189);
            this.openSecureDongleButton.Name = "openSecureDongleButton";
            this.openSecureDongleButton.Size = new System.Drawing.Size(166, 28);
            this.openSecureDongleButton.TabIndex = 7;
            this.openSecureDongleButton.Text = "Open USB";
            this.openSecureDongleButton.UseVisualStyleBackColor = true;
            this.openSecureDongleButton.Click += new System.EventHandler(this.buttonOpenSecureDongle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(51, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 20);
            this.label1.TabIndex = 51;
            this.label1.Text = "HID: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(51, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 20);
            this.label2.TabIndex = 52;
            this.label2.Text = "Status: ";
            // 
            // HIDTextBox
            // 
            this.HIDTextBox.Location = new System.Drawing.Point(140, 86);
            this.HIDTextBox.Name = "HIDTextBox";
            this.HIDTextBox.Size = new System.Drawing.Size(286, 20);
            this.HIDTextBox.TabIndex = 53;
            // 
            // statusTextBox
            // 
            this.statusTextBox.Location = new System.Drawing.Point(140, 125);
            this.statusTextBox.Name = "statusTextBox";
            this.statusTextBox.Size = new System.Drawing.Size(286, 20);
            this.statusTextBox.TabIndex = 54;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(136, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(294, 20);
            this.label3.TabIndex = 55;
            this.label3.Text = "WRITE USB LICENSE FOR R-LINK";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Italic);
            this.label4.Location = new System.Drawing.Point(305, 232);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(233, 17);
            this.label4.TabIndex = 56;
            this.label4.Text = "Email: dipesteam@mylangroup.com";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 258);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.writeLicenseButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.openSecureDongleButton);
            this.Controls.Add(this.statusTextBox);
            this.Controls.Add(this.HIDTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Sample 6  - User Data Zone (UDZ)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button writeLicenseButton;
        private System.Windows.Forms.Button openSecureDongleButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox HIDTextBox;
        private System.Windows.Forms.TextBox statusTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

