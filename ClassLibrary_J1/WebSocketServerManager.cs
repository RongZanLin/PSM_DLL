using Fleck;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;

namespace ClassLibrary_J1
{
    public class WebSocketServerManager: IDisposable
    {
        private WebSocketServer server;
        private Dictionary<string, IWebSocketConnection> clients = new Dictionary<string, IWebSocketConnection>();
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private bool _disposed = false;
        public void Start(int port = 8181)
        {
            server = new WebSocketServer($"ws://0.0.0.0:{port}");
            server.Start(socket =>
            {
                socket.OnOpen = () =>
                {
                    string clientId = Guid.NewGuid().ToString();

                    // 儲存在 dictionary 裡
                    clients[clientId] = socket;

                    Console.WriteLine($"Client connected: {clientId}");
                    socket.Send("YourClientId:" + clientId);
                };

                socket.OnClose = () =>
                {
                    string idToRemove = null;
                    foreach (var kvp in clients)
                    {
                        if (kvp.Value == socket)
                        {
                            idToRemove = kvp.Key;
                            break;
                        }
                    }
                    if (idToRemove != null) clients.Remove(idToRemove);

                    Console.WriteLine($"Client disconnected");
                };
                socket.OnMessage = message =>
                {
                    logger.Info("websocket收到訊息");
                    logger.Info(message);
                    try
                    {
                        var data = JsonConvert.DeserializeObject<MessageData>(message);

                        if (!string.IsNullOrEmpty(data.Target))
                        {
                            SendMessageToClient(data.Target, data.Message);
                        }
                        else
                        {
                            BroadcastMessage(data.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.Info(ex.Message);
                        socket.Send("Echo: " + message);
                    }
                };
            });

            Console.WriteLine("WebSocket Server started at port " + port);
        }
        public void BroadcastMessage(string message)
        {
            foreach (var client in clients.Values)
            {
                //client.Send(message);
                if (client.IsAvailable)
                    client.Send(message);
            }
        }
        public void RemoveClient(string clientId)
        {
            if (clients.ContainsKey(clientId) && clients[clientId].IsAvailable)
            {
                clients[clientId].Close();
            }
        }
        public void SendMessageToClient(string clientId, string message)
        {
            if (clients.ContainsKey(clientId) && clients[clientId].IsAvailable)
            {
                clients[clientId].Send(message);
            }
        }
        public void Stop()
        {
            server.Dispose();
        }

        public void Dispose()
        {
            server.Dispose();
        }

        private class MessageData
        {
            public string Target { get; set; }
            public string Message { get; set; }
        }
    }
}
