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
            Connect_Statu = new Label();
            Disconnect = new Button();
            Connect = new Button();
            Connetion_Status = new Label();
            Port = new TextBox();
            IP_Address = new TextBox();
            lblPort = new Label();
            lblIP_Address = new Label();
            groupBox2 = new GroupBox();
            label7 = new Label();
            Throttle_Value = new Label();
            Elevator_Pitch = new TrackBar();
            Elevator_Pitch_Value = new Label();
            label4 = new Label();
            Throttle = new TrackBar();
            groupBox3 = new GroupBox();
            Waring_Code_textBox = new TextBox();
            Elevator_Pitch_textBox = new TextBox();
            Throttle_textBox = new TextBox();
            Vertical_textBox = new TextBox();
            Pitch_textBox = new TextBox();
            Speed_textBox = new TextBox();
            Altitude_textBox = new TextBox();
            lblWarning_Code = new Label();
            lblElecator_Pitch = new Label();
            lblThrottle = new Label();
            lblVetical_Speed = new Label();
            lblPitch = new Label();
            lblSpeed = new Label();
            lblAltitude = new Label();
            groupBox4 = new GroupBox();
            groupBox5 = new GroupBox();
            Data_Tabel = new DataGridView();
            Date = new DataGridViewTextBoxColumn();
            Altitude = new DataGridViewTextBoxColumn();
            Speed = new DataGridViewTextBoxColumn();
            Pitch = new DataGridViewTextBoxColumn();
            Vertical_Speed = new DataGridViewTextBoxColumn();
            tbl_Throttle = new DataGridViewTextBoxColumn();
            tBL_Elevator_Pitch = new DataGridViewTextBoxColumn();
            Warning_Code = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            tableToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            dateToolStripMenuItem1 = new ToolStripMenuItem();
            altitudeToolStripMenuItem1 = new ToolStripMenuItem();
            speedToolStripMenuItem1 = new ToolStripMenuItem();
            pitchToolStripMenuItem1 = new ToolStripMenuItem();
            verticalSpeedToolStripMenuItem1 = new ToolStripMenuItem();
            throttleToolStripMenuItem1 = new ToolStripMenuItem();
            elevatorPitchToolStripMenuItem1 = new ToolStripMenuItem();
            warningCodeToolStripMenuItem1 = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            dateToolStripMenuItem = new ToolStripMenuItem();
            altitudeToolStripMenuItem = new ToolStripMenuItem();
            speedToolStripMenuItem = new ToolStripMenuItem();
            pitchToolStripMenuItem = new ToolStripMenuItem();
            verticalSpeedToolStripMenuItem = new ToolStripMenuItem();
            throttleToolStripMenuItem = new ToolStripMenuItem();
            elevatorPitchToolStripMenuItem = new ToolStripMenuItem();
            warningCodeToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Elevator_Pitch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Throttle).BeginInit();
            groupBox3.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Data_Tabel).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Connect_Statu);
            groupBox1.Controls.Add(Disconnect);
            groupBox1.Controls.Add(Connect);
            groupBox1.Controls.Add(Connetion_Status);
            groupBox1.Controls.Add(Port);
            groupBox1.Controls.Add(IP_Address);
            groupBox1.Controls.Add(lblPort);
            groupBox1.Controls.Add(lblIP_Address);
            groupBox1.Location = new Point(13, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(222, 198);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Connection";
            // 
            // Connect_Statu
            // 
            Connect_Statu.AutoSize = true;
            Connect_Statu.Location = new Point(125, 113);
            Connect_Statu.Name = "Connect_Statu";
            Connect_Statu.Size = new Size(0, 15);
            Connect_Statu.TabIndex = 12;
            // 
            // Disconnect
            // 
            Disconnect.Location = new Point(115, 144);
            Disconnect.Name = "Disconnect";
            Disconnect.Size = new Size(75, 23);
            Disconnect.TabIndex = 11;
            Disconnect.Text = "Disconnect";
            Disconnect.UseVisualStyleBackColor = true;
            Disconnect.Click += Connect_Click;
            // 
            // Connect
            // 
            Connect.Location = new Point(20, 144);
            Connect.Name = "Connect";
            Connect.Size = new Size(75, 23);
            Connect.TabIndex = 10;
            Connect.Text = "Connect";
            Connect.UseVisualStyleBackColor = true;
            Connect.Click += Connect_Click;
            // 
            // Connetion_Status
            // 
            Connetion_Status.AutoSize = true;
            Connetion_Status.Location = new Point(21, 112);
            Connetion_Status.Name = "Connetion_Status";
            Connetion_Status.Size = new Size(98, 15);
            Connetion_Status.TabIndex = 6;
            Connetion_Status.Text = "Connetion Status";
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
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(21, 67);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(29, 15);
            lblPort.TabIndex = 8;
            lblPort.Text = "Port";
            // 
            // lblIP_Address
            // 
            lblIP_Address.AutoSize = true;
            lblIP_Address.Location = new Point(21, 31);
            lblIP_Address.Name = "lblIP_Address";
            lblIP_Address.Size = new Size(62, 15);
            lblIP_Address.TabIndex = 5;
            lblIP_Address.Text = "IP Address";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(Throttle_Value);
            groupBox2.Controls.Add(Elevator_Pitch);
            groupBox2.Controls.Add(Elevator_Pitch_Value);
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
            // Throttle_Value
            // 
            Throttle_Value.AutoSize = true;
            Throttle_Value.Location = new Point(6, 143);
            Throttle_Value.Name = "Throttle_Value";
            Throttle_Value.Size = new Size(13, 15);
            Throttle_Value.TabIndex = 8;
            Throttle_Value.Text = "0";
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
            // Elevator_Pitch_Value
            // 
            Elevator_Pitch_Value.AutoSize = true;
            Elevator_Pitch_Value.Location = new Point(125, 28);
            Elevator_Pitch_Value.Name = "Elevator_Pitch_Value";
            Elevator_Pitch_Value.Size = new Size(79, 15);
            Elevator_Pitch_Value.TabIndex = 6;
            Elevator_Pitch_Value.Text = "Elevator Pitch";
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
            groupBox3.Controls.Add(Waring_Code_textBox);
            groupBox3.Controls.Add(Elevator_Pitch_textBox);
            groupBox3.Controls.Add(Throttle_textBox);
            groupBox3.Controls.Add(Vertical_textBox);
            groupBox3.Controls.Add(Pitch_textBox);
            groupBox3.Controls.Add(Speed_textBox);
            groupBox3.Controls.Add(Altitude_textBox);
            groupBox3.Controls.Add(lblWarning_Code);
            groupBox3.Controls.Add(lblElecator_Pitch);
            groupBox3.Controls.Add(lblThrottle);
            groupBox3.Controls.Add(lblVetical_Speed);
            groupBox3.Controls.Add(lblPitch);
            groupBox3.Controls.Add(lblSpeed);
            groupBox3.Controls.Add(lblAltitude);
            groupBox3.Location = new Point(270, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(293, 226);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Current Telemetry Data";
            // 
            // Waring_Code_textBox
            // 
            Waring_Code_textBox.Location = new Point(102, 194);
            Waring_Code_textBox.Name = "Waring_Code_textBox";
            Waring_Code_textBox.Size = new Size(147, 23);
            Waring_Code_textBox.TabIndex = 18;
            // 
            // Elevator_Pitch_textBox
            // 
            Elevator_Pitch_textBox.Location = new Point(102, 167);
            Elevator_Pitch_textBox.Name = "Elevator_Pitch_textBox";
            Elevator_Pitch_textBox.Size = new Size(147, 23);
            Elevator_Pitch_textBox.TabIndex = 17;
            // 
            // Throttle_textBox
            // 
            Throttle_textBox.Location = new Point(102, 138);
            Throttle_textBox.Name = "Throttle_textBox";
            Throttle_textBox.Size = new Size(147, 23);
            Throttle_textBox.TabIndex = 16;
            // 
            // Vertical_textBox
            // 
            Vertical_textBox.Location = new Point(102, 110);
            Vertical_textBox.Name = "Vertical_textBox";
            Vertical_textBox.Size = new Size(147, 23);
            Vertical_textBox.TabIndex = 15;
            // 
            // Pitch_textBox
            // 
            Pitch_textBox.Location = new Point(102, 81);
            Pitch_textBox.Name = "Pitch_textBox";
            Pitch_textBox.Size = new Size(147, 23);
            Pitch_textBox.TabIndex = 14;
            // 
            // Speed_textBox
            // 
            Speed_textBox.Location = new Point(102, 50);
            Speed_textBox.Name = "Speed_textBox";
            Speed_textBox.Size = new Size(147, 23);
            Speed_textBox.TabIndex = 13;
            // 
            // Altitude_textBox
            // 
            Altitude_textBox.Location = new Point(102, 23);
            Altitude_textBox.Name = "Altitude_textBox";
            Altitude_textBox.Size = new Size(147, 23);
            Altitude_textBox.TabIndex = 12;
            // 
            // lblWarning_Code
            // 
            lblWarning_Code.AutoSize = true;
            lblWarning_Code.Location = new Point(15, 197);
            lblWarning_Code.Name = "lblWarning_Code";
            lblWarning_Code.Size = new Size(86, 15);
            lblWarning_Code.TabIndex = 6;
            lblWarning_Code.Text = "Warning Code:";
            // 
            // lblElecator_Pitch
            // 
            lblElecator_Pitch.AutoSize = true;
            lblElecator_Pitch.Location = new Point(17, 166);
            lblElecator_Pitch.Name = "lblElecator_Pitch";
            lblElecator_Pitch.Size = new Size(82, 15);
            lblElecator_Pitch.TabIndex = 5;
            lblElecator_Pitch.Text = "Elevator Pitch:";
            // 
            // lblThrottle
            // 
            lblThrottle.AutoSize = true;
            lblThrottle.Location = new Point(17, 138);
            lblThrottle.Name = "lblThrottle";
            lblThrottle.Size = new Size(52, 15);
            lblThrottle.TabIndex = 4;
            lblThrottle.Text = "Throttle:";
            // 
            // lblVetical_Speed
            // 
            lblVetical_Speed.AutoSize = true;
            lblVetical_Speed.Location = new Point(17, 110);
            lblVetical_Speed.Name = "lblVetical_Speed";
            lblVetical_Speed.Size = new Size(83, 15);
            lblVetical_Speed.TabIndex = 3;
            lblVetical_Speed.Text = "Vertical Speed:";
            // 
            // lblPitch
            // 
            lblPitch.AutoSize = true;
            lblPitch.Location = new Point(17, 81);
            lblPitch.Name = "lblPitch";
            lblPitch.Size = new Size(37, 15);
            lblPitch.TabIndex = 2;
            lblPitch.Text = "Pitch:";
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(17, 53);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(42, 15);
            lblSpeed.TabIndex = 1;
            lblSpeed.Text = "Speed:";
            // 
            // lblAltitude
            // 
            lblAltitude.AutoSize = true;
            lblAltitude.Location = new Point(17, 25);
            lblAltitude.Name = "lblAltitude";
            lblAltitude.Size = new Size(52, 15);
            lblAltitude.TabIndex = 0;
            lblAltitude.Text = "Altitude:";
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(596, 37);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(403, 201);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Warings";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(Data_Tabel);
            groupBox5.Controls.Add(menuStrip1);
            groupBox5.Location = new Point(264, 244);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(735, 307);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "Telemetry History";
            // 
            // Data_Tabel
            // 
            Data_Tabel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Tabel.Columns.AddRange(new DataGridViewColumn[] { Date, Altitude, Speed, Pitch, Vertical_Speed, tbl_Throttle, tBL_Elevator_Pitch, Warning_Code });
            Data_Tabel.Location = new Point(0, 51);
            Data_Tabel.Name = "Data_Tabel";
            Data_Tabel.Size = new Size(729, 256);
            Data_Tabel.TabIndex = 6;
            // 
            // Date
            // 
            Date.HeaderText = "Date";
            Date.Name = "Date";
            Date.Width = 140;
            // 
            // Altitude
            // 
            Altitude.HeaderText = "Altitude";
            Altitude.Name = "Altitude";
            // 
            // Speed
            // 
            Speed.HeaderText = "Speed";
            Speed.Name = "Speed";
            Speed.Width = 80;
            // 
            // Pitch
            // 
            Pitch.HeaderText = "Pitch";
            Pitch.Name = "Pitch";
            // 
            // Vertical_Speed
            // 
            Vertical_Speed.HeaderText = "Vertical_Speed";
            Vertical_Speed.Name = "Vertical_Speed";
            // 
            // tbl_Throttle
            // 
            tbl_Throttle.HeaderText = "Throttle";
            tbl_Throttle.Name = "tbl_Throttle";
            tbl_Throttle.Width = 55;
            // 
            // tBL_Elevator_Pitch
            // 
            tBL_Elevator_Pitch.HeaderText = "Elevator Pitch";
            tBL_Elevator_Pitch.Name = "tBL_Elevator_Pitch";
            tBL_Elevator_Pitch.Width = 55;
            // 
            // Warning_Code
            // 
            Warning_Code.HeaderText = "Warning Code";
            Warning_Code.Name = "Warning_Code";
            Warning_Code.Width = 55;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tableToolStripMenuItem });
            menuStrip1.Location = new Point(3, 19);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(729, 24);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // tableToolStripMenuItem
            // 
            tableToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addToolStripMenuItem, deleteToolStripMenuItem });
            tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            tableToolStripMenuItem.Size = new Size(47, 20);
            tableToolStripMenuItem.Text = "Table";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dateToolStripMenuItem1, altitudeToolStripMenuItem1, speedToolStripMenuItem1, pitchToolStripMenuItem1, verticalSpeedToolStripMenuItem1, throttleToolStripMenuItem1, elevatorPitchToolStripMenuItem1, warningCodeToolStripMenuItem1 });
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(180, 22);
            addToolStripMenuItem.Text = "Add";
            // 
            // dateToolStripMenuItem1
            // 
            dateToolStripMenuItem1.Name = "dateToolStripMenuItem1";
            dateToolStripMenuItem1.Size = new Size(180, 22);
            dateToolStripMenuItem1.Text = "Date";
            dateToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // altitudeToolStripMenuItem1
            // 
            altitudeToolStripMenuItem1.Name = "altitudeToolStripMenuItem1";
            altitudeToolStripMenuItem1.Size = new Size(180, 22);
            altitudeToolStripMenuItem1.Text = "Altitude";
            altitudeToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // speedToolStripMenuItem1
            // 
            speedToolStripMenuItem1.Name = "speedToolStripMenuItem1";
            speedToolStripMenuItem1.Size = new Size(180, 22);
            speedToolStripMenuItem1.Text = "Speed";
            speedToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // pitchToolStripMenuItem1
            // 
            pitchToolStripMenuItem1.Name = "pitchToolStripMenuItem1";
            pitchToolStripMenuItem1.Size = new Size(180, 22);
            pitchToolStripMenuItem1.Text = "Pitch";
            pitchToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // verticalSpeedToolStripMenuItem1
            // 
            verticalSpeedToolStripMenuItem1.Name = "verticalSpeedToolStripMenuItem1";
            verticalSpeedToolStripMenuItem1.Size = new Size(180, 22);
            verticalSpeedToolStripMenuItem1.Text = "Vertical Speed";
            verticalSpeedToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // throttleToolStripMenuItem1
            // 
            throttleToolStripMenuItem1.Name = "throttleToolStripMenuItem1";
            throttleToolStripMenuItem1.Size = new Size(180, 22);
            throttleToolStripMenuItem1.Text = "Throttle";
            throttleToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // elevatorPitchToolStripMenuItem1
            // 
            elevatorPitchToolStripMenuItem1.Name = "elevatorPitchToolStripMenuItem1";
            elevatorPitchToolStripMenuItem1.Size = new Size(180, 22);
            elevatorPitchToolStripMenuItem1.Text = "Elevator Pitch";
            elevatorPitchToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // warningCodeToolStripMenuItem1
            // 
            warningCodeToolStripMenuItem1.Name = "warningCodeToolStripMenuItem1";
            warningCodeToolStripMenuItem1.Size = new Size(180, 22);
            warningCodeToolStripMenuItem1.Text = "Warning Code";
            warningCodeToolStripMenuItem1.Click += throttleToolStripMenuItem1_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dateToolStripMenuItem, altitudeToolStripMenuItem, speedToolStripMenuItem, pitchToolStripMenuItem, verticalSpeedToolStripMenuItem, throttleToolStripMenuItem, elevatorPitchToolStripMenuItem, warningCodeToolStripMenuItem });
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(180, 22);
            deleteToolStripMenuItem.Text = "Delete";
            // 
            // dateToolStripMenuItem
            // 
            dateToolStripMenuItem.Name = "dateToolStripMenuItem";
            dateToolStripMenuItem.Size = new Size(150, 22);
            dateToolStripMenuItem.Text = "Date";
            dateToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // altitudeToolStripMenuItem
            // 
            altitudeToolStripMenuItem.Name = "altitudeToolStripMenuItem";
            altitudeToolStripMenuItem.Size = new Size(150, 22);
            altitudeToolStripMenuItem.Text = "Altitude";
            altitudeToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // speedToolStripMenuItem
            // 
            speedToolStripMenuItem.Name = "speedToolStripMenuItem";
            speedToolStripMenuItem.Size = new Size(150, 22);
            speedToolStripMenuItem.Text = "Speed";
            speedToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // pitchToolStripMenuItem
            // 
            pitchToolStripMenuItem.Name = "pitchToolStripMenuItem";
            pitchToolStripMenuItem.Size = new Size(150, 22);
            pitchToolStripMenuItem.Text = "Pitch";
            pitchToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // verticalSpeedToolStripMenuItem
            // 
            verticalSpeedToolStripMenuItem.Name = "verticalSpeedToolStripMenuItem";
            verticalSpeedToolStripMenuItem.Size = new Size(150, 22);
            verticalSpeedToolStripMenuItem.Text = "Vertical Speed";
            verticalSpeedToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // throttleToolStripMenuItem
            // 
            throttleToolStripMenuItem.Name = "throttleToolStripMenuItem";
            throttleToolStripMenuItem.Size = new Size(150, 22);
            throttleToolStripMenuItem.Text = "Throttle";
            throttleToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // elevatorPitchToolStripMenuItem
            // 
            elevatorPitchToolStripMenuItem.Name = "elevatorPitchToolStripMenuItem";
            elevatorPitchToolStripMenuItem.Size = new Size(150, 22);
            elevatorPitchToolStripMenuItem.Text = "Elevator Pitch";
            elevatorPitchToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // warningCodeToolStripMenuItem
            // 
            warningCodeToolStripMenuItem.Name = "warningCodeToolStripMenuItem";
            warningCodeToolStripMenuItem.Size = new Size(150, 22);
            warningCodeToolStripMenuItem.Text = "Warning Code";
            warningCodeToolStripMenuItem.Click += throttleToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 583);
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
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Data_Tabel).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button Disconnect;
        private Button Connect;
        private Label Connetion_Status;
        private TextBox Port;
        private TextBox IP_Address;
        private Label lblPort;
        private Label lblIP_Address;
        private GroupBox groupBox2;
        private TrackBar Throttle;
        private Label Elevator_Pitch_Value;
        private Label label4;
        private TrackBar Elevator_Pitch;
        private Label label7;
        private Label Throttle_Value;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Label lblElecator_Pitch;
        private Label lblThrottle;
        private Label lblVetical_Speed;
        private Label lblPitch;
        private Label lblSpeed;
        private Label lblAltitude;
        private TextBox Waring_Code_textBox;
        private TextBox Elevator_Pitch_textBox;
        private TextBox Throttle_textBox;
        private TextBox Vertical_textBox;
        private TextBox Pitch_textBox;
        private TextBox Speed_textBox;
        private TextBox Altitude_textBox;
        private Label lblWarning_Code;
        private Label Connect_Statu;
        private DataGridView Data_Tabel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tableToolStripMenuItem;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem throttleToolStripMenuItem;
        private ToolStripMenuItem dateToolStripMenuItem;
        private ToolStripMenuItem altitudeToolStripMenuItem;
        private ToolStripMenuItem pitchToolStripMenuItem;
        private ToolStripMenuItem speedToolStripMenuItem;
        private ToolStripMenuItem verticalSpeedToolStripMenuItem;
        private ToolStripMenuItem elevatorPitchToolStripMenuItem;
        private ToolStripMenuItem warningCodeToolStripMenuItem;
        private ToolStripMenuItem dateToolStripMenuItem1;
        private ToolStripMenuItem altitudeToolStripMenuItem1;
        private ToolStripMenuItem speedToolStripMenuItem1;
        private ToolStripMenuItem pitchToolStripMenuItem1;
        private ToolStripMenuItem verticalSpeedToolStripMenuItem1;
        private ToolStripMenuItem throttleToolStripMenuItem1;
        private ToolStripMenuItem elevatorPitchToolStripMenuItem1;
        private ToolStripMenuItem warningCodeToolStripMenuItem1;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Altitude;
        private DataGridViewTextBoxColumn Speed;
        private DataGridViewTextBoxColumn Pitch;
        private DataGridViewTextBoxColumn Vertical_Speed;
        private DataGridViewTextBoxColumn tbl_Throttle;
        private DataGridViewTextBoxColumn tBL_Elevator_Pitch;
        private DataGridViewTextBoxColumn Warning_Code;
    }
}
