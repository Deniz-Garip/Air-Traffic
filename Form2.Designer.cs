namespace Air_Traffic
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            groupBox1 = new GroupBox();
            lblExplain = new Label();
            Next_page = new Button();
            Close_guide = new Button();
            Picture2 = new PictureBox();
            Picture1 = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Picture2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Picture1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblExplain);
            groupBox1.Controls.Add(Next_page);
            groupBox1.Controls.Add(Close_guide);
            groupBox1.Controls.Add(Picture2);
            groupBox1.Controls.Add(Picture1);
            groupBox1.Location = new Point(1, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(819, 435);
            groupBox1.TabIndex = 22;
            groupBox1.TabStop = false;
            groupBox1.Text = "Guide:1";
            // 
            // lblExplain
            // 
            lblExplain.AutoSize = true;
            lblExplain.Location = new Point(255, 169);
            lblExplain.Name = "lblExplain";
            lblExplain.Size = new Size(490, 75);
            lblExplain.TabIndex = 24;
            lblExplain.Text = resources.GetString("lblExplain.Text");
            // 
            // Next_page
            // 
            Next_page.Location = new Point(690, 382);
            Next_page.Name = "Next_page";
            Next_page.Size = new Size(75, 23);
            Next_page.TabIndex = 23;
            Next_page.Text = "Next page";
            Next_page.UseVisualStyleBackColor = true;
            Next_page.Click += Next_page_Click;
            // 
            // Close_guide
            // 
            Close_guide.Location = new Point(668, 17);
            Close_guide.Name = "Close_guide";
            Close_guide.Size = new Size(118, 23);
            Close_guide.TabIndex = 22;
            Close_guide.Text = "Close Guide";
            Close_guide.UseVisualStyleBackColor = true;
            Close_guide.Click += Close_guide_Click;
            // 
            // Picture2
            // 
            Picture2.Image = (Image)resources.GetObject("Picture2.Image");
            Picture2.Location = new Point(6, 117);
            Picture2.Name = "Picture2";
            Picture2.Size = new Size(222, 198);
            Picture2.TabIndex = 1;
            Picture2.TabStop = false;
            // 
            // Picture1
            // 
            Picture1.Image = (Image)resources.GetObject("Picture1.Image");
            Picture1.Location = new Point(6, 22);
            Picture1.Name = "Picture1";
            Picture1.Size = new Size(553, 89);
            Picture1.TabIndex = 0;
            Picture1.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(817, 450);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "23104223";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Picture2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Picture1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private PictureBox Picture1;
        private PictureBox Picture2;
        private Button Next_page;
        private Button Close_guide;
        private Label lblExplain;
    }
}