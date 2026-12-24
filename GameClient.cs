using System;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab_2_DotsGame
{
    internal class GameClient
    {
        private TcpClient client;
        private NetworkStream stream;
        private Thread listenThread;
        private ListBox eventsListBox;

        public GameClient(ListBox lst)
        {
            eventsListBox = lst;
        }

        public void Connect(string ip, int port)
        {
            try
            {
                client = new TcpClient();
                client.Connect(ip, port);
                stream = client.GetStream();
                Log($"Connected to server {ip}:{port}");

                listenThread = new Thread(ListenForMessages);
                listenThread.IsBackground = true;
                listenThread.Start();
            }
            catch (Exception ex)
            {
                Log($"Connection error: {ex.Message}");
            }
        }

        private void ListenForMessages()
        {
            byte[] buffer = new byte[1024];
            int bytesRead;

            try
            {
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    foreach (var raw in message.Split('\n'))
                    {
                        var msg = raw.Trim();
                        if (string.IsNullOrEmpty(msg)) continue;

                        Log($"Server says: {msg}");
                        if (msg.StartsWith("SYS:"))
                        {
                            string command = msg.Substring(4);
                            Form1 form = (Form1)Application.OpenForms[0];
                            form.Invoke(new Action(() => form.HandleSystemMessage(command)));
                            continue;
                        }

                        try
                        {
                            string[] parts = msg.Split(',');
                            if (parts.Length == 3 &&
                                int.TryParse(parts[0], out int x) &&
                                int.TryParse(parts[1], out int y) &&
                                int.TryParse(parts[2], out int playerIndex))
                            {
                                Form1 form = (Form1)Application.OpenForms[0];
                                form.Invoke(new Action(() => form.MakeMove(new Point(x, y), playerIndex)));
                            }
                        }
                        catch (Exception ex)
                        {
                            Log($"Message handler error: {ex.Message}");
                        }
                    }

                    try
                    {
                        string[] parts = message.Split(',');
                        if (parts.Length == 3 &&
                            int.TryParse(parts[0], out int x) &&
                            int.TryParse(parts[1], out int y) &&
                            int.TryParse(parts[2], out int playerIndex))
                        {
                            Form1 form = (Form1)Application.OpenForms[0];
                            form.Invoke(new Action(() =>
                            {
                                form.MakeMove(new Point(x, y), playerIndex);
                            }));
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"Message handler error: {ex.Message}");
                    }
                }
            }
            catch (Exception)
            {
                Log("Disconnected from server");
            }
        }

        public void SendMessage(string text)
        {
            try
            {
                if (stream == null) return;
                byte[] data = Encoding.UTF8.GetBytes(text + "\n");
                stream.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                Log($"Send error: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            try
            {
                client?.Close();
            }
            catch { }
            Log("Disconnected");
        }

        private void Log(string message)
        {
            if (eventsListBox.InvokeRequired)
                eventsListBox.Invoke(new Action(() => eventsListBox.Items.Add(message)));
            else
                eventsListBox.Items.Add(message);
        }
    }
}