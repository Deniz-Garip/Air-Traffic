using System.Text;
using System.Net;
using System.Net.Sockets;

namespace Air_Traffic
{
    public partial class Form1 : Form
    {
        const int port = 1000;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        TcpClient client = new TcpClient("127.0.0.1", port);

        NetworkStream stream = client.GetStream();

        string message = "Hello, Server!";

        byte[] data = Encoding.ASCII.GetBytes(message);
        stream.Write(data, 0, data.Length);


        byte[] buffer = new byte[256];

        
        int num_bytes = stream.Read(buffer, 0, 256);

        string response = Encoding.ASCII.GetString(buffer, 0, num_bytes);

        Console.WriteLine("Received message: " + response);
    }
}
