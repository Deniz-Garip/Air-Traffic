using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Air_Traffic
{
    public partial class Form4 : Form
    {
        List<string> example = new List<string>();
       
        public Form4()
        {
            InitializeComponent();
        }

        private void Close_the_Guide2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Delete_Date_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;

            string columnName = tabel.Name.Replace("Delete_", "Example_");   


            if (!Data_Tabel.Columns.Contains(columnName))
            {
                MessageBox.Show("This column has already been removed.");
                return;
            }
            switch (tabel.Name)
            {
                case "Delete_Throttle":
                    Data_Tabel.Columns.Remove("Example_Throttle");
                  example.Add("Throttle");
                    break;

                case "Delete_Elevator_Pitch":
                    Data_Tabel.Columns.Remove("Example_Elevator_Pitch");
                    example.Add("Elevator_Pitch");
                    break;
                case "Delete_Altitude":
                    Data_Tabel.Columns.Remove("Example_Altitude");
                    example.Add("Altitude");
                    break;
                case "Delete_Speed":
                    Data_Tabel.Columns.Remove("Example_Speed");
                    example.Add("Speed");
                    break;
                case "Delete_Vertical_Speed":
                    Data_Tabel.Columns.Remove("Example_Vertical_Speed");
                    example.Add("Vertical_Speed");
                    break;
                case "Delete_Pitch":
                    Data_Tabel.Columns.Remove("Example_Pitch");
                    example.Add("Pitch");
                    break;
                case "Delete_Warning_Code":
                    Data_Tabel.Columns.Remove("Example_Warning_Code");
                    example.Add("Warning_Code");
                    break;
                case "Delete_Date":
                    Data_Tabel.Columns.Remove("Example_Date");
                    example.Add("Date");
                    break;
            }

           
        }

        private void Add_Date_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;

            string columnName = tabel.Name.Replace("Add_", "Example_");

            if (Data_Tabel.Columns.Contains(columnName))
            {
                MessageBox.Show("This column is already in the table.");
                return;
            }



            switch (tabel.Name)
            {
                case "Add_Throttle":
                    Data_Tabel.Columns.Add("Example_Throttle", "Throttle");
                    example.Remove("Throttle");
                    break;
                case "Add_Elevator_Pitch":
                    Data_Tabel.Columns.Add("Example_Elevator_Pitch", "Elevator Pitch");
                    example.Remove("Elevator_Pitch");
                    break;
                case "Add_Altitude":
                    Data_Tabel.Columns.Add("Example_Altitude", "Altitude");
                    example.Remove("Altitude");
                    break;
                case "Add_Speed":
                    Data_Tabel.Columns.Add("Example_Speed", "Speed");
                    example.Remove("Speed");
                    break;
                case "Add_Vertical_Speed":
                    Data_Tabel.Columns.Add("Example_Vertical_Speed", "Vertical Speed");
                    example.Remove("Vertical_Speed");
                    break;
                case "Add_Pitch":
                    Data_Tabel.Columns.Add("Example_Pitch", "Pitch");
                    example.Remove("Pitch");
                    break;
                case "Add_Date":
                    Data_Tabel.Columns.Add("Example_Date", "Date");
                    example.Remove("Date");
                    break;
                case "Add_Warning_Code":
                    Data_Tabel.Columns.Add("Example_Warning_Code", "Warning Code");
                    example.Remove("Warning_Code");
                    break;

                
            }
         
        }
    }
}
