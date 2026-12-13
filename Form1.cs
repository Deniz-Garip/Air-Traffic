using Messaging;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace Air_Traffic
{
    public delegate void ControlsUpdateHandler(ControlsUpdate update);
    public delegate void TelemetryUpdateHandler(TelemetryUpdate telemetry);
    public delegate void WarningHandler(string message);
    public partial class Form1 : Form
    {
        private RemoteFlightController connect = new RemoteFlightController();



        private bool found = true;
        private bool connected = false;
        List<string> name = new List<string>();
        private TelemetryUpdate lastTelemetry; 

        public Form1()
        {
            InitializeComponent();
            conection(connected);
            connect.TelemetryReceived += new TelemetryUpdateHandler(ShowMessage);
            connect.WarningReceived += new WarningHandler(ShowWarning);
            connect.ControlsSent += new ControlsUpdateHandler(ShowSentControls);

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
                connect.StartListening();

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
            connect.SendControls(throttle, pitch);

        }

        private void ShowWarning(string message) 
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new WarningHandler(ShowWarning), new object[] { message });
                return;
            }

            lblWarning_Code.Text = message;

        }


        private void ShowMessage(Messaging.TelemetryUpdate data)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new TelemetryUpdateHandler(ShowMessage), new object[] { data });
                return;
            }

            lastTelemetry = data;

            Altitude_textBox.Text = data.Altitude.ToString();
            Speed_textBox.Text = data.Speed.ToString();
            Vertical_textBox.Text = data.VerticalSpeed.ToString();
            Pitch_textBox.Text = data.Pitch.ToString();
            Waring_Code_textBox.Text = data.WarningCode.ToString();
            Throttle_textBox.Text = data.Throttle.ToString();
            Elevator_Pitch_textBox.Text = data.ElevatorPitch.ToString();

            if (data.WarningCode == 0)
            {
                lblWarning_Code.Text = "";
            }
        }
        private void ShowSentControls(ControlsUpdate update) 
        {
            Data_Tabel.Rows.Insert(0);

            if (!name.Contains("Date"))
                Data_Tabel.Rows[0].Cells["Table_Date"].Value = DateTime.Now;

            if (!name.Contains("Throttle"))
                Data_Tabel.Rows[0].Cells["Table_Throttle"].Value = update.Throttle;

            if (!name.Contains("Elevator_Pitch"))
                Data_Tabel.Rows[0].Cells["Table_Elevator_Pitch"].Value = update.ElevatorPitch;

            if (!name.Contains("Altitude"))
                Data_Tabel.Rows[0].Cells["Table_Altitude"].Value = lastTelemetry.Altitude;

            if (!name.Contains("Speed"))
                Data_Tabel.Rows[0].Cells["Table_Speed"].Value = lastTelemetry.Speed;

            if (!name.Contains("Pitch"))
                Data_Tabel.Rows[0].Cells["Table_Pitch"].Value = lastTelemetry.Pitch;

            if (!name.Contains("Vertical_Speed"))
                Data_Tabel.Rows[0].Cells["Table_Vertical_Speed"].Value = lastTelemetry.VerticalSpeed;

            if (!name.Contains("Warning_Code"))
                Data_Tabel.Rows[0].Cells["Table_Warning_Code"].Value = lastTelemetry.WarningCode;
        }

        private void throttleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;

            string columnName = tabel.Name.Replace("Delete_", "Table_");


            if (!Data_Tabel.Columns.Contains(columnName))
            {
                MessageBox.Show("This column has already been removed.");
                return;
            }


            switch (tabel.Name)
            {
                case "Delete_Throttle":

                    Data_Tabel.Columns.Remove("Table_Throttle");

                    name.Add("Throttle");
                    break;

                case "Delete_Elevator_Pitch":
                    Data_Tabel.Columns.Remove("Table_Elevator_Pitch");
                    name.Add("Elevator_Pitch");
                    break;
                case "Delete_Altitude":
                    Data_Tabel.Columns.Remove("Table_Altitude");
                    name.Add("Altitude");
                    break;
                case "Delete_Speed":
                    Data_Tabel.Columns.Remove("Table_Speed");
                    name.Add("Speed");
                    break;
                case "Delete_Vertical_Speed":
                    Data_Tabel.Columns.Remove("Table_Vertical_Speed");
                    name.Add("Vertical_Speed");
                    break;
                case "Delete_Pitch":
                    Data_Tabel.Columns.Remove("Table_Pitch");
                    name.Add("Pitch");
                    break;
                case "Delete_Warning_Code":
                    Data_Tabel.Columns.Remove("Table_Warning_Code");
                    name.Add("Warning_Code");
                    break;
                case "Delete_Date":
                    Data_Tabel.Columns.Remove("Table_Date");
                    name.Add("Date");
                    break;
            }
        }

        private void throttleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem tabel = (ToolStripMenuItem)sender;
            string columnName = tabel.Name.Replace("Add_", "Table_");

            if (Data_Tabel.Columns.Contains(columnName))
            {
                MessageBox.Show("Column already exists.");
                return;
            }
            switch (tabel.Name)
            {
                case "Add_Throttle":
                    Data_Tabel.Columns.Add("Table_Throttle", "Throttle");
                    name.Remove("Throttle");
                    break;
                case "Add_Elevator_Pitch":
                    Data_Tabel.Columns.Add("Table_Elevator_Pitch", "Elevator Pitch");
                    name.Remove("Elevator_Pitch");
                    break;
                case "Add_Altitude":
                    Data_Tabel.Columns.Add("Table_Altitude", "Altitude");
                    name.Remove("Altitude");
                    break;
                case "Add_Speed":
                    Data_Tabel.Columns.Add("Table_Speed", "Speed");
                    name.Remove("Speed");
                    break;
                case "Add_Vertical_Speed":
                    Data_Tabel.Columns.Add("Table_Vertical_Speed", "Vertical Speed");
                    name.Remove("Vertical_Speed");
                    break;
                case "Add_Pitch":
                    Data_Tabel.Columns.Add("Table_Pitch", "Pitch");
                    name.Remove("Pitch");
                    break;
                case "Add_Date":
                    Data_Tabel.Columns.Add("Table_Date", "Date");
                    name.Remove("Date");
                    break;
                case "Add_Warning_Code":
                    Data_Tabel.Columns.Add("Table_Warning_Code", "Warning Code");
                    name.Remove("Warning_Code");
                    break;

            }

        }

        private void guideToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form2 f2 = new Form2();
            f2.Show();


        }

        private void Close_the_program_Click(object sender, EventArgs e)
        {
            this.Close();

        }


    }



    public class RemoteFlightController
    {
        public event ControlsUpdateHandler ControlsSent;
        public event TelemetryUpdateHandler TelemetryReceived;
        public event WarningHandler WarningReceived;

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
          
            byte[] data = Encoding.ASCII.GetBytes(message);
            stream.Write(data, 0, data.Length);
        }

        public void SendControls(double throttle, double pitch) 
        {
            ControlsUpdate update = new ControlsUpdate(throttle, pitch);
            string json = JsonSerializer.Serialize(update, AppJsonContext.Default.ControlsUpdate);
            Send(json);

            ControlsSent.Invoke(update);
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

        public void StartListening()
        {
            Thread listeningThread = new Thread(ListenLoop);
            listeningThread.IsBackground = true;
            listeningThread.Start();
        }

        private void ListenLoop() //bakcagim
        {
            while (true)
            {
                string response = Listen();

                TelemetryUpdate telemetryUpdate = JsonSerializer.Deserialize(response, AppJsonContext.Default.TelemetryUpdate);

                // I will check
                TelemetryReceived.Invoke(telemetryUpdate);

                if (telemetryUpdate.WarningCode == 1)         
                {
                    WarningReceived.Invoke("Low altitude: below 1000 ft. Climb above 1000 ft.");
                }
                else if (telemetryUpdate.WarningCode == 2)
                {
                    WarningReceived.Invoke("Stall risk: pitch > 25° and speed < 200 knots. Increase throttle or lower the nose.");
                }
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
