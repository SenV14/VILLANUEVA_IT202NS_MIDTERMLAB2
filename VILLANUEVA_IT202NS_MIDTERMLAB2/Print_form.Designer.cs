namespace VILLANUEVA_IT202NS_MIDTERMLAB2
{
    partial class Print_form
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
            this.printdisplaylistbox = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // printdisplaylistbox
            // 
            this.printdisplaylistbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.printdisplaylistbox.FormattingEnabled = true;
            this.printdisplaylistbox.Location = new System.Drawing.Point(210, 15);
            this.printdisplaylistbox.Margin = new System.Windows.Forms.Padding(4);
            this.printdisplaylistbox.Name = "printdisplaylistbox";
            this.printdisplaylistbox.Size = new System.Drawing.Size(380, 457);
            this.printdisplaylistbox.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(244, -22);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(312, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "4JEE ORDERING APPLICATION";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Print_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.printdisplaylistbox);
            this.Controls.Add(this.label1);
            this.Name = "Print_form";
            this.Text = "Print_form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.ListBox printdisplaylistbox;
        private System.Windows.Forms.Label label1;
    }
}