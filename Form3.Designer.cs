namespace Air_Traffic
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            Close_the_Guide1 = new Button();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            groupBox6 = new GroupBox();
            Value_Pitch = new Label();
            Value_Throttle = new Label();
            Exam_Elecator_Pitch = new TrackBar();
            label6 = new Label();
            label8 = new Label();
            Exam_Throttle = new TrackBar();
            label2 = new Label();
            Next_page1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Exam_Elecator_Pitch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Exam_Throttle).BeginInit();
            SuspendLayout();
            // 
            // Close_the_Guide1
            // 
            Close_the_Guide1.Location = new Point(880, 12);
            Close_the_Guide1.Name = "Close_the_Guide1";
            Close_the_Guide1.Size = new Size(105, 23);
            Close_the_Guide1.TabIndex = 18;
            Close_the_Guide1.Text = "Close the Guide";
            Close_the_Guide1.UseVisualStyleBackColor = true;
            Close_the_Guide1.Click += Close_the_Guide1_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(12, 60);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(853, 228);
            pictureBox4.TabIndex = 20;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(805, 433);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(180, 82);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 19;
            pictureBox3.TabStop = false;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(Value_Pitch);
            groupBox6.Controls.Add(Value_Throttle);
            groupBox6.Controls.Add(Exam_Elecator_Pitch);
            groupBox6.Controls.Add(label6);
            groupBox6.Controls.Add(label8);
            groupBox6.Controls.Add(Exam_Throttle);
            groupBox6.Location = new Point(55, 300);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(245, 307);
            groupBox6.TabIndex = 10;
            groupBox6.TabStop = false;
            groupBox6.Text = "Contorl Panels";
            // 
            // Value_Pitch
            // 
            Value_Pitch.AutoSize = true;
            Value_Pitch.Location = new Point(177, 152);
            Value_Pitch.Name = "Value_Pitch";
            Value_Pitch.Size = new Size(13, 15);
            Value_Pitch.TabIndex = 9;
            Value_Pitch.Text = "0";
            // 
            // Value_Throttle
            // 
            Value_Throttle.AutoSize = true;
            Value_Throttle.Location = new Point(6, 143);
            Value_Throttle.Name = "Value_Throttle";
            Value_Throttle.Size = new Size(13, 15);
            Value_Throttle.TabIndex = 8;
            Value_Throttle.Text = "0";
            // 
            // Exam_Elecator_Pitch
            // 
            Exam_Elecator_Pitch.Location = new Point(126, 64);
            Exam_Elecator_Pitch.Maximum = 5;
            Exam_Elecator_Pitch.Minimum = -5;
            Exam_Elecator_Pitch.Name = "Exam_Elecator_Pitch";
            Exam_Elecator_Pitch.Orientation = Orientation.Vertical;
            Exam_Elecator_Pitch.Size = new Size(45, 223);
            Exam_Elecator_Pitch.TabIndex = 7;
            Exam_Elecator_Pitch.TickStyle = TickStyle.Both;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(125, 28);
            label6.Name = "label6";
            label6.Size = new Size(79, 15);
            label6.TabIndex = 6;
            label6.Text = "Elevator Pitch";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(34, 28);
            label8.Name = "label8";
            label8.Size = new Size(49, 15);
            label8.TabIndex = 4;
            label8.Text = "Throttle";
            // 
            // Exam_Throttle
            // 
            Exam_Throttle.Location = new Point(50, 64);
            Exam_Throttle.Maximum = 100;
            Exam_Throttle.Name = "Exam_Throttle";
            Exam_Throttle.Orientation = Orientation.Vertical;
            Exam_Throttle.Size = new Size(45, 223);
            Exam_Throttle.TabIndex = 4;
            Exam_Throttle.TickFrequency = 10;
            Exam_Throttle.TickStyle = TickStyle.Both;
            Exam_Throttle.Scroll += Exam_Throttle_Scroll;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(306, 328);
            label2.Name = "label2";
            label2.Size = new Size(599, 60);
            label2.TabIndex = 16;
            label2.Text = resources.GetString("label2.Text");
            // 
            // Next_page1
            // 
            Next_page1.Location = new Point(880, 564);
            Next_page1.Name = "Next_page1";
            Next_page1.Size = new Size(105, 23);
            Next_page1.TabIndex = 23;
            Next_page1.Text = "Next page";
            Next_page1.UseVisualStyleBackColor = true;
            Next_page1.Click += Next_page1_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1017, 606);
            Controls.Add(pictureBox3);
            Controls.Add(Close_the_Guide1);
            Controls.Add(Next_page1);
            Controls.Add(pictureBox4);
            Controls.Add(label2);
            Controls.Add(groupBox6);
            Name = "Form3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Exam_Elecator_Pitch).EndInit();
            ((System.ComponentModel.ISupportInitialize)Exam_Throttle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Close_the_Guide1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private GroupBox groupBox6;
        private Label Value_Pitch;
        private Label Value_Throttle;
        private TrackBar Exam_Elecator_Pitch;
        private Label label6;
        private Label label8;
        private TrackBar Exam_Throttle;
        private Label label2;
        private Button Next_page1;
    }
}