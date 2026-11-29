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
            ListViewItem listViewItem1 = new ListViewItem(" (Feet)");
            ListViewItem listViewItem2 = new ListViewItem("");
            groupBox1 = new GroupBox();
            Connect_Statu = new Label();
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
            textBox7 = new TextBox();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            groupBox4 = new GroupBox();
            listView1 = new ListView();
            groupBox5 = new GroupBox();
            listView2 = new ListView();
            columnHeader = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Elevator_Pitch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Throttle).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Connect_Statu);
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
            groupBox3.Controls.Add(textBox7);
            groupBox3.Controls.Add(textBox6);
            groupBox3.Controls.Add(textBox5);
            groupBox3.Controls.Add(textBox4);
            groupBox3.Controls.Add(textBox3);
            groupBox3.Controls.Add(textBox2);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Location = new Point(270, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(222, 226);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Current Telemetry Data";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(102, 194);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 18;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(102, 167);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 17;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(102, 138);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 16;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(102, 110);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 15;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(102, 81);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 14;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(102, 50);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 13;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(102, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 12;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(15, 197);
            label14.Name = "label14";
            label14.Size = new Size(83, 15);
            label14.TabIndex = 6;
            label14.Text = "Warning Code";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(17, 166);
            label13.Name = "label13";
            label13.Size = new Size(79, 15);
            label13.TabIndex = 5;
            label13.Text = "Elevator Pitch";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(17, 138);
            label12.Name = "label12";
            label12.Size = new Size(49, 15);
            label12.TabIndex = 4;
            label12.Text = "Throttle";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(17, 110);
            label11.Name = "label11";
            label11.Size = new Size(80, 15);
            label11.TabIndex = 3;
            label11.Text = "Verrical Speed";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(17, 81);
            label10.Name = "label10";
            label10.Size = new Size(34, 15);
            label10.TabIndex = 2;
            label10.Text = "Pitch";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(17, 53);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 1;
            label9.Text = "Speed";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 25);
            label8.Name = "label8";
            label8.Size = new Size(49, 15);
            label8.TabIndex = 0;
            label8.Text = "Altitude";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(listView1);
            groupBox4.Location = new Point(527, 37);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(414, 201);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Warings";
            // 
            // listView1
            // 
            listView1.Dock = DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.Location = new Point(3, 19);
            listView1.Name = "listView1";
            listView1.Size = new Size(408, 179);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(listView2);
            groupBox5.Location = new Point(285, 244);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(678, 298);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "Telemetry History";
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { columnHeader, columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            listView2.Dock = DockStyle.Fill;
            listView2.FullRowSelect = true;
            listView2.GridLines = true;
            listView2.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2 });
            listView2.Location = new Point(3, 19);
            listView2.Name = "listView2";
            listView2.Size = new Size(672, 276);
            listView2.TabIndex = 0;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            listView2.SelectedIndexChanged += listView2_SelectedIndexChanged;
            // 
            // columnHeader
            // 
            columnHeader.Text = "Altitude";
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Air Speed";
            columnHeader1.Width = 70;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Pitch Angle";
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Verrical Speed";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Throttle";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Elevator Pitch";
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Warning Code";
            columnHeader6.Width = 100;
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
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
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
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label14;
        private Label Connect_Statu;
        private ListView listView1;
        private ListView listView2;
        private ColumnHeader columnHeader;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}
