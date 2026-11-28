namespace Air_Traffic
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
            groupBox1 = new GroupBox();
            Disconnect = new Button();
            Connect = new Button();
            label3 = new Label();
            Port = new TextBox();
            IP_Address = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            Elevator_Pitch = new TrackBar();
            label5 = new Label();
            label4 = new Label();
            Throttle = new TrackBar();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            groupBox5 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Elevator_Pitch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Throttle).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Disconnect);
            groupBox1.Controls.Add(Connect);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(Port);
            groupBox1.Controls.Add(IP_Address);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(13, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(222, 198);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Connection";
            // 
            // Disconnect
            // 
            Disconnect.Location = new Point(126, 144);
            Disconnect.Name = "Disconnect";
            Disconnect.Size = new Size(75, 23);
            Disconnect.TabIndex = 11;
            Disconnect.Text = "Disconnect";
            Disconnect.UseVisualStyleBackColor = true;
            // 
            // Connect
            // 
            Connect.Location = new Point(33, 144);
            Connect.Name = "Connect";
            Connect.Size = new Size(75, 23);
            Connect.TabIndex = 10;
            Connect.Text = "Connect";
            Connect.UseVisualStyleBackColor = true;
            Connect.Click += Connect_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 112);
            label3.Name = "label3";
            label3.Size = new Size(98, 15);
            label3.TabIndex = 6;
            label3.Text = "Connetion Status";
            // 
            // Port
            // 
            Port.Location = new Point(101, 67);
            Port.Name = "Port";
            Port.Size = new Size(100, 23);
            Port.TabIndex = 9;
            // 
            // IP_Address
            // 
            IP_Address.Location = new Point(101, 31);
            IP_Address.Name = "IP_Address";
            IP_Address.Size = new Size(100, 23);
            IP_Address.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 67);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 8;
            label2.Text = "Port";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 31);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 5;
            label1.Text = "IP Address";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(Elevator_Pitch);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(Throttle);
            groupBox2.Location = new Point(13, 216);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(245, 326);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Contorl Panels";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(177, 152);
            label7.Name = "label7";
            label7.Size = new Size(13, 15);
            label7.TabIndex = 9;
            label7.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 143);
            label6.Name = "label6";
            label6.Size = new Size(13, 15);
            label6.TabIndex = 8;
            label6.Text = "0";
            // 
            // Elevator_Pitch
            // 
            Elevator_Pitch.Location = new Point(126, 64);
            Elevator_Pitch.Maximum = 5;
            Elevator_Pitch.Minimum = -5;
            Elevator_Pitch.Name = "Elevator_Pitch";
            Elevator_Pitch.Orientation = Orientation.Vertical;
            Elevator_Pitch.Size = new Size(45, 223);
            Elevator_Pitch.TabIndex = 7;
            Elevator_Pitch.TickStyle = TickStyle.Both;
            Elevator_Pitch.Scroll += Throttle_Scroll;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(125, 28);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 6;
            label5.Text = "Elevator Pitch";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 28);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 4;
            label4.Text = "Throttle";
            // 
            // Throttle
            // 
            Throttle.Location = new Point(50, 64);
            Throttle.Maximum = 100;
            Throttle.Name = "Throttle";
            Throttle.Orientation = Orientation.Vertical;
            Throttle.Size = new Size(45, 223);
            Throttle.TabIndex = 4;
            Throttle.TickFrequency = 10;
            Throttle.TickStyle = TickStyle.Both;
            Throttle.Scroll += Throttle_Scroll;
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(299, 26);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(311, 113);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "groupBox3";
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(648, 43);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(331, 96);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Warings";
            // 
            // groupBox5
            // 
            groupBox5.Location = new Point(285, 216);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(680, 326);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "groupBox5";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1011, 563);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "23104223";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Elevator_Pitch).EndInit();
            ((System.ComponentModel.ISupportInitialize)Throttle).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button Disconnect;
        private Button Connect;
        private Label label3;
        private TextBox Port;
        private TextBox IP_Address;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private TrackBar Throttle;
        private Label label5;
        private Label label4;
        private TrackBar Elevator_Pitch;
        private Label label7;
        private Label label6;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
    }
}
