using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Messaging;

namespace Air_Traffic
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Connect_Click(object sender, EventArgs e)
        {
            Connection();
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


        }

        private void Connection()
        {
            int PORT;
            string IP_ADDRESS;
            IP_ADDRESS = IP_Address.Text;

            PORT = int.Parse(Port.Text);


            TcpClient client = new TcpClient(IP_ADDRESS, PORT);

            NetworkStream stream = client.GetStream();


        }
    }
    // Class
    namespace Messaging
    {
        public class ControlsUpdate
        {

            public double Throttle { get; set; } = 0;
            public double Elevator_Pitch { get; set; } = 0;


            public ControlsUpdate(double newThrottle, double newElevatorPitch)
            {
                Throttle = newThrottle;
                Elevator_Pitch = newElevatorPitch;
            }
        }

    }


}