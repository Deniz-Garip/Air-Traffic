using Messaging;
using Microsoft.VisualBasic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Air_Traffic
{
    public partial class Form1 : Form
    {
        private Connections connect = new Connections();

        bool found = true;
        public Form1()
        {
            InitializeComponent();
            conection(false);
        
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void Connect_Click(object sender, EventArgs e)
        {

            Button button = (Button)sender;

            if (found)
            {
                int PORT = int.Parse(Port.Text);
                string ip = IP_Address.Text;

                connect.Connect(ip, PORT);
                conection(true);
                StartListening(); 


            }
            else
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
                label6.Text = number + "%";
            }
            else if (trackBar == Elevator_Pitch)
            {

                double num = Elevator_Pitch.Value;
                label7.Text = num + "%";
            }

            SendControls();

        }
        private void conection(bool connect)
        {
            if (connect)
            {
                Connect_Statu.Text = "Connected";
                found = false;
                Connect.Cursor = Cursors.No;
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
                Disconnect.Cursor = Cursors.No;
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

        private void take_data()
        {
            // double altitude = Altitude.Value;
            // double airSpeed = Air_Speed.Value;
            // double verticalSpeed = Vertical_Speed.Value;
            // double pitchAngle = Pitch_Angle.Value;
            string warning = groupBox4.Text;
        }

        private void StartListening()
        {
            Thread listeningThread = new Thread(ShowMessage);
            listeningThread.IsBackground = true;
            listeningThread.Start();
        }

        private void ShowMessage( )
        {
            while (true)
            {
                string text = connect.Listen();

                label15.Text = text;
            }
           
        }

    }
    public class Connections
    {


        private TcpClient client;
        private NetworkStream stream;


        public void Connect(string ip, int port)
        {
            
                client = new TcpClient(ip, port);
             stream = client.GetStream();
        



        }

         public void  disconnect()
        {
            
            client.Close();
        }

        public void Send(string message)
        {
         
            byte[] data = Encoding.ASCII.GetBytes(message);
             stream.Write(data, 0, data.Length);
        }

        public  string Listen()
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

  
    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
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
        // public double Altitude { get; set; } = 0;
        // public double Air_Speed { get; set; } = 0;
        //public double Vertical_Speed { get; set; } = 0;
        // public double Pitch_Angle { get; set; } = 0;
        public string Warning { get; set; } = "";


        //double newAltitude, double newAirSpeed, double newVerticalSpeed, double newPitchAngle,
        public TelemetryUpdate( string newWarning)
        {
            // Altitude = newAltitude;
            // Air_Speed = newAirSpeed;
            //  Vertical_Speed = newVerticalSpeed;
            //  Pitch_Angle = newPitchAngle;
            Warning = newWarning;
        }
    }
}
