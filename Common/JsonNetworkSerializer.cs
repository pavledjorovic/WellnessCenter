using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Common
{
    public class JsonNetworkSerializer
    {
        private readonly Socket socket;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;
        public JsonNetworkSerializer(Socket socket)
        {
            this.socket = socket;
            stream = new NetworkStream(socket);
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream)
            { AutoFlush = true };
        }
        public void Send(object z)
        {
            writer.WriteLine(JsonSerializer.Serialize(z));
        }
        public T Receive<T>()
        {
            string json = reader.ReadLine();
            return JsonSerializer.Deserialize<T>(json);
        }
        public T ReadType<T>(Object data) where T : class
        {
            return data == null ? null : JsonSerializer.Deserialize<T>((JsonElement)data);
        }
        public void Close()
        {
            stream.Close();
            reader.Close();
            writer.Close();
        }
    }
}

