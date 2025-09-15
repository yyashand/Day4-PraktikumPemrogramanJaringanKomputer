using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace FileTransferClient
{
    public partial class Form : System.Windows.Forms.Form
    {
        public Form()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                }
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string serverIP = txtServerIP.Text.Trim();
            string filePath = txtFilePath.Text.Trim();

            if (!File.Exists(filePath))
            {
                listBox1.Items.Add("File tidak ditemukan!");
                return;
            }

            try
            {
                byte[] fileBytes = File.ReadAllBytes(filePath);

                TcpClient client = new TcpClient(serverIP, 8080);
                NetworkStream ns = client.GetStream();

                listBox1.Items.Add("Sedang mengirim file...");
                ns.Write(fileBytes, 0, fileBytes.Length);
                ns.Close();
                client.Close();

                listBox1.Items.Add("File berhasil dikirim!");
            }
            catch (Exception ex)
            {
                listBox1.Items.Add("Error: " + ex.Message);
            }
        }
    }
}
