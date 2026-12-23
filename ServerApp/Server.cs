using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp
{
    public class Server
    {
        private Socket serverSocket;
        private List<ClientHandler> handlers = new List<ClientHandler>();
        private bool isRunning = false;

        public Server()
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }
        public void Listen()
        {
            serverSocket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9999));
            serverSocket.Listen();

        }
        public void Start()
        {
            isRunning = true;
            try
            {
                while (isRunning)
                {

                    Socket clientSocket = serverSocket.Accept();
                    ClientHandler handler = new ClientHandler(clientSocket);
                    handlers.Add(handler);
                    Thread thread = new Thread(handler.Handle);
                    thread.IsBackground = true;
                    thread.Start();
                }
            }
            catch (SocketException ex)
            {
                Debug.WriteLine(">>>" + ex.Message);
            }
        }
        public void Stop()
        {
            isRunning = false;
            List<ClientHandler> copy = new List<ClientHandler>(handlers);

            foreach (ClientHandler handler in copy)
            {
                handler.CloseSocket();
            }
            handlers.Clear();
            try
            {
                serverSocket.Shutdown(SocketShutdown.Both);
            }
            catch
            {

            }
            serverSocket.Close();
        }
        private object _lock = new object();

        internal void RemoveClient(ClientHandler clientHandler)
        {
            lock (_lock)
            {
                handlers.Remove(clientHandler);
            }
        }
    }
}
