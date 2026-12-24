using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Lab_2_DotsGame
{
    internal class GameServer
    {
        private TcpListener listener;
        private Thread listenThread;
        private bool isRunning;
        private ListBox eventsListBox;

        private List<TcpClient> clients = new List<TcpClient>();

        public GameServer(ListBox lst)
        {
            eventsListBox = lst;
        }

        public void StartServer(string ip, int port)
        {
            try
            {
                IPAddress address = IPAddress.Parse(ip);
                listener = new TcpListener(address, port);
                listener.Start();
                isRunning = true;

                Log($"Server started on {ip}:{port}");

                listenThread = new Thread(ListenForClients);
                listenThread.IsBackground = true;
                listenThread.Start();
            }
            catch (Exception ex)
            {
                Log($"Error starting server: {ex.Message}");
            }
        }

        private void ListenForClients()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    lock (clients) { clients.Add(client); }
                    Log($"Client connected: {client.Client.RemoteEndPoint}");
                    Thread clientThread = new Thread(HandleClientComm);
                    clientThread.IsBackground = true;
                    clientThread.Start(client);
                }
                catch (SocketException)
                {
                }
                catch (Exception ex)
                {
                    Log($"Listen error: {ex.Message}");
                }
            }
        }

        private void HandleClientComm(object clientObj)
        {
            TcpClient client = (TcpClient)clientObj;
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead;

            try
            {
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Log($"Received: {message}");

                    try
                    {
                        if (message.StartsWith("SYS:"))
                        {
                            string command = message.Substring(4);
                            Form1 form = (Form1)Application.OpenForms[0];
                            form.Invoke(new Action(() => form.HandleSystemMessage(command)));

                            continue;
                        }
                        if (message.Trim() == "SYS:REQUEST_STATE")
                        {
                            Form1 form = (Form1)Application.OpenForms[0];
                            form.Invoke(new Action(() =>
                            {
                                string state = form.GetStateString();
                                BroadcastMessage(state);
                            }));
                            continue;
                        }

                        string[] parts = message.Split(',');
                        if (parts.Length == 3 &&
                            int.TryParse(parts[0], out int x) &&
                            int.TryParse(parts[1], out int y) &&
                            int.TryParse(parts[2], out int playerIndex))
                        {
                            Form1 form = (Form1)Application.OpenForms[0];
                            form.Invoke(new Action(() =>
                            {
                                form.MakeMove(new System.Drawing.Point(x, y), playerIndex);
                            }));
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"Handle message error: {ex.Message}");
                    }
                    BroadcastMessage(message + "\n");
                    BroadcastMessage(message);
                }
            }
            catch (Exception)
            {
                Log("Client disconnected");
            }
            finally
            {
                lock (clients) { clients.Remove(client); }
                client.Close();
            }
        }

        public void BroadcastMessage(string message)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                lock (clients)
                {
                    foreach (var c in clients)
                    {
                        try
                        {
                            NetworkStream stream = c.GetStream();
                            if (stream.CanWrite)
                                stream.Write(data, 0, data.Length);
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Broadcast error: {ex.Message}");
            }
        }

        public void StopServer()
        {
            isRunning = false;
            try
            {
                listener?.Stop();
                lock (clients)
                {
                    foreach (var c in clients) c.Close();
                    clients.Clear();
                }
            }
            catch { }
            Log("Server stopped");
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