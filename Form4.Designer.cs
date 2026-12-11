namespace Air_Traffic
{
    partial class Form4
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
            Close_the_Guide2 = new Button();
            label3 = new Label();
            Data_Tabel = new DataGridView();
            Example_Date = new DataGridViewTextBoxColumn();
            Example_Altitude = new DataGridViewTextBoxColumn();
            Example_Speed = new DataGridViewTextBoxColumn();
            Example_Pitch = new DataGridViewTextBoxColumn();
            Example_Vertical_Speed = new DataGridViewTextBoxColumn();
            Example_Throttle = new DataGridViewTextBoxColumn();
            Example_Elevator_Pitch = new DataGridViewTextBoxColumn();
            Example_Warning_Code = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            tableToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            Add_Date = new ToolStripMenuItem();
            Add_Altitude = new ToolStripMenuItem();
            Add_Speed = new ToolStripMenuItem();
            Add_Pitch = new ToolStripMenuItem();
            Add_Vertical_Speed = new ToolStripMenuItem();
            Add_Throttle = new ToolStripMenuItem();
            Add_Elevator_Pitch = new ToolStripMenuItem();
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
            ((System.ComponentModel.ISupportInitialize)Data_Tabel).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Close_the_Guide2
            // 
            Close_the_Guide2.Location = new Point(644, 36);
            Close_the_Guide2.Name = "Close_the_Guide2";
            Close_the_Guide2.Size = new Size(105, 23);
            Close_the_Guide2.TabIndex = 22;
            Close_the_Guide2.Text = "Close the Guide";
            Close_the_Guide2.UseVisualStyleBackColor = true;
            Close_the_Guide2.Click += Close_the_Guide2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(250, 141);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 20;
            label3.Text = "label3";
            // 
            // Data_Tabel
            // 
            Data_Tabel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Tabel.Columns.AddRange(new DataGridViewColumn[] { Example_Date, Example_Altitude, Example_Speed, Example_Pitch, Example_Vertical_Speed, Example_Throttle, Example_Elevator_Pitch, Example_Warning_Code });
            Data_Tabel.Location = new Point(16, 182);
            Data_Tabel.Name = "Data_Tabel";
            Data_Tabel.Size = new Size(733, 245);
            Data_Tabel.TabIndex = 7;
            // 
            // Example_Date
            // 
            Example_Date.HeaderText = "Date";
            Example_Date.Name = "Example_Date";
            Example_Date.Width = 140;
            // 
            // Example_Altitude
            // 
            Example_Altitude.HeaderText = "Altitude";
            Example_Altitude.Name = "Example_Altitude";
            // 
            // Example_Speed
            // 
            Example_Speed.HeaderText = "Speed";
            Example_Speed.Name = "Example_Speed";
            Example_Speed.Width = 80;
            // 
            // Example_Pitch
            // 
            Example_Pitch.HeaderText = "Pitch";
            Example_Pitch.Name = "Example_Pitch";
            // 
            // Example_Vertical_Speed
            // 
            Example_Vertical_Speed.HeaderText = "Vertical Speed";
            Example_Vertical_Speed.Name = "Example_Vertical_Speed";
            // 
            // Example_Throttle
            // 
            Example_Throttle.HeaderText = "Throttle";
            Example_Throttle.Name = "Example_Throttle";
            Example_Throttle.Width = 55;
            // 
            // Example_Elevator_Pitch
            // 
            Example_Elevator_Pitch.HeaderText = "Elevator Pitch";
            Example_Elevator_Pitch.Name = "Example_Elevator_Pitch";
            Example_Elevator_Pitch.Width = 55;
            // 
            // Example_Warning_Code
            // 
            Example_Warning_Code.HeaderText = "Warning Code";
            Example_Warning_Code.Name = "Example_Warning_Code";
            Example_Warning_Code.Width = 55;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tableToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(761, 24);
            menuStrip1.TabIndex = 23;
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
            addToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { Add_Date, Add_Altitude, Add_Speed, Add_Pitch, Add_Vertical_Speed, Add_Throttle, Add_Elevator_Pitch, Add_Warning_Code });
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(180, 22);
            addToolStripMenuItem.Text = "Add";
            // 
            // Add_Date
            // 
            Add_Date.Name = "Add_Date";
            Add_Date.Size = new Size(150, 22);
            Add_Date.Text = " Date";
            Add_Date.Click += Add_Date_Click;
            // 
            // Add_Altitude
            // 
            Add_Altitude.Name = "Add_Altitude";
            Add_Altitude.Size = new Size(150, 22);
            Add_Altitude.Text = " Altitude";
            Add_Altitude.Click += Add_Date_Click;
            // 
            // Add_Speed
            // 
            Add_Speed.Name = "Add_Speed";
            Add_Speed.Size = new Size(150, 22);
            Add_Speed.Text = "Speed";
            Add_Speed.Click += Add_Date_Click;
            // 
            // Add_Pitch
            // 
            Add_Pitch.Name = "Add_Pitch";
            Add_Pitch.Size = new Size(150, 22);
            Add_Pitch.Text = "Pitch";
            Add_Pitch.Click += Add_Date_Click;
            // 
            // Add_Vertical_Speed
            // 
            Add_Vertical_Speed.Name = "Add_Vertical_Speed";
            Add_Vertical_Speed.Size = new Size(150, 22);
            Add_Vertical_Speed.Text = " Speed";
            Add_Vertical_Speed.Click += Add_Date_Click;
            // 
            // Add_Throttle
            // 
            Add_Throttle.Name = "Add_Throttle";
            Add_Throttle.Size = new Size(150, 22);
            Add_Throttle.Text = "Throttle";
            Add_Throttle.Click += Add_Date_Click;
            // 
            // Add_Elevator_Pitch
            // 
            Add_Elevator_Pitch.Name = "Add_Elevator_Pitch";
            Add_Elevator_Pitch.Size = new Size(150, 22);
            Add_Elevator_Pitch.Text = "Elevator Pitch";
            Add_Elevator_Pitch.Click += Add_Date_Click;
            // 
            // Add_Warning_Code
            // 
            Add_Warning_Code.Name = "Add_Warning_Code";
            Add_Warning_Code.Size = new Size(150, 22);
            Add_Warning_Code.Text = "Warning Code";
            Add_Warning_Code.Click += Add_Date_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { Delete_Date, Delete_Altitude, Delete_Speed, Delete_Pitch, Delete_Vertical_Speed, Delete_Throttle, Delete_Elevator_Pitch, Delete_Warning_Code });
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(180, 22);
            deleteToolStripMenuItem.Text = "Delete";
            // 
            // Delete_Date
            // 
            Delete_Date.Name = "Delete_Date";
            Delete_Date.Size = new Size(180, 22);
            Delete_Date.Text = "Date";
            Delete_Date.Click += Delete_Date_Click;
            // 
            // Delete_Altitude
            // 
            Delete_Altitude.Name = "Delete_Altitude";
            Delete_Altitude.Size = new Size(180, 22);
            Delete_Altitude.Text = "Altitude";
            Delete_Altitude.Click += Delete_Date_Click;
            // 
            // Delete_Speed
            // 
            Delete_Speed.Name = "Delete_Speed";
            Delete_Speed.Size = new Size(180, 22);
            Delete_Speed.Text = "Speed";
            Delete_Speed.Click += Delete_Date_Click;
            // 
            // Delete_Pitch
            // 
            Delete_Pitch.Name = "Delete_Pitch";
            Delete_Pitch.Size = new Size(180, 22);
            Delete_Pitch.Text = "Pitch";
            Delete_Pitch.Click += Delete_Date_Click;
            // 
            // Delete_Vertical_Speed
            // 
            Delete_Vertical_Speed.Name = "Delete_Vertical_Speed";
            Delete_Vertical_Speed.Size = new Size(180, 22);
            Delete_Vertical_Speed.Text = "Vertical Speed";
            Delete_Vertical_Speed.Click += Delete_Date_Click;
            // 
            // Delete_Throttle
            // 
            Delete_Throttle.Name = "Delete_Throttle";
            Delete_Throttle.Size = new Size(180, 22);
            Delete_Throttle.Text = "Throttle";
            Delete_Throttle.Click += Delete_Date_Click;
            // 
            // Delete_Elevator_Pitch
            // 
            Delete_Elevator_Pitch.Name = "Delete_Elevator_Pitch";
            Delete_Elevator_Pitch.Size = new Size(180, 22);
            Delete_Elevator_Pitch.Text = "Elevator Pitch";
            Delete_Elevator_Pitch.Click += Delete_Date_Click;
            // 
            // Delete_Warning_Code
            // 
            Delete_Warning_Code.Name = "Delete_Warning_Code";
            Delete_Warning_Code.Size = new Size(180, 22);
            Delete_Warning_Code.Text = "Warning Code";
            Delete_Warning_Code.Click += Delete_Date_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(761, 439);
            Controls.Add(label3);
            Controls.Add(Close_the_Guide2);
            Controls.Add(Data_Tabel);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form4";
            Text = "Form4";
            ((System.ComponentModel.ISupportInitialize)Data_Tabel).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Close_the_Guide2;
        private Label label3;
        private DataGridView Data_Tabel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tableToolStripMenuItem;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem Add_Date;
        private ToolStripMenuItem Add_Altitude;
        private ToolStripMenuItem Add_Speed;
        private ToolStripMenuItem Add_Pitch;
        private ToolStripMenuItem Add_Vertical_Speed;
        private ToolStripMenuItem Add_Throttle;
        private ToolStripMenuItem Add_Elevator_Pitch;
        private ToolStripMenuItem Add_Warning_Code;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem Delete_Date;
        private ToolStripMenuItem Delete_Altitude;
        private ToolStripMenuItem Delete_Speed;
        private ToolStripMenuItem Delete_Pitch;
        private ToolStripMenuItem Delete_Vertical_Speed;
        private ToolStripMenuItem Delete_Throttle;
        private ToolStripMenuItem Delete_Elevator_Pitch;
        private ToolStripMenuItem Delete_Warning_Code;
        private DataGridViewTextBoxColumn Example_Date;
        private DataGridViewTextBoxColumn Example_Altitude;
        private DataGridViewTextBoxColumn Example_Speed;
        private DataGridViewTextBoxColumn Example_Pitch;
        private DataGridViewTextBoxColumn Example_Vertical_Speed;
        private DataGridViewTextBoxColumn Example_Throttle;
        private DataGridViewTextBoxColumn Example_Elevator_Pitch;
        private DataGridViewTextBoxColumn Example_Warning_Code;
    }
}