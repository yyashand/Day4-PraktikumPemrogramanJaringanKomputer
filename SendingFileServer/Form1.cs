using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace FileTransferServer
{
    public partial class Form1 : Form
    {
        private TcpListener listener;
        private Thread serverThread;

        public Form1()
        {
            InitializeComponent();
            StartServer();
        }

        private void StartServer()
        {
            serverThread = new Thread(() =>
            {
                try
                {
                    Invoke(new Action(() => listBox1.Items.Add("Server berjalan...")));

                    listener = new TcpListener(IPAddress.Any, 8080);
                    listener.Start();

                    while (true)
                    {
                        TcpClient client = listener.AcceptTcpClient();
                        Invoke(new Action(() =>
                            listBox1.Items.Add("Client terhubung: " + client.Client.RemoteEndPoint)));

                        NetworkStream ns = client.GetStream();
                        using (FileStream fs = new FileStream("upload.txt", FileMode.Create, FileAccess.Write))
                        {
                            byte[] buffer = new byte[1024];
                            int bytesRead;
                            while ((bytesRead = ns.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                fs.Write(buffer, 0, bytesRead);
                            }
                        }

                        Invoke(new Action(() =>
                            listBox1.Items.Add("File berhasil diterima -> upload.txt")));

                        client.Close();
                    }
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() => listBox1.Items.Add("Error: " + ex.Message)));
                }
            });

            serverThread.IsBackground = true;
            serverThread.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            listener?.Stop();
            serverThread?.Abort(); 
        }
    }
}
