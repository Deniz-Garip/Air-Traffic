using Messaging;
using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames; // This line seems to be incomplete or incorrect. It might be a typo or an unnecessary import.
using static System.Runtime.InteropServices.JavaScript.JSType; // This line seems to be incomplete or incorrect. It might be a typo or an unnecessary import.

namespace Air_Traffic
{
    public partial class Form1 : Form
    {
        private Connections connect = new Connections();


        private bool found = true;
        private bool connected = false;
        List<string> name = new List<string>();
        List<string> example= new List<string>();
        public Form1()
        {
            InitializeComponent();
            conection(connected);

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void Connect_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (IP_Address.Text != "" && Port.Text != "")
            {
                int PORT = int.Parse(Port.Text);
                string ip = IP_Address.Text;

                bool x = false;
                connect.Connect(ip, PORT, ref x);
                conection(x);
                connect.test();
                StartListening();

            }

            else if (!found)

            {

                connect.disconnect();
                conection(false);
            }
        }

        private void Throttle_Scroll(object sender, EventArgs e)
        {
            TrackBar trackBar = (TrackBar)sender;

            if (trackBar == Throttle)
            {
                double number = Throttle.Value;
                Throttle_Value.Text = number + "%";
            }
            else if (trackBar == Elevator_Pitch)
            {

                double num = Elevator_Pitch.Value;
                Elevator_Pitch_Value.Text = num + "%";
            }

            SendControls();

        }
        private void conection(bool connected)
        {

            if (connected)
            {
                Connect_Statu.Text = "Connected";
                found = false;
                Connect.Enabled = false;
                Disconnect.Enabled = true;


            }
            else
            {
                Connect_Statu.Text = "Disconnect";
                found = true;
                IP_Address.Clear();
                Port.Clear();
                Connect.Enabled = true;
                Disconnect.Enabled = false;
            }
        }
        private void SendControls()
        {


            double throttle = Throttle.Value;
            double pitch = Elevator_Pitch.Value;

            ControlsUpdate update = new ControlsUpdate(throttle, pitch);
            string json = JsonSerializer.Serialize(update, AppJsonContext.Default.ControlsUpdate);
            connect.Send(json);
        }

        private void StartListening()
        {
            Thread listeningThread = new Thread(ListenLoop);
            listeningThread.IsBackground = true;
            listeningThread.Start();
        }

        private void ListenLoop()
        {

            while (true)
            {
                string response = connect.Listen();
                System.Diagnostics.Debug.WriteLine("RAW: " + response);

                Messaging.TelemetryUpdate? telemetryUpdate =
                JsonSerializer.Deserialize(response, AppJsonContext.Default.TelemetryUpdate);
                ShowMessage(telemetryUpdate);
            }


        }
        private void ShowMessage(Messaging.TelemetryUpdate data)
        {

            if (InvokeRequired)
            {
                Invoke(() => ShowMessage(data));
                return;
            }


            Altitude_textBox.Text = data.Altitude.ToString();
            Speed_textBox.Text = data.Speed.ToString();
            Vertical_textBox.Text = data.VerticalSpeed.ToString();
            Pitch_textBox.Text = data.Pitch.ToString();
            Waring_Code_textBox.Text = data.WarningCode.ToString();
            Throttle_textBox.Text = data.Throttle.ToString();
            Elevator_Pitch_textBox.Text = data.ElevatorPitch.ToString();


            DateTime now = DateTime.Now;
            Data_Tabel.Rows.Insert(0);
            if (!name.Contains("Date"))
            {
                Data_Tabel.Rows[0].Cells["Date"].Value = now;
            }
            else if (!name.Contains("Altitude"))
            {
                Data_Tabel.Rows[0].Cells["Altitude"].Value = data.Altitude;
            }
            else if (!name.Contains("Speed"))
            {
                Data_Tabel.Rows[0].Cells["Speed"].Value = data.Speed;
            }
            else if (!name.Contains("Vertical_Speeds"))
            {
                Data_Tabel.Rows[0].Cells["Vertical_Speed"].Value = data.VerticalSpeed;
            }
            else if (!name.Contains("Pitch"))
            {
                Data_Tabel.Rows[0].Cells["Pitch"].Value = data.Pitch;
            }
            else if (!name.Contains("Warning_Code"))
            {
                Data_Tabel.Rows[0].Cells["Warning_Code"].Value = data.WarningCode;
            }
            else if (!name.Contains("tbl_Throttle"))
            {
                Data_Tabel.Rows[0].Cells["tbl_Throttle"].Value = data.Throttle;
            }
            else if (!name.Contains("tBL_Elevator_Pitch"))
            {
                Data_Tabel.Rows[0].Cells["tBL_Elevator_Pitch"].Value = data.ElevatorPitch;
            }



            if (data.WarningCode == 1)
            {
                lblWarning_Code.Text = "Low altitude: below 1000 ft. Climb above 1000 ft.";

            }
            else if (data.WarningCode == 2)
            {
                lblWarning_Code.Text = "Stall risk: pitch > 25° and speed < 200 knots. Increase throttle or lower the nose.";

            }

        }

        private void throttleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;

            switch (tabel.Name)
            {
                case "throttleToolStripMenuItem":
                    Data_Tabel.Columns.Remove("tbl_Throttle");
                    name.Add("Throttle");
                    break;

                case "elevatorPitchToolStripMenuItem":
                    Data_Tabel.Columns.Remove("tBL_Elevator_Pitch");
                    name.Add("Elevator_Pitch");
                    break;
                case "altitudeToolStripMenuItem":
                    Data_Tabel.Columns.Remove("Altitude");
                    name.Add("Altitude");
                    break;
                case "speedToolStripMenuItem":
                    Data_Tabel.Columns.Remove("Speed");
                    name.Add("Speed");
                    break;
                case "verticalSpeedToolStripMenuItem":
                    Data_Tabel.Columns.Remove("Vertical_Speed");
                    name.Add("Vertical_Speed");
                    break;
                case "pitchToolStripMenuItem":
                    Data_Tabel.Columns.Remove("Pitch");
                    name.Add("Pitch");
                    break;
                case "warningCodeToolStripMenuItem":
                    Data_Tabel.Columns.Remove("Warning_Code");
                    name.Add("Warning_Code");
                    break;
                case "dateToolStripMenuItem":
                    Data_Tabel.Columns.Remove("Date");
                    name.Add("Date");
                    break;
            }
        }

        private void throttleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;
            switch (tabel.Name)
            {
                case "throttleToolStripMenuItem1":
                    Data_Tabel.Columns.Add("tbl_Throttle", "Throttle");
                    name.Remove("Throttle");
                    break;
                case "elevatorPitchToolStripMenuItem1":
                    Data_Tabel.Columns.Add("tBL_Elevator_Pitch", "Elevator Pitch");
                    name.Remove("Elevator_Pitch");
                    break;
                case "altitudeToolStripMenuItem1":
                    Data_Tabel.Columns.Add("Altitude", "Altitude");
                    name.Remove("Altitude");
                    break;
                case "speedToolStripMenuItem1":
                    Data_Tabel.Columns.Add("Speed", "Speed");
                    name.Remove("Speed");
                    break;
                case "verticalSpeedToolStripMenuItem1":
                    Data_Tabel.Columns.Add("Vertical_Speed", "Vertical Speed");
                    name.Remove("Vertical_Speed");
                    break;
                case "pitchToolStripMenuItem1":
                    Data_Tabel.Columns.Add("Pitch", "Pitch");
                    name.Remove("Pitch");
                    break;
                case "dateToolStripMenuItem1":
                    Data_Tabel.Columns.Add("Date", "Date");
                    name.Remove("Date");
                    break;
                case "warningCodeToolStripMenuItem1":
                    Data_Tabel.Columns.Add("Warning_Code", "Warning Code");
                    name.Remove("Warning_Code");
                    break;

            }

        }

        private void guideToolStripMenuItem_Click(object sender, EventArgs e)
        {

            panel1.Visible = true;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //TrackBar trackBar = (TrackBar)sender;
            Button button = (Button)sender;

            if (button == Close_the_Guide)
            {
                panel1.Visible = false;
            }

            else if (button == Next_page)
            {
                panel1.Visible = false;
                MessageBox.Show(panel2.Visible.ToString());
                panel2.Visible = true;
                MessageBox.Show(panel2.Visible.ToString());
            }
            else if (button == Close_the_Guide1)
             {
                 panel2.Visible = false;
             }


             else if (button == Next_page1)
             {
                MessageBox.Show(panel3.Visible.ToString());
                panel2.Visible = false;
                MessageBox.Show(panel3.Visible.ToString());
                panel3.Visible = true;
             }

             else if (button == Close_the_Guide2)
             {
                 panel3.Visible = false;
             }


             /*    if (trackBar == Exam_Throttle)
                 {
                     double throttle_value = Throttle.Value;
                     Value_Throttle.Text = throttle_value + "%";
                 }
                 else if (trackBar == Exam_Elecator_Pitch)
                 {

                     double pitch_value = Exam_Elecator_Pitch.Value;
                     Value_Pitch.Text = pitch_value + "%";
                 }
              */
        }

        private void Delete_Date_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;
            switch (tabel.Name)
            {
                case "Delete_Date":
                    Data_Tabel.Columns.Add("Example_Throttle", "Throttle");
                    example.Remove("Throttle");
                    break;
                case "Delete_Elevator_Pitch":
                    Data_Tabel.Columns.Add("Example_Elevator_Pitch", "Elevator Pitch");
                    example.Remove("Elevator_Pitch");
                    break;
                case "Delete_Altitude":
                    Data_Tabel.Columns.Add("Example_Altitude", "Altitude");
                    example.Remove("Altitude");
                    break;
                case "Delete_Speed":
                    Data_Tabel.Columns.Add("Example_Speed", "Speed");
                    example.Remove("Speed");
                    break;
                case "Delete_Vertical_Speed":
                    Data_Tabel.Columns.Add("Example_Vertical_Speed", "Vertical Speed");
                    example.Remove("Vertical_Speed");
                    break;
                case "Delete_Pitch":
                    Data_Tabel.Columns.Add("Example_Pitch", "Pitch");
                    example.Remove("Pitch");
                    break;
                case "Delete_Throttle":
                    Data_Tabel.Columns.Add("Example_Throttle", "Throttle");
                    example.Remove("Throttle");
                    break;
                case "Delete_Warning_Code":
                    Data_Tabel.Columns.Add("Example_Warning_Code", "Warning Code");
                    example.Remove("Warning_Code");
                    break;

            }
        }

        private void Add_Date_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;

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
    }
    public class Connections
    {


        private TcpClient client;
        private NetworkStream stream;
        public void Connect(string ip, int port, ref bool connected)
        {

            client = new TcpClient(ip, port);
            stream = client.GetStream();
            connected = true;



        }

        public void disconnect()
        {

            client.Close();
        }
        public void test()
        {
            if (client != null && client.Connected)
            {
                IPEndPoint IPEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                string ipAddress = IPEndPoint.Address.ToString();
                int port = IPEndPoint.Port;

                MessageBox.Show("Connected to " + ipAddress + ":" + port);
            }
        }


        public void Send(string message)
        {
            if (stream == null)
            {
                return;
            }
            byte[] data = Encoding.ASCII.GetBytes(message);
            stream.Write(data, 0, data.Length);
        }

        public string Listen()
        {

            while (true)
            {
                byte[] buffer = new byte[256];
                int num_bytes = stream.Read(buffer, 0, buffer.Length);
                string response = Encoding.ASCII.GetString(buffer, 0, num_bytes);
                return response;
            }

        }
    }


    [JsonSerializable(typeof(ControlsUpdate))]
    [JsonSerializable(typeof(TelemetryUpdate))]
    internal partial class AppJsonContext : JsonSerializerContext { }


}

namespace Messaging
{
    public class ControlsUpdate
    {
        public double Throttle { get; set; } = 0;
        public double ElevatorPitch { get; set; } = 0;
        public ControlsUpdate(double newThrottle, double newElevatorPitch)
        {
            Throttle = newThrottle;
            ElevatorPitch = newElevatorPitch;
        }
    }

    public class TelemetryUpdate
    {
        public double Altitude { get; set; } = 0;
        public double Speed { get; set; } = 0;
        public double VerticalSpeed { get; set; } = 0;
        public double Pitch { get; set; } = 0;
        public int WarningCode { get; set; } = 0;
        public double Throttle { get; set; } = 0;

        public double ElevatorPitch { get; set; } = 0;

        public TelemetryUpdate(double altitude, double speed, double verticalSpeed, double pitch, int warningCode, double throttle, double elevatorPitch)
        {
            Altitude = altitude;
            Speed = speed;
            VerticalSpeed = verticalSpeed;
            Pitch = pitch;
            WarningCode = warningCode;
            Throttle = throttle;
            ElevatorPitch = elevatorPitch;
        }
    }
}
