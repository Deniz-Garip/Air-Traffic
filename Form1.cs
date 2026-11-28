using Messaging;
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
        private Connections cont = new Connections();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Connect_Click(object sender, EventArgs e)
        {
            int PORT = int.Parse(Port.Text);
            string ip = IP_Address.Text;
            cont.Connect(ip, PORT);
        }

        private void Throttle_Scroll(object sender, EventArgs e)
        {
            TrackBar trackBar = (TrackBar)sender;

            if (trackBar == Throttle)
            {
                var number = Throttle.Value;
                label6.Text = number + "%";
            }
            else if (trackBar == Elevator_Pitch)
            {

                var num = Elevator_Pitch.Value;
                label7.Text = num + "%";
            }

            SendControls();

        }

        private void SendControls()
        {
          

            double throttle = Throttle.Value;
            double pitch = Elevator_Pitch.Value;

            ControlsUpdate update = new ControlsUpdate(throttle, pitch);
            string json = JsonSerializer.Serialize(update, AppJsonContext.Default.ControlsUpdate);
            cont.Send(json);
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

        public void Send(string message)
        {
         
            byte[] data = Encoding.ASCII.GetBytes(message);
             stream.Write(data, 0, data.Length);
        }
    }

  
    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(ControlsUpdate))]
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
       
    }
}
