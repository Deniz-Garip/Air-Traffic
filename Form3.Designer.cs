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
            Close_Guide1 = new Button();
            picture = new PictureBox();
            picture2 = new PictureBox();
            groupBox6 = new GroupBox();
            Value_Pitch = new Label();
            Value_Throttle = new Label();
            Exam_Elevator_Pitch = new TrackBar();
            Elevator_Pitch = new Label();
            Throttle = new Label();
            Exam_Throttle = new TrackBar();
            lbl_text = new Label();
            Next_page1 = new Button();
            ((System.ComponentModel.ISupportInitialize)picture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picture2).BeginInit();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Exam_Elevator_Pitch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Exam_Throttle).BeginInit();
            SuspendLayout();
            // 
            // Close_Guide1
            // 
            Close_Guide1.Location = new Point(880, 12);
            Close_Guide1.Name = "Close_Guide1";
            Close_Guide1.Size = new Size(105, 23);
            Close_Guide1.TabIndex = 18;
            Close_Guide1.Text = "Close the Guide";
            Close_Guide1.UseVisualStyleBackColor = true;
            Close_Guide1.Click += Close_the_Guide1_Click;
            // 
            // picture
            // 
            picture.Image = (Image)resources.GetObject("picture.Image");
            picture.Location = new Point(12, 27);
            picture.Name = "picture";
            picture.Size = new Size(853, 256);
            picture.TabIndex = 20;
            picture.TabStop = false;
            // 
            // picture2
            // 
            picture2.Image = (Image)resources.GetObject("picture2.Image");
            picture2.Location = new Point(805, 433);
            picture2.Name = "picture2";
            picture2.Size = new Size(180, 82);
            picture2.SizeMode = PictureBoxSizeMode.AutoSize;
            picture2.TabIndex = 19;
            picture2.TabStop = false;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(Value_Pitch);
            groupBox6.Controls.Add(Value_Throttle);
            groupBox6.Controls.Add(Exam_Elevator_Pitch);
            groupBox6.Controls.Add(Elevator_Pitch);
            groupBox6.Controls.Add(Throttle);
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
            // Exam_Elevator_Pitch
            // 
            Exam_Elevator_Pitch.Location = new Point(126, 64);
            Exam_Elevator_Pitch.Maximum = 5;
            Exam_Elevator_Pitch.Minimum = -5;
            Exam_Elevator_Pitch.Name = "Exam_Elevator_Pitch";
            Exam_Elevator_Pitch.Orientation = Orientation.Vertical;
            Exam_Elevator_Pitch.Size = new Size(45, 223);
            Exam_Elevator_Pitch.TabIndex = 7;
            Exam_Elevator_Pitch.TickStyle = TickStyle.Both;
            // 
            // Elevator_Pitch
            // 
            Elevator_Pitch.AutoSize = true;
            Elevator_Pitch.Location = new Point(126, 28);
            Elevator_Pitch.Name = "Elevator_Pitch";
            Elevator_Pitch.Size = new Size(79, 15);
            Elevator_Pitch.TabIndex = 6;
            Elevator_Pitch.Text = "Elevator Pitch";
            // 
            // Throttle
            // 
            Throttle.AutoSize = true;
            Throttle.Location = new Point(34, 28);
            Throttle.Name = "Throttle";
            Throttle.Size = new Size(49, 15);
            Throttle.TabIndex = 4;
            Throttle.Text = "Throttle";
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
            // lbl_text
            // 
            lbl_text.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_text.AutoSize = true;
            lbl_text.Location = new Point(306, 328);
            lbl_text.Name = "lbl_text";
            lbl_text.Size = new Size(599, 60);
            lbl_text.TabIndex = 16;
            lbl_text.Text = resources.GetString("lbl_text.Text");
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
            Controls.Add(picture2);
            Controls.Add(Close_Guide1);
            Controls.Add(Next_page1);
            Controls.Add(picture);
            Controls.Add(lbl_text);
            Controls.Add(groupBox6);
            Name = "Form3";
            Text = "23104223";
            ((System.ComponentModel.ISupportInitialize)picture).EndInit();
            ((System.ComponentModel.ISupportInitialize)picture2).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Exam_Elevator_Pitch).EndInit();
            ((System.ComponentModel.ISupportInitialize)Exam_Throttle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Close_Guide1;
        private PictureBox picture;
        private PictureBox picture2;
        private GroupBox groupBox6;
        private Label Value_Pitch;
        private Label Value_Throttle;
        private TrackBar Exam_Elevator_Pitch;
        private Label Elevator_Pitch;
        private Label Throttle;
        private TrackBar Exam_Throttle;
        private Label lbl_text;
        private Button Next_page1;
    }
}