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
            Close_the_program = new Button();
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
            txtWarning_Code = new Label();
            Waring_Code_textBox = new TextBox();
            Elevator_Pitch_textBox = new TextBox();
            Throttle_textBox = new TextBox();
            Vertical_textBox = new TextBox();
            Pitch_textBox = new TextBox();
            Speed_textBox = new TextBox();
            Altitude_textBox = new TextBox();
            lblElecator_Pitch = new Label();
            lblThrottle = new Label();
            lblVetical_Speed = new Label();
            lblPitch = new Label();
            lblSpeed = new Label();
            lblAltitude = new Label();
            lblWarning_Code = new Label();
            groupBox4 = new GroupBox();
            groupBox5 = new GroupBox();
            menuStrip1 = new MenuStrip();
            tableToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            Add_Date = new ToolStripMenuItem();
            Add_Altitude = new ToolStripMenuItem();
            Add_Speed = new ToolStripMenuItem();
            Add_Pitch = new ToolStripMenuItem();
            Add_Vertical_Speed = new ToolStripMenuItem();
            Add_Throttle = new ToolStripMenuItem();
            Add_Elevator_Pitches = new ToolStripMenuItem();
            Add_Warning_Code = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            Delete_Date = new ToolStripMenuItem();
            Delete_Altitude = new ToolStripMenuItem();
            Delete_Speed = new ToolStripMenuItem();
            Delete_Pitch = new ToolStripMenuItem();
            Delete_Vertical_Speed = new ToolStripMenuItem();
            Delete_Throttle = new ToolStripMenuItem();
            Delete_Elevator_Pitch = new ToolStripMenuItem();
            Delete_Warning_Code = new ToolStripMenuItem();
            Data_Tabel = new DataGridView();
            Table_Date = new DataGridViewTextBoxColumn();
            Table_Altitude = new DataGridViewTextBoxColumn();
            Table_Speed = new DataGridViewTextBoxColumn();
            Table_Pitch = new DataGridViewTextBoxColumn();
            Table_Vertical_Speed = new DataGridViewTextBoxColumn();
            Table_Throttle = new DataGridViewTextBoxColumn();
            Table_Elevator_Pitch = new DataGridViewTextBoxColumn();
            Table_Warning_Code = new DataGridViewTextBoxColumn();
            menuStrip2 = new MenuStrip();
            guideToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Elevator_Pitch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Throttle).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Data_Tabel).BeginInit();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Close_the_program);
            groupBox1.Controls.Add(Connect_Statu);
            groupBox1.Controls.Add(Disconnect);
            groupBox1.Controls.Add(Connect);
            groupBox1.Controls.Add(Connetion_Status);
            groupBox1.Controls.Add(Port);
            groupBox1.Controls.Add(IP_Address);
            groupBox1.Controls.Add(lblPort);
            groupBox1.Controls.Add(lblIP_Address);
            groupBox1.Location = new Point(19, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(239, 203);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Connection";
            // 
            // Close_the_program
            // 
            Close_the_program.Location = new Point(50, 170);
            Close_the_program.Name = "Close_the_program";
            Close_the_program.Size = new Size(75, 23);
            Close_the_program.TabIndex = 13;
            Close_the_program.Text = "Close";
            Close_the_program.UseVisualStyleBackColor = true;
            Close_the_program.Click += Close_the_program_Click;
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
            Disconnect.Location = new Point(119, 135);
            Disconnect.Name = "Disconnect";
            Disconnect.Size = new Size(75, 23);
            Disconnect.TabIndex = 11;
            Disconnect.Text = "Disconnect";
            Disconnect.UseVisualStyleBackColor = true;
            Disconnect.Click += Connect_Click;
            // 
            // Connect
            // 
            Connect.Location = new Point(14, 135);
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
            groupBox2.Location = new Point(13, 244);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(245, 307);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Contorl Panels";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(121, 28);
            label7.Name = "label7";
            label7.Size = new Size(79, 15);
            label7.TabIndex = 9;
            label7.Text = "Elevator Pitch";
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
            Elevator_Pitch_Value.Location = new Point(194, 164);
            Elevator_Pitch_Value.Name = "Elevator_Pitch_Value";
            Elevator_Pitch_Value.Size = new Size(13, 15);
            Elevator_Pitch_Value.TabIndex = 6;
            Elevator_Pitch_Value.Text = "0";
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
            groupBox3.Controls.Add(txtWarning_Code);
            groupBox3.Controls.Add(Waring_Code_textBox);
            groupBox3.Controls.Add(Elevator_Pitch_textBox);
            groupBox3.Controls.Add(Throttle_textBox);
            groupBox3.Controls.Add(Vertical_textBox);
            groupBox3.Controls.Add(Pitch_textBox);
            groupBox3.Controls.Add(Speed_textBox);
            groupBox3.Controls.Add(Altitude_textBox);
            groupBox3.Controls.Add(lblElecator_Pitch);
            groupBox3.Controls.Add(lblThrottle);
            groupBox3.Controls.Add(lblVetical_Speed);
            groupBox3.Controls.Add(lblPitch);
            groupBox3.Controls.Add(lblSpeed);
            groupBox3.Controls.Add(lblAltitude);
            groupBox3.Location = new Point(270, 27);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(293, 211);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Current Telemetry Data";
            // 
            // txtWarning_Code
            // 
            txtWarning_Code.AutoSize = true;
            txtWarning_Code.Location = new Point(6, 194);
            txtWarning_Code.Name = "txtWarning_Code";
            txtWarning_Code.Size = new Size(83, 15);
            txtWarning_Code.TabIndex = 0;
            txtWarning_Code.Text = "Warning Code";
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
            // lblWarning_Code
            // 
            lblWarning_Code.AutoSize = true;
            lblWarning_Code.Location = new Point(6, 85);
            lblWarning_Code.Name = "lblWarning_Code";
            lblWarning_Code.Size = new Size(86, 15);
            lblWarning_Code.TabIndex = 6;
            lblWarning_Code.Text = "Warning Code:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblWarning_Code);
            groupBox4.Location = new Point(581, 37);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(388, 201);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Warings";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(menuStrip1);
            groupBox5.Controls.Add(Data_Tabel);
            groupBox5.Location = new Point(264, 244);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(735, 307);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "Telemetry History";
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
            addToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { Add_Date, Add_Altitude, Add_Speed, Add_Pitch, Add_Vertical_Speed, Add_Throttle, Add_Elevator_Pitches, Add_Warning_Code });
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(107, 22);
            addToolStripMenuItem.Text = "Add";
            // 
            // Add_Date
            // 
            Add_Date.Name = "Add_Date";
            Add_Date.Size = new Size(150, 22);
            Add_Date.Text = "Date";
            Add_Date.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Altitude
            // 
            Add_Altitude.Name = "Add_Altitude";
            Add_Altitude.Size = new Size(150, 22);
            Add_Altitude.Text = "Altitude";
            Add_Altitude.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Speed
            // 
            Add_Speed.Name = "Add_Speed";
            Add_Speed.Size = new Size(150, 22);
            Add_Speed.Text = "Speed";
            Add_Speed.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Pitch
            // 
            Add_Pitch.Name = "Add_Pitch";
            Add_Pitch.Size = new Size(150, 22);
            Add_Pitch.Text = "Pitch";
            Add_Pitch.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Vertical_Speed
            // 
            Add_Vertical_Speed.Name = "Add_Vertical_Speed";
            Add_Vertical_Speed.Size = new Size(150, 22);
            Add_Vertical_Speed.Text = "Vertical Speed";
            Add_Vertical_Speed.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Throttle
            // 
            Add_Throttle.Name = "Add_Throttle";
            Add_Throttle.Size = new Size(150, 22);
            Add_Throttle.Text = "Throttle";
            Add_Throttle.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Elevator_Pitches
            // 
            Add_Elevator_Pitches.Name = "Add_Elevator_Pitches";
            Add_Elevator_Pitches.Size = new Size(150, 22);
            Add_Elevator_Pitches.Text = "Elevator Pitch";
            Add_Elevator_Pitches.Click += throttleToolStripMenuItem1_Click;
            // 
            // Add_Warning_Code
            // 
            Add_Warning_Code.Name = "Add_Warning_Code";
            Add_Warning_Code.Size = new Size(150, 22);
            Add_Warning_Code.Text = "Warning Code";
            Add_Warning_Code.Click += throttleToolStripMenuItem1_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { Delete_Date, Delete_Altitude, Delete_Speed, Delete_Pitch, Delete_Vertical_Speed, Delete_Throttle, Delete_Elevator_Pitch, Delete_Warning_Code });
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(107, 22);
            deleteToolStripMenuItem.Text = "Delete";
            // 
            // Delete_Date
            // 
            Delete_Date.Name = "Delete_Date";
            Delete_Date.Size = new Size(150, 22);
            Delete_Date.Text = "Date";
            Delete_Date.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Altitude
            // 
            Delete_Altitude.Name = "Delete_Altitude";
            Delete_Altitude.Size = new Size(150, 22);
            Delete_Altitude.Text = "Altitude";
            Delete_Altitude.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Speed
            // 
            Delete_Speed.Name = "Delete_Speed";
            Delete_Speed.Size = new Size(150, 22);
            Delete_Speed.Text = "Speed";
            Delete_Speed.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Pitch
            // 
            Delete_Pitch.Name = "Delete_Pitch";
            Delete_Pitch.Size = new Size(150, 22);
            Delete_Pitch.Text = "Pitch";
            Delete_Pitch.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Vertical_Speed
            // 
            Delete_Vertical_Speed.Name = "Delete_Vertical_Speed";
            Delete_Vertical_Speed.Size = new Size(150, 22);
            Delete_Vertical_Speed.Text = "Vertical Speed";
            Delete_Vertical_Speed.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Throttle
            // 
            Delete_Throttle.Name = "Delete_Throttle";
            Delete_Throttle.Size = new Size(150, 22);
            Delete_Throttle.Text = "Throttle";
            Delete_Throttle.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Elevator_Pitch
            // 
            Delete_Elevator_Pitch.Name = "Delete_Elevator_Pitch";
            Delete_Elevator_Pitch.Size = new Size(150, 22);
            Delete_Elevator_Pitch.Text = "Elevator Pitch";
            Delete_Elevator_Pitch.Click += throttleToolStripMenuItem_Click;
            // 
            // Delete_Warning_Code
            // 
            Delete_Warning_Code.Name = "Delete_Warning_Code";
            Delete_Warning_Code.Size = new Size(150, 22);
            Delete_Warning_Code.Text = "Warning Code";
            Delete_Warning_Code.Click += throttleToolStripMenuItem_Click;
            // 
            // Data_Tabel
            // 
            Data_Tabel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Tabel.Columns.AddRange(new DataGridViewColumn[] { Table_Date, Table_Altitude, Table_Speed, Table_Pitch, Table_Vertical_Speed, Table_Throttle, Table_Elevator_Pitch, Table_Warning_Code });
            Data_Tabel.Location = new Point(0, 48);
            Data_Tabel.Name = "Data_Tabel";
            Data_Tabel.Size = new Size(729, 256);
            Data_Tabel.TabIndex = 6;
            // 
            // Table_Date
            // 
            Table_Date.HeaderText = "Date";
            Table_Date.Name = "Table_Date";
            Table_Date.Width = 140;
            // 
            // Table_Altitude
            // 
            Table_Altitude.HeaderText = "Altitude";
            Table_Altitude.Name = "Table_Altitude";
            // 
            // Table_Speed
            // 
            Table_Speed.HeaderText = "Speed";
            Table_Speed.Name = "Table_Speed";
            Table_Speed.Width = 80;
            // 
            // Table_Pitch
            // 
            Table_Pitch.HeaderText = "Pitch";
            Table_Pitch.Name = "Table_Pitch";
            // 
            // Table_Vertical_Speed
            // 
            Table_Vertical_Speed.HeaderText = "Vertical_Speed";
            Table_Vertical_Speed.Name = "Table_Vertical_Speed";
            // 
            // Table_Throttle
            // 
            Table_Throttle.HeaderText = "Throttle";
            Table_Throttle.Name = "Table_Throttle";
            Table_Throttle.Width = 55;
            // 
            // Table_Elevator_Pitch
            // 
            Table_Elevator_Pitch.HeaderText = "Elevator Pitch";
            Table_Elevator_Pitch.Name = "Table_Elevator_Pitch";
            Table_Elevator_Pitch.Width = 55;
            // 
            // Table_Warning_Code
            // 
            Table_Warning_Code.HeaderText = "Warning Code";
            Table_Warning_Code.Name = "Table_Warning_Code";
            Table_Warning_Code.Width = 55;
            // 
            // menuStrip2
            // 
            menuStrip2.Items.AddRange(new ToolStripItem[] { guideToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(1005, 24);
            menuStrip2.TabIndex = 6;
            menuStrip2.Text = "menuStrip2";
            // 
            // guideToolStripMenuItem
            // 
            guideToolStripMenuItem.Name = "guideToolStripMenuItem";
            guideToolStripMenuItem.Size = new Size(50, 20);
            guideToolStripMenuItem.Text = "Guide";
            guideToolStripMenuItem.Click += guideToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 583);
            Controls.Add(menuStrip2);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            MainMenuStrip = menuStrip2;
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
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Data_Tabel).EndInit();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
        private ToolStripMenuItem Delete_Throttle;
        private ToolStripMenuItem Delete_Date;
        private ToolStripMenuItem Delete_Altitude;
        private ToolStripMenuItem Delete_Pitch;
        private ToolStripMenuItem Delete_Speed;
        private ToolStripMenuItem Delete_Vertical_Speed;
        private ToolStripMenuItem Delete_Elevator_Pitch;
        private ToolStripMenuItem Delete_Warning_Code;
        private ToolStripMenuItem Add_Date;
        private ToolStripMenuItem Add_Altitude;
        private ToolStripMenuItem Add_Speed;
        private ToolStripMenuItem Add_Pitch;
        private ToolStripMenuItem Add_Vertical_Speed;
        private ToolStripMenuItem Add_Throttle;
        private ToolStripMenuItem Add_Elevator_Pitches;
        private ToolStripMenuItem Add_Warning_Code;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem guideToolStripMenuItem;
        private DataGridViewTextBoxColumn Table_Date;
        private DataGridViewTextBoxColumn Table_Altitude;
        private DataGridViewTextBoxColumn Table_Speed;
        private DataGridViewTextBoxColumn Table_Pitch;
        private DataGridViewTextBoxColumn Table_Vertical_Speed;
        private DataGridViewTextBoxColumn Table_Throttle;
        private DataGridViewTextBoxColumn Table_Elevator_Pitch;
        private DataGridViewTextBoxColumn Table_Warning_Code;
        private Button Close_the_program;
        private Label txtWarning_Code;
    }
}
