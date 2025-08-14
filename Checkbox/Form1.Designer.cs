namespace Checkbox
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHobbies = new System.Windows.Forms.Label();
            this.chkReading = new System.Windows.Forms.CheckBox();
            this.chkBrowsing = new System.Windows.Forms.CheckBox();
            this.chkGardening = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(305, 52);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(169, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Name";
            // 
            // lblHobbies
            // 
            this.lblHobbies.AutoSize = true;
            this.lblHobbies.Location = new System.Drawing.Point(198, 117);
            this.lblHobbies.Name = "lblHobbies";
            this.lblHobbies.Size = new System.Drawing.Size(136, 16);
            this.lblHobbies.TabIndex = 4;
            this.lblHobbies.Text = "Select your Hobbies?";
            // 
            // chkReading
            // 
            this.chkReading.AutoSize = true;
            this.chkReading.Location = new System.Drawing.Point(213, 168);
            this.chkReading.Name = "chkReading";
            this.chkReading.Size = new System.Drawing.Size(81, 20);
            this.chkReading.TabIndex = 5;
            this.chkReading.Text = "Reading";
            this.chkReading.UseVisualStyleBackColor = true;
            this.chkReading.CheckedChanged += new System.EventHandler(this.chkReading_CheckedChanged);
            // 
            // chkBrowsing
            // 
            this.chkBrowsing.AutoSize = true;
            this.chkBrowsing.Location = new System.Drawing.Point(213, 227);
            this.chkBrowsing.Name = "chkBrowsing";
            this.chkBrowsing.Size = new System.Drawing.Size(84, 20);
            this.chkBrowsing.TabIndex = 6;
            this.chkBrowsing.Text = "Browsing";
            this.chkBrowsing.UseVisualStyleBackColor = true;
            this.chkBrowsing.CheckedChanged += new System.EventHandler(this.chkBrowsing_CheckedChanged);
            // 
            // chkGardening
            // 
            this.chkGardening.AutoSize = true;
            this.chkGardening.Location = new System.Drawing.Point(210, 302);
            this.chkGardening.Name = "chkGardening";
            this.chkGardening.Size = new System.Drawing.Size(92, 20);
            this.chkGardening.TabIndex = 7;
            this.chkGardening.Text = "Gardening";
            this.chkGardening.UseVisualStyleBackColor = true;
            this.chkGardening.CheckedChanged += new System.EventHandler(this.chkGardening_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chkGardening);
            this.Controls.Add(this.chkBrowsing);
            this.Controls.Add(this.chkReading);
            this.Controls.Add(this.lblHobbies);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblHobbies;
        private System.Windows.Forms.CheckBox chkReading;
        private System.Windows.Forms.CheckBox chkBrowsing;
        private System.Windows.Forms.CheckBox chkGardening;
    }
}

