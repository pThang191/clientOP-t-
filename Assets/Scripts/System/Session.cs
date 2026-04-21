using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UIScripts.SystemUI;
public class Session : ISession {

    public static int count;
    [Header("Status")]
    private string host;
    private int port;
    private IMessageHandler messageHandler;
    private sbyte[] key = null;
    private sbyte curR;
    private sbyte curW;
    protected static Session instance = new Session();
    [Header("Connect")]
    private TcpClient client;
    private NetworkStream networkStream;
    private BinaryReader reader;
    private BinaryWriter writer;
    public bool getKeyComplete = false;
    public static bool connected;
    public static bool connecting;
    public int Status;
    public static Thread initThread;
    public MessageCollector HandlerMsg { get; set; }
    public Sender HandlerSender { get; set; }
    public static Session gI() {
        if (instance == null) {
            instance = new Session();
        }
        return instance;
    }
    public void SetHandler(IMessageHandler msgHandler) {
        messageHandler = msgHandler;
    }
    public void Connect(string host, int port) {
        if (!connected && !connecting) {
            this.host = host;
            this.port = port;
            Close();
            getKeyComplete = false;
            initThread = new Thread(NetworkInit) {
                IsBackground = true,
                Priority = System.Threading.ThreadPriority.Highest
            };
            initThread.Start();
        }
    }
    private void NetworkInit() {
        connecting = true;
        connected = true;
        DoConnect(host, port);
    }

    private void DoConnect(string host, int port) {
        try {
            client = new TcpClient();
            //client.Connect("202.92.6.200", 14446);

            client.Connect("192.168.0.103", 14446);

            //client.Connect("172.23.143.234", 14445);


            if (client.Connected) {
                networkStream = client.GetStream();
                reader = new BinaryReader(networkStream, new UTF8Encoding());
                writer = new BinaryWriter(networkStream, new UTF8Encoding());
                connecting = false;
                HandlerSender = new Sender(this);
                HandlerMsg = new MessageCollector(this);
                HandlerSender.Start();
                HandlerMsg.Start();
                Send(new Message(Main.main.Bundle));
                Status = 2;
                count = 0;
                connected = true;
                messageHandler.OnConnectOK(true);
            } else {
                Close();
            }
        } catch {
            messageHandler.OnDisconnected(true);
            Close();
        }

    }

   
    public bool IsConnected() {
        return connected && client.Connected;
    }

    public void SendMessage(Message message) {
        HandlerSender.AddMessage(message);
    }
    private void Send(Message m) {
        if (m == null || !client.Connected)
            return;
        if(m.Command != 9)
        {
            MainLog.LogWarning("Gửi key:", m.Command.ToString(), ReadColor.Lime);
        }
        if (m.Command != -91)
            try {
                if (getKeyComplete) {
                    short value = WriteKey(m.Command);
                    writer.Write(value);
                } else {
                    writer.Write(m.Command);
                }
                sbyte[] data = m.GetData();
                if (data != null) {
                    int num = data.Length;
                    if (getKeyComplete) {
                        int num2 = WriteKey((sbyte)(num >> 8));
                        writer.Write((sbyte)num2);
                        int num3 = WriteKey((sbyte)(num & 0xFF));
                        writer.Write((sbyte)num3);
                    } else {
                        writer.Write((ushort)num);
                    }
                    if (getKeyComplete) {
                        for (int i = 0; i < data.Length; i++) {
                            sbyte value2 = WriteKey(data[i]);
                            writer.Write(value2);
                        }
                    }
                } else {
                    if (getKeyComplete) {
                        int num4 = 0;
                        int num5 = WriteKey((sbyte)(num4 >> 8));
                        writer.Write((sbyte)num5);
                        int num6 = WriteKey((sbyte)(num4 & 0xFF));
                        writer.Write((sbyte)num6);
                    } else {
                        writer.Write((ushort)0);
                    }
                }
                writer.Flush();
            } catch {
            }
    }
    public sbyte WriteKey(short b) {
        sbyte[] array = key;
        sbyte num = curW;
        curW = (sbyte)(num + 1);
        sbyte result = (sbyte)((array[num] & 0x7C) ^ (b & 0xFF));
        if (curW >= key.Length) {
            curW %= (sbyte)key.Length;
        }
        return result;
    }
    public void DoUpdate() {
        if (IsConnected())
            count = 0;
        else {
            count++;
            if (count is 1) {
                if (!GameController.HasInstance)
                    return;
                GameController.Instance.ActiveDisConncet();
                Close();
            }
            if (Status is 0 or 4 && count > 500) {
                GameServer.gI().Init();
                count = 2;
            }
        }
    }

    public void Close() {
        CleanNetwork();
    }

    public void CleanNetwork() {
        key = null;
        curR = 0;
        curW = 0;
        try {
            connected = false;
            connecting = false;
            if (client != null) {
                client.Close();
                client = null;
            }
            if (networkStream != null) {
                networkStream.Close();
                networkStream = null;
            }
            if (writer != null) {
                writer.Close();
                writer = null;
            }
            if (reader != null) {
                reader.Close();
                reader = null;
            }
            if (initThread != null) {
                initThread.Abort();
            }
            initThread = null;
            if (initThread != null) {
                initThread.Abort();
            }
            initThread = null;
            messageHandler.OnDisconnected(true);
            HandlerMsg = null;
            HandlerSender = null;
        } catch (Exception) {
        }
    }
    private void GetKey(Message message) {
        try {
            sbyte b = message.readSByte();
            key = new sbyte[b];
            for (int i = 0; i < b; i++) {
                key[i] = message.readSByte();
            }
            for (int j = 0; j < key.Length - 1; j++) {
                ref sbyte reference = ref key[j + 1];
                reference ^= key[j];
            }
            getKeyComplete = true;
        } catch (Exception) {

        }
    }
    public sbyte readKey(short b) {
        sbyte[] array = key;
        sbyte num = curR;
        curR = (sbyte)(num + 1);
        sbyte result = (sbyte)((array[num] & 0x7C) ^ (b & 0xFF));
        if (curR >= key.Length) {
            curR %= (sbyte)key.Length;
        }
        return result;
    }
    public void Dispose() {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool readerposing) {
        Close();
    }

    public class Sender {
        private readonly ConcurrentQueue<Message> sendingMessages = new();
        private readonly Thread handlerThread;
        private readonly ManualResetEventSlim hasMessage = new(false);
        private readonly CancellationTokenSource cancellation = new();

        private readonly Session session;

        public Sender(Session session) {
            this.session = session;

            handlerThread = new Thread(() => Run(cancellation.Token)) {
                IsBackground = true,
                Name = "SenderThread"
            };
        }

        public void AddMessage(Message message) {
            if (message == null)
                return;
            sendingMessages.Enqueue(message);
            hasMessage.Set(); 
        }

        public void Start() {
            handlerThread.Start();
        }

        public void Stop() {
            cancellation.Cancel();
            hasMessage.Set(); 
            handlerThread.Join();
            sendingMessages.Clear();
        }

        private void Run(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    hasMessage.Wait(token); 
                    hasMessage.Reset();

                    if (session.getKeyComplete)
                    {
                        while (sendingMessages.TryDequeue(out var message))
                        {
                            session.Send(message);
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                MainLog.LogError("[Sender] Stopped by cancellation.","",ReadColor.Red);
            }
            catch (Exception ex)
            {
                MainLog.LogError($"[Sender] Error:",$" {ex.ToString()}",ReadColor.Red);
            }
            finally
            {
                sendingMessages.Clear();
            }
        }
    }
    public class MessageCollector {
        private readonly Thread _handlerThread;
        private volatile bool _running = true;

        public MessageCollector(Session session) {
            _handlerThread = new Thread(() => Run(session)) {
                IsBackground = true 
            };
        }

        public void Start() => _handlerThread.Start();

        public void Stop() {
            _running = false;
            _handlerThread.Join();
        }

        private void Run(Session session) {
            try {
                while (_running && session.IsConnected()) {
                    var message = ReadMessage(session);
                    if (message == null)
                        break;

                    try {
                        ProcessMessage(session, message);
                    } catch (Exception ex) {
                        MainLog.LogError("ProcessMessage", ex.ToString(), Color.red.ToString());
                    }

                    Thread.Sleep(1); 
                }
            } catch (Exception ex) {
                MainLog.LogError("Run Exception", ex.ToString(), Color.red.ToString());
            } finally {
                session.Status = 0;
                session.CleanNetwork();
            }
        }

        private void ProcessMessage(Session session, Message message) {
            switch (message.Command) {
                case -273:
                    session.GetKey(message);
                    break;
                case 9:
                    session.messageHandler?.OnReceiveMessage(message);
                    break;
                default:
                    MainThreadDispatcher.Enqueue(() => session.messageHandler?.OnReceiveMessage(message));
                    break;
            }
        }

        private Message ReadMessage(Session session) {
            try {
                short cmd = session.reader.ReadInt16();
                if (session.getKeyComplete)
                    cmd = session.readKey(cmd);

                int high = session.reader.ReadSByte();
                int low = session.reader.ReadSByte();

                if (session.getKeyComplete) {
                    high = session.readKey((sbyte)high);
                    low = session.readKey((sbyte)low);
                }

                int length = ((high & 0xFF) << 8) | (low & 0xFF);
                if (length < 0 || length > 65535)
                    throw new InvalidDataException($"Invalid length: {length}");

                byte[] raw = session.reader.ReadBytes(length);
                sbyte[] payload = new sbyte[length];
                Buffer.BlockCopy(raw, 0, payload, 0, length);

                if (session.getKeyComplete) {
                    for (int i = 0; i < payload.Length; i++)
                        payload[i] = session.readKey(payload[i]);
                }

                return new Message(cmd, payload);
            } catch (Exception ex) {
                MainLog.LogError("ReadMessage", ex.ToString(), ReadColor.Red);
                return null;
            }
        }
    }
}