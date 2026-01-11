using Desktop.Robot.Extensions;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.IO;
using System.Linq.Expressions;
using System.Media;
using System.Net;
using System.Net.Http.Json;
using System.Net.Quic;
using System.Net.Security;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml;

namespace UnityMessage
{
    public partial class Form1 : Form
    {
        Socket Clientsock;
        public Form1()
        {
            InitializeComponent();
        }
        public int ClickWindow(Process p)
        {
            Desktop.Robot.Robot WM_Char = new Desktop.Robot.Robot();
            WM_Char.MouseMove(int.Parse(p.MainWindowHandle.ToString()), int.Parse(p.MainWindowHandle.ToString()));
            WM_Char.Click();
            webView22.ExecuteScriptAsync(ClickWindow(p).ToString());

            return 0;

        }
        public string PostBufferMsg()
        {
            foreach (Process p in ClientHabboProcs)
            {
                Desktop.Robot.Robot WM_Char = new Desktop.Robot.Robot();

                byte[] ClickWindowByte = Encoding.ASCII.GetBytes(ClickWindow(p).ToString());


            }
            return PostBufferMsg();
        }
        public WebView2 Browser;
        public Container ContainerHandle;
        public List<HabboClient> Clients = new List<HabboClient>();
        public WebView2 BrowserClient;
        public static Socket Accepted = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        class WindowThreadMemory : Form1
        {
            public int PostMessage()
            {
                Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
                WM_char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                WM_char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
                WM_char.GetMousePosition();
                var Script = "var xhr = new XMLHTTPrequest();";
                base.Browser.ExecuteScriptAsync(Script);

                WM_char.Click();
                return 0;
            }
            public List<HabboClient> ClientFormHandles = new List<HabboClient>();

            public string XHRScript(Socket Client, HttpRequestMessage ScriptPost)
            {

                if (base.Browser.Cursor.Handle != IntPtr.Zero)
                {
                    Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
                    WM_char.MouseMove(MousePosition.X, MousePosition.Y);
                    WM_char.Click();
                    WM_char.GetMousePosition();
                    var Script = "var xhr = new XMLHTTPrequest();";

                    Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    Client.Connect(new IPEndPoint(IPAddress.Parse("69.172.200.161"), 443));

                    if (ScriptPost != null)
                    {

                        Client.Send(Encoding.ASCII.GetBytes(PostMessage().ToString()));

                    }
                    base.Browser.ExecuteScriptAsync(Script);
                }

                return base.Browser.CoreWebView2.ExecuteScriptAsync("document.elementFromPoint(" + PostMessage() + "," + PostMessage() + ";").ToString();

            }
            public static byte[] ScriptMessage { get; set; }
            public string OpenClickEvent()
            {
                try
                {
                    WebRequest GetRequest = (HttpWebRequest)WebRequest.Create("https://pastebin.com/raw/TF9MauVKt");
                    GetRequest.Method = "GET";
                    Stream OBJStreamReader = GetRequest.GetResponse().GetResponseStream();
                    StreamReader SR = new StreamReader(OBJStreamReader);
                    string Result = SR.ReadToEnd().ToString();
                    while (Result != null)
                    {

                        HttpClient WebHttp = new HttpClient();
                        WebHttp.BaseAddress = GetRequest.RequestUri;
                        using (var httpReqMessage = new HttpRequestMessage(HttpMethod.Post, base.Browser.Source))
                        {
                            Socket ClientSock = null;
                            byte[] ContentData = Encoding.UTF8.GetBytes(XHRScript(ClientSock, httpReqMessage));
                            var DataMsg = new StringContent(Encoding.ASCII.GetString(ContentData, 0, ContentData.Length), Encoding.ASCII, "application/json");
                            //lientSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                            var Script_Content = "var dispatchEvent = \"dispatchEvent\"; dispatchEvent=document.createAttribute(dispatchEvent);\r\n\r\nlet event = new MouseEvent(\"click\", {\r\n    bubbles: true,\r\n    cancelable: true,\r\n    clientX: 100,\r\n    clientY: 100\r\n\r\n}); console.log(dispatchEvent);\r\nvar ElementObj = null;\r\nfor(var x =0; x<100;x++){var elem = document.elementFromPoint(x,x); elem.valueOf=dispatchEvent; ElementObj=elem; if(ElementObj=elem){console.log(elem+dispatchEvent+" + DataMsg + ");}console.log(ElementObj+elem)}\r\nvar ev = ElementObj.dispatchEvent(event); for(var x= 0; x<19302;){var oImg=document.createElement(\"image\"); ElementObj.setAttribute(\"dispatchEvent\",dispatchEvent); ElementObj.setAttribute(\"src\",\"http://localhost:30001\"); var imgData=document.appendChild(oImg); var Data = ElementObj.dispatchEvent(null);console.log(\"sending\"+imgData+document.elementFromPoint(x,x)+ev);}";
                            var String_Content = new StringContent(Script_Content, Encoding.UTF8, "application/json");



                            httpReqMessage.Content = new StringContent(XHRScript(ClientSock, httpReqMessage) + Script_Content, Encoding.UTF8, "applcation/json");



                            var Data = XHRScript(ClientSock, httpReqMessage);
                            base.Browser.ExecuteScriptAsync(Data);
                            WebHttp.SendAsync(httpReqMessage).Wait();



                        }
                    }
                }
                catch (Exception ex)
                {
                    HttpClient Client = new HttpClient();

                    Client.BaseAddress = base.Browser.Source;
                    using (var HttpRequestMessage = new HttpRequestMessage(HttpMethod.Post, base.Browser.Source))
                    {


                    }


                }
                return OpenClickEvent();
            }
        }
        public static Socket AcceptedSocket = null;

        public static List<int> Process_IDS = new List<int>();
        public static List<IntPtr> ClientHandles = new List<IntPtr>();

        public string PostMessageAsync(object sender, EventArgs e)
        {
            #region sortBytes
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr Hwnd, IntPtr HwndnewParent);
            SetParent(SendMessage(sender, e), Process.GetCurrentProcess().MainWindowHandle);
            foreach (Process p in ClientProcs)
            {
                using (var BinaryRead = new BinaryReader(new MemoryStream(new byte[] { (byte)p.MainWindowHandle })))
                {
                    byte[] WindowHwnd = Encoding.ASCII.GetBytes(p.MainWindowHandle.ToString());
                    while (WindowHwnd.Length > 0)
                    {
                        for (int i = 0; i < WindowHwnd.Length; i++)
                        {
                            WindowThreadMemory HWnD = new WindowThreadMemory();
                            p.Equals(BinaryRead.Read(Encoding.ASCII.GetBytes((string)HWnD.PostMessage().ToString())));
                            p.Equals(BinaryRead.Read(Encoding.Default.GetBytes((string)HWnD.PostMessage().ToString())));
                            using (var BinaryWriter = new BinaryWriter(new MemoryStream(new byte[] { (byte)p.MainWindowHandle })))
                            {

                                List<byte[]> WindowAarrays = new List<byte[]>();


                                foreach (byte b in Encoding.ASCII.GetBytes(p.MainWindowHandle.ToString()))
                                {
                                    WindowAarrays.Add(new byte[] { (byte)p.Handle });
                                    WindowAarrays.Add(new byte[] { (byte)p.MainWindowHandle });
                                    WindowAarrays.Add(new byte[] { (byte)int.Parse(Encoding.ASCII.GetBytes(p.MainWindowHandle.ToString())) });

                                }
                                foreach (byte[] SelectWindow in WindowAarrays)
                                {
                                    WindowAarrays.Add(new byte[] { (byte)int.Parse(Encoding.Default.GetBytes(p.MainWindowHandle.ToString())) });
                                    for (int Window = 0; Window < SelectWindow.Length; Window++)
                                    {
                                        foreach (byte Windowbyte in Encoding.Default.GetBytes(HWnD.PostMessage().ToString()))
                                        {
                                            byte[] StreamMessage = new byte[] { (byte)int.Parse(Encoding.Default.GetBytes(HWnD.PostMessage().ToString())) };
                                            SelectWindow[i] += StreamMessage[i];
                                            SelectWindow[i].Equals(StreamMessage[i]);
                                        }
                                    }
                                }
                            }
                        }

                    }

                }
                #endregion
            }
            Form1 F = new Form1();
            WindowThreadMemory W = new WindowThreadMemory();
            W.PostMessage();
            W.OpenClickEvent();

            return PostMessageAsync(sender, e);
        }
        public IntPtr SendMessage(object sender, EventArgs e)
        {
            try
            {
                WebRequest HttpReq = (HttpWebRequest)WebRequest.Create("https://www.habboEmulatorNetwork.000webhostapp.com");
                HttpReq.Method = "GET";
                Stream Objstreamreader = HttpReq.GetResponse().GetResponseStream();
                StreamReader SR = new StreamReader(Objstreamreader);
                if (SR.ReadToEnd != null)
                {
                    foreach (Process p in ClientProcs)
                    {
                        PostMessageAsync(sender, e);
                        using (var stream = new MemoryStream(new byte[] { (byte)p.MainWindowHandle }))
                        {
                            byte[] WindowMemoryBuffer = Encoding.Default.GetBytes(p.MainWindowTitle.ToString());
                            BinaryWriter BW = new BinaryWriter(new MemoryStream(WindowMemoryBuffer));
                            byte[] WriteToClient = Encoding.Default.GetBytes(PostMessageAsync(sender, e));
                            foreach (byte b in WriteToClient)
                            {
                                BW.Write(b);
                                BW.Write(WriteToClient);
                                for (int i = 0; i < WindowMemoryBuffer.Length; i++)
                                {
                                    BinaryReader BR = new BinaryReader(new MemoryStream(WindowMemoryBuffer));
                                    BR.Read(WindowMemoryBuffer);
                                    byte[] WindHwnd = new byte[stream.Length];
                                    BR.Read(WindHwnd);



                                }
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                PostMessageAsync(sender, e);
            }
            return SendMessage(sender, e);

        }
        Listener L;
        public string OpenFiles(OpenFileDialog Sync1, OpenFileDialog Sync)
        {

            return Process.Start(Sync1.FileName.ToString()).ToString() + Process.Start(Sync.FileName.ToString()).ToString();


        }
        public List<string> FilePaths = new List<string>();
        public IntPtr PanelHandle { get; set; }
        public List<HabboClient> ClientForms = new List<HabboClient>();
        public IntPtr RecieveMessageAsync(Process p, Socket Accepted)
        {
            HabboClient H = new HabboClient();
            foreach (HabboClient X in ClientForms)
            {
                byte[] Buffer = new byte[] { (byte)(IntPtr)nint.Parse(Encoding.ASCII.GetBytes(p.MainWindowHandle.ToString())), 0x0D, (byte)Accepted.SendBufferSize };
                int Rec = Accepted.Receive(Buffer, 0, Buffer.Length, 0);
                for (int i = 0; i < Rec; i++)
                {

                    switch (Rec)
                    {
                        //int data = Rec;
                        // int Data = 0 + Rec;
                        case 0:
                            {
                                do
                                {
                                    Array.Resize(ref Buffer, Rec);
                                }
                                while (Rec > 0);
                                break;
                            }
                        default:
                            {
                                if (Rec > 0)
                                {
                                    while (p.MainWindowHandle != IntPtr.Zero)
                                    {
                                        Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
                                        WM_char.GetMousePosition();
                                        Array.Resize(ref Buffer, Rec);
                                        string Data = Encoding.ASCII.GetString(Buffer, 0, Rec);
                                        richTextBox1.Text += Data.ToString();
                                        foreach (string Files in FilePaths)
                                        {
                                            var Proc = Process.Start(Files);
                                            SoundPlayer S = new SoundPlayer();
                                            try
                                            {

                                            }
                                            catch (WebException ex)
                                            {

                                            }
                                        }


                                    }
                                }
                            }
                            break;
                    }
                }
            }
            return IntPtr.Zero;


            return H.Cursor.Handle;
        }
        public List<Process> ClientHabboProcs = new List<Process>();
        public IntPtr RecvMsg;
        public string StreamMessage(string msg)
        {
            while (msg.Length > 0)
            {
                Desktop.Robot.Robot wm_char = new Desktop.Robot.Robot();
                wm_char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                wm_char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
                webView21.ExecuteScriptAsync(msg);
                var Msg = new StringContent(msg, Encoding.ASCII, "application/json");
                byte[] Buffer = Encoding.ASCII.GetBytes(Msg.ToString());
                using (var Memstream = new MemoryStream(Buffer))
                {
                    Memstream.Read(Buffer, 0, Buffer.Length);
                    var Bw = new BinaryConverter();
                    try
                    {
                        foreach (Process Proc in ClientHabboProcs)
                        {
                            if (Proc.MainWindowHandle != IntPtr.Zero)
                                foreach (byte b in Buffer)
                                {
                                    while (Proc.MainWindowHandle != IntPtr.Zero)
                                    {
                                        var FSdATA = wm_char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V, Desktop.Robot.Key.Enter);
                                        byte[] PostMsgByte = new byte[] { (byte)int.Parse(FSdATA.ToString()) };
                                        var MsgDat = new StringContent(Encoding.ASCII.GetString(Buffer) + Encoding.ASCII.GetString(PostMsgByte), Encoding.ASCII, "application/json");


                                        while (FSdATA != null)
                                        {
                                            byte[] DecodeInt = Encoding.ASCII.GetBytes(MsgDat.ToString());
                                            AccessFile.Write(DecodeInt, 0, AcceptedHandler);
                                            using (var MemstreamFile = new FileStream(AccessFile.Name, FileMode.Open, FileAccess.ReadWrite))
                                            {
                                                OpenFileDialog ofd = new OpenFileDialog();
                                                ofd.FileName = AccessFile.Name.ToString();
                                                Process[] ClientsWIndows = Process.GetProcessesByName(ofd.FileName);
                                                foreach (Process p in ClientsWIndows)
                                                {
                                                    BinaryWriter bw = new BinaryWriter(new MemoryStream(new byte[] { (byte)p.MainWindowHandle }));
                                                    bw.Write(DecodeInt, int.Parse(p.MainWindowTitle.ToString()), AcceptedHandler);
                                                    StreamWriter sw = new StreamWriter(bw.ToString());
                                                    sw.Write(msg);
                                                    sw.Write(DecodeInt);
                                                    foreach (byte Buf in DecodeInt)
                                                    {

                                                    }





                                                    foreach (byte windowHandle in PostMsgByte)
                                                    {
                                                        byte[] hwnd = Encoding.Default.GetBytes(p.MainWindowHandle.ToString());

                                                        PostIndex(hwnd, PostMsgByte);
                                                        PostIndex(hwnd, DecodeInt);
                                                        PostIndex(PostMsgByte, hwnd);
                                                        PostIndex(DecodeInt, hwnd);


                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                        }
                    }
                    catch (Exception ex)
                    {
                        checkedListBox1.Items.Add(ex.Message.ToString());
                    }
                }
            }
            return StreamMessage(msg);
        }
        public Socket AcceptedClient;
        public static List<Process> Emulator = new List<Process>();
        public Process[] ClientList = { };
        public IntPtr Wm_charClick()
        {
            Desktop.Robot.Robot WM_Char = new Desktop.Robot.Robot();
            WM_Char.Click();
            WM_Char.GetMousePosition();
            WM_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.Enter);
            WM_Char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);


            return IntPtr.Zero;
        }
        public string PostIndex(byte[] Client, byte[] server)
        {
            foreach (byte b in Client)
            {
                for (int i = 0; i < server.Length; i++)
                {
                    server[i] += Client[i];
                    server[i].Equals(Client[i]);
                }
            }
            return PostIndex(server, Client);

        }
        public int AcceptedHandler;
        public IntPtr OpenReadByte(Socket e)
        {
            string path = "";
            byte[] FsStream = File.ReadAllBytes(path);
            int rec = e.Receive(FsStream, 0, FsStream.Length, 0);


            if (rec > 0)
            {
                AcceptedHandler = rec;

                Array.Resize(ref FsStream, rec);
                string msg = Encoding.ASCII.GetString(FsStream, 0, FsStream.Length);
                Console.WriteLine(msg);
                while (Process.GetCurrentProcess().MainWindowHandle != IntPtr.Zero)
                {
                    try
                    {

                        using (var Binaryw = new BinaryWriter(new MemoryStream(FsStream, 0, FsStream.Length)))
                        {
                            Binaryw.Write(msg);
                            foreach (byte B in FsStream)
                            {
                                MemoryStream MS = new MemoryStream(FsStream);
                                MS.Read(FsStream, 0, FsStream.Length);
                                byte[] Hwnd = new byte[] { (byte)nint.Parse(Process.GetCurrentProcess().MainWindowHandle.ToString()), (byte)e.SendBufferSize, 0x0D };
                                for (int i = 0; i < Hwnd.Length; i++)
                                {
                                    Hwnd[i] = B;
                                    Hwnd[i] = FsStream[i];
                                    PostIndex(FsStream, Hwnd);

                                    PostIndex(Hwnd, FsStream);
                                }


                            }
                        }
                    }
                    catch (SocketException Ex)
                    {
                        Console.WriteLine(Ex.Message.ToString());

                    }
                }
            }

            foreach (Process p in ClientHabboProcs)
            {

                try
                {
                    Desktop.Robot.Robot WMchar = new Desktop.Robot.Robot();
                    webView21.Source = new Uri("https://www.habbo.com/client");
                    webView21.Source = new Uri("https://www.localhost:30001");
                    //WMchar.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);

                    WMchar.Click();
                    WMchar.CombineKeys(Desktop.Robot.Key.Enter);
                    WMchar.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                    WMchar.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);

                    byte[] Accepted = Encoding.ASCII.GetBytes(PostBufferMsg().ToString());
                    p.Equals(e.Receive(Accepted, 0, int.Parse(p.MainWindowHandle.ToString()), 0));
                    var Hwnd = p.MainWindowHandle == e.Receive(Accepted, 0, Accepted.Length, 0);
                    Array.Resize(ref Accepted, (int)p.MainWindowHandle);
                }
                catch (Exception ex)
                {
                    Socket AcceptedSock = e.Accept();
                    byte[] Buffer = new byte[e.SendBufferSize];
                    int xrec = AcceptedSock.Receive(Buffer, 0, Buffer.Length, 0);
                    int recHwnd = e.Receive(Buffer, 0, Buffer.Length, 0);
                    if (rec > 0)
                    {
                        Array.Resize(ref Buffer, rec);
                        checkedListBox1.Items.Add(Encoding.ASCII.GetString(Buffer, 0, rec));

                    }
                    {
                        Array.Resize(ref Buffer, rec);
                        checkedListBox1.Items.Add(Encoding.ASCII.GetString(Buffer, 0, rec));
                        richTextBox1.Text += "Incomming message";
                        listView1.Items.Add(p.MainWindowTitle.ToString());

                        using (var BW = new BinaryWriter(new MemoryStream(new byte[] { 0x0D, (byte)int.Parse(Encoding.Default.GetBytes(p.MainWindowHandle.ToString())), (byte)e.SendBufferSize, (byte)AcceptedSock.ReceiveBufferSize })))
                        {
                            BW.Write(Buffer, 0, Buffer.Length);
                            WebRequest GetConnection = (HttpWebRequest)WebRequest.Create("http://localhost:30001");
                            GetConnection.Method = "GET";

                            Stream OBJ = GetConnection.GetResponse().GetResponseStream();
                            StreamReader SR = new StreamReader(OBJ);
                            byte[] DefaultMsg = Encoding.ASCII.GetBytes(SR.ReadToEnd().ToString());
                            foreach (byte b in DefaultMsg)
                            {

                                byte[] Hwnd = new byte[] { (byte)int.Parse(Encoding.Default.GetBytes(SR.ReadToEnd().ToString())), (byte)int.Parse(Encoding.Default.GetBytes(p.MainWindowHandle.ToString())) };
                                PostIndex(Buffer, Hwnd);

                                PostIndex(Hwnd, Buffer);
                                PostIndex(Buffer, Hwnd);
                                richTextBox1.Text += ex.Message.ToString();

                            }

                        }

                    }



                }
            }


            return OpenReadByte(e);

        }
        public static Socket ServerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);



        public async Task HostStuffOnLocalhostAsync()
        {
            var listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listenerSocket.Bind(new IPEndPoint(IPAddress.Any, 1320));
            listenerSocket.Listen();

            Form1 Client = new Form1();


            Socket acceptedSocket = listenerSocket.Accept();
            byte[] Buffer = new byte[AcceptedSocket.SendBufferSize];

            int rec = acceptedSocket.Receive(Buffer, 0, Buffer.Length, 0);


            ServeContentAsync(acceptedSocket);
            string Msg = Encoding.ASCII.GetString(Buffer, 0, rec);


            while ((acceptedSocket = await listenerSocket.AcceptAsync()) is not null)
            {

                ServerSocket = acceptedSocket;

                _ = ServeContentAsync(acceptedSocket);
                richTextBox1.Text += acceptedSocket.RemoteEndPoint.ToString() + DateTime.Now;
                ServeContentAsync(acceptedSocket);
                // fire and forget a task to handle the accepted connection



                NetworkStream.Write(Encoding.ASCII.GetBytes(Msg));





            }

        }
        public static NetworkStream NetworkStream { get; private set; }
        public async Task SendResponseAsync(NetworkStream stream, string path)
        {
            // now if we want to send over content, we have first put its length into the 
            // Content-Length HTTP header, it tells the browser how many bytes to expect. It otherwise wouldnt know when to stop reading :)




            // if (rec > 0)



            string filePath = "\"C:\\Users\\akpoj\\OneDrive\\Desktop\\Load.html\"";
            if (!File.Exists(filePath))
                filePath = "\"C:\\Users\\akpoj\\OneDrive\\Desktop\\Load.html\"";
            OpenFileDialog OFFD = new OpenFileDialog();
            OFFD.FileName = "\"C:\\Users\\akpoj\\OneDrive\\Desktop\\JsFile.js\"";
            //MessageBox.Show("conenction");

            byte[] contentBytes = File.ReadAllBytes(OFFD.FileName);

            string contentType = Path.GetExtension(filePath) switch
            {
                ".js" => "application/javascript",


                ".html" or _ => "text/html"

            };

            // First write the response header to the underlying stream. 
            using var sw = new StreamWriter(stream, Encoding.UTF8);
            sw.WriteLine("HTTP/1.1 200 OK");
            sw.WriteLine($"Content-Length: {contentBytes.Length}");
            sw.WriteLine($"Content-Type: {contentType}");
            sw.WriteLine("Connection: close");
            sw.WriteLine(); // End of headers

            await sw.FlushAsync();

            // Now we can copy the entire file to the http response stream
            await stream.WriteAsync(contentBytes);

            //  await stream.WriteAsync(contentBytes);
            NetworkStream = stream;
            //    await stream.WriteAsync(PromptUser);
            await stream.WriteAsync(contentBytes);



            stream.Write(contentBytes);
            ServerSocket.SendFile(OFFD.FileName);

            ServerSocket.Send(contentBytes, 0, contentBytes.Length, 0);


            //SetParent(SetWindow(), p.MainWindowHandle);





            await stream.FlushAsync();

            //
            // Flush the buffer to send the shit over the wire (not actually in this case, we're localhost)

        }
        public async Task ServeContentAsync(Socket socket)
        {



            using var ns = new NetworkStream(socket, ownsSocket: true);
            using var sr = new StreamReader(ns);

            while (true)
            {

                // richTextBox1.Text += StringMsg;
                string? requestLine = await sr.ReadLineAsync();
                if (string.IsNullOrEmpty(requestLine)) break;

                // Handle HTTP request headers, 
                // TODO: We can write simple HTTP Server to send that JS file over

                // We want to atleast parse the request line, i.e.
                // GET /some-path\r\n
                string[] requestLineParts = requestLine.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (requestLineParts.Length < 3) break; // we done, invalid

                string method = requestLineParts[0];
                string path = requestLineParts[1];

                // Keep reading headers until empty line i.e. \r\n\r\n
                while (true)
                {
                    string headerLine = await sr.ReadLineAsync();
                    if (string.IsNullOrEmpty(headerLine))
                        break; // If we found empty line, bail out of this while loop.

                    // TODO: Collect headers here if you care about them
                }

                await SendResponseAsync(ns, path);
            }


        }
        public char ReplaceHeader()
        {
            Desktop.Robot.Robot WM_Char = new Desktop.Robot.Robot();
            WM_Char.Click();
            WM_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
            WM_Char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
            return ReplaceHeader();

        }
        public static List<byte[]> ObjectClients = new List<byte[]>();

        public void RecieveMessageAsync(IAsyncResult AR)
        {
            webView21.Source = new Uri("http://69.172.200.161");
            var ScriptMsg = "\r\nvar scriptElem = document.createElement(\"img\");\r\nscriptElem.innerHTML = \"\";\r\n \r\n let event = new MouseEvent(\"click\", {\r\n    bubbles: true,\r\n    cancelable: true,\r\n    view: window,\r\n  });\r\n\r\n\r\n  var Oimg = document.createElement(\"img\");\r\n  var webItem = \"0\";\r\n  \r\n  var PostMessage = SetClientProfile();\r\n  var MyEV = new CustomEvent(\"click\",PostMessage);\r\n  document.body.dispatchEvent(myEv);\r\n  var dispatchEvent = new CustomEvent(\"click\",SetClientProfile());\r\n  document.body.dispatchEvent(event);\r\n  document.addEventListener(\"click\",dispatchEvent);\r\n  document.body.dispatchEvent(event);\r\n  function GetClientProfile()\r\n  {\r\n    Oimg.setAttribute(\"src\",\"http://localhost:443\");\r\n    setTimeout(() => {\r\n      \r\n    }, (1021));\r\n  }\r\n\r\nvar HtmlELem = document.createElement(\"body\");\r\n  function Set()\r\n  {\r\n\r\n    var dispatchEvent = document.createAttribute(\"dispatchEvent\");\r\n    webItem.valueOf = dispatchEvent;\r\n    \r\n    console.log(webItem+dispatchEvent);\r\n  }\r\n  var scriptElem = document.createElement(\"script\");\r\nHtmlELem.innerHTML=\"<script src='https://www.habbo.com'> alert('disconection'); window.location.href='https://www.habbo.com'; </script>\";\r\n  function SetClientProfile()\r\n  {\r\n    var XHR = new XMLHttpRequest();\r\n    var header = document.createElement(\"body\");\r\n       var HttpMsg = Set();\r\n    scriptElem.innerHTML=\"InvokeMethod() function InvokeMethod(){var Client = new XMLHttpRequest(); Client.open('GET',window.location); Client.send(\"+HttpMsg+\")}\";\r\n    for(var x =0; x<13920;x++)\r\n    {\r\n    XHR.open(\"POST\",\"http://localhost:443\");\r\n    XHR.send(document.elementFromPoint(x,x+1));\r\n    var dispatchEvent = document.createAttribute(\"dispatchEvent\");\r\n    var elem = document.elementFromPoint(x,x);\r\nheader.setAttribute(\"class\",\"https://www.habbo.com/api/public/\");\r\nheader.setAttribute(\"id\",\"https://www.habbo.com/\");\r\n\r\n  HtmlELem =header;\r\n    elem.valueOf =dispatchEvent;\r\n\r\n    console.log(elem+dispatchEvent);\r\n \r\n    \r\nwebItem = elem;\r\nwebItem = [document.elementFromPoint(x,x+1),document.elementFromPoint(x,x+2),document.elementFromPoint(x,x+3+HtmlELem.innerHTML.toString().length),document.body.appendChild(header)];\r\n\r\n    var myEv = new CustomEvent(\"click\",Set());\r\n    var MyInput = Set();\r\n    console.log(elem+XHR.responseText+myEv+elem+MyInput);\r\n    for(const el of webItem)\r\n    {\r\n      console.log(\"allow pasting\"+el);\r\n      console.log(\"https:\"+window.location.href.replace(\"http:\",\"\"+el));\r\n      console.log(el+window.location.href);\r\n    }\r\n    console.log(elem+myEv);\r\n    }\r\n  webItem[0].dispatchEvent(event);\r\n    console.log(window.location.href);\r\n    }\r\n    \r\n  \r\n";
            HttpClient Hclient = new HttpClient();
            foreach (var items in ClientHabboProcs)
            {
                {
                    while (ServerSocket.Handle != IntPtr.Zero)
                    {

                        checkedListBox1.Items.Add(ServerSocket.Handle.ToString() + "Disconnection" + DateTime.Now);
                        webView21.ExecuteScriptAsync(ScriptMsg);
                    }
                }
            }
            using (var GetAsync = Hclient.GetAsync(webView21.Source.ToString()))
            {
                var ContentMsg = GetAsync.Result.Content.ReadAsStreamAsync().Result.BeginRead(new byte[] { }, 0, 0, new AsyncCallback(ConnectionCallback), ServerSocket);

            }
        }
        public IntPtr SendReqMsg(string Content, Socket e)
        {


            while (webView21.Source.ToString().Contains("Habbo"))
            {
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewParent);
                webView21.Source = new Uri("https://www.habbo.com/");
                HttpClient HClient = new HttpClient();
                HClient.BaseAddress = webView21.Source;
                using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, webView21.Source))
                {
                    SendReqMsg(Content, ServerSocket);
                    var Conent = Newtonsoft.Json.JsonConvert.SerializeObject(Content);
                    var Encode = new StringContent(Conent, Encoding.UTF8, "application/json");
                    var Decode = new StringContent(Conent, Encoding.ASCII, "application/json");
                    HttpReqMsg.Content = Encode;
                    HttpReqMsg.Content = Decode;
                    HClient.Send(HttpReqMsg);
                    HClient.SendAsync(HttpReqMsg).Wait();
                    webView21.ExecuteScriptAsync(Conent + Content + Encode + Decode);
                    foreach (Process p in ClientHabboProcs)
                    {
                        SetParent(SendReqMsg(Content, e), p.MainWindowHandle);
                    }
                }

                foreach (Process p in ClientHabboProcs)
                {
                    SetParent(SendReqMsg("" + webView21.ExecuteScriptAsync("console.log('allow pasting');GetClientProfile()\r\n  {\r\n    Oimg.setAttribute(\"src\",\"http://localhost:443\");\r\n    setTimeout(() => {\r\n      \r\n    }, (1021));\r\n  }GetClientProfile();"), ServerSocket), p.Handle);

                }
            }
            return IntPtr.Zero;


        }


        public nint WebObject(System.Diagnostics.Process Window, Desktop.Robot.Robot Message)
        {
            return WebObject(Window, Message);
        }

        public nint PostClientRecv(Desktop.Robot.Key Keycode)
        {
            Process[] Disposed = Process.GetProcessesByName(ClientHabboWindow.ProcessName.ToString());
            foreach (var items in Disposed)
            {
                IAsyncResult AR = ServerSocket.BeginAccept(new AsyncCallback(ConnectionCallback), PostClientRecv(Desktop.Robot.Key.Control));
                ConnectionCallback(AR);

                listView3.Items.Add((items.MainWindowTitle.ToString() + "PostMsg"));
                Desktop.Robot.Robot wm_Char = new Desktop.Robot.Robot();
                wm_Char.CombineKeys(Desktop.Robot.Key.Control, Keycode);
                wm_Char.CombineKeys(Desktop.Robot.Key.Enter, Keycode);
                [DllImport("user32.dll")]
                static extern void keybd_event(byte bKey, byte bScan, int dwFlags, int dwExtraInfo);
                keybd_event(0x00, 0x0D, KEYEVENTF_EXTENDEDKEY, 0);
                keybd_event(0x00, 0x01, KEYEVENTF_KEYDOWN, 0);
                keybd_event(0x0D, 0x02, KEYEVENTF_KEYUP, 0);
                wm_Char.GetMousePosition();
                return items.MainWindowHandle;
            }
            return PostClientRecv(Desktop.Robot.Key.Enter);
        }


        public byte[] PostMessageByte()
        {
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
            List<Process> Disosed = new List<Process>();
            var proc = Process.GetProcessById(int.Parse(textBox1.Text.ToString()));
            foreach(var items in Process.GetProcessesByName(proc.ProcessName))
            {
                SetParent(IntPtr.Zero, proc.MainWindowHandle);
                Desktop.Robot.Robot wm_Char = new Desktop.Robot.Robot();
                SetParent(PostClientRecv(Desktop.Robot.Key.Control), items.MainWindowHandle);
                SetParent(PostClientRecv(Desktop.Robot.Key.V), items.Handle);
                SetParent(PostClientRecv(Desktop.Robot.Key.Enter), items.MainWindowHandle);
                Disosed.Add(items);
                    
            }
           for(int i =0; i < Disosed.Count;i++)

            {
                byte[] Hwnd = new byte[Disosed[i].VirtualMemorySize64];
                foreach (byte b in PostMessageByte())
                {
                   
                  for(var x = 0;x<PostMessageByte().Length;x++)
                    {
                        PostMessageByte()[x] += PostMessageByte()[x * b];
                        using(var Memstream = new BinaryWriter(new MemoryStream(Hwnd,0,Hwnd.Length)))
                        {
                            Memstream.BaseStream.Write(PostMessageByte());

                        }
                    }
                }
            }
           

            return PostMessageByte();
         }
        public WebRequest AcceptRequest(Socket e, Invoke web)
        {
            byte[] Buffer = new byte[e.SendBufferSize];
            SocketAcceptedEventArgs SOCKex = new SocketAcceptedEventArgs();
            SocketAsyncEventArgs sockEx = new SocketAsyncEventArgs();
          
            sockEx.SetBuffer(Buffer);
            sockEx.SetBuffer(PostMessageByte());
            PostMessageByte();

            int Recv = e.Receive(PostMessageByte());
            foreach (byte b in PostMessageByte())
            {
                var HwndBuffer = new byte[] { b };
                Array.Resize(ref HwndBuffer, Recv);
                using(var NSstream = new NetworkStream(e))
                {
                    TextWriter TW = null;
                    TW.Write(Encoding.Default.GetString(Buffer, 0, Recv));
                    StreamWriter SW = new StreamWriter(NSstream, Encoding.UTF8);
                    SW.Write("Accept", "text/html");
                   foreach(char c in Encoding.UTF8.GetString(PostMessageByte()))
                    {
                        SW.WriteLine(c + Environment.NewLine);
                        Process.GetCurrentProcess().Refresh();
                    }
                }
            }
            sockEx = null;
            foreach (var item in sockEx.BufferList) 
            {
                PostMessageByte();
                using(var Memstream = new MemoryStream())
                {
                    Memstream.Read(Encoding.ASCII.GetBytes(item.ToString()));
                    AcceptRequest(e, web).Equals((HttpWebRequest)WebRequest.CreateHttp("https://www.habbo.com"));
                    AcceptRequest(e, web).Method = "POST";
                    AcceptRequest(e, web).ContentLength = Buffer.LongLength;
                 
                    WebClient WC = new WebClient();
                    WC.BaseAddress = new Uri("http://localhost:4200").ToString();
                    var PostReqStream = WC.OpenRead(WC.BaseAddress);
                    var RemoteEndpoint = e.RemoteEndPoint;
                    Stream GetResp = AcceptRequest(e, web).GetResponse().GetResponseStream();
                    IAsyncResult Recvx = e.BeginReceiveMessageFrom(Buffer, 0, 0, SocketFlags.None, ref RemoteEndpoint, new AsyncCallback(AcceptCallback),GetResp);
                    AcceptCallback(Recvx);
                    Array.Resize(ref Buffer, int.Parse(Recv.ToString()));
                    PostReqStream.BeginWrite(Buffer, 0, (int)Recv.ToString().Length, new AsyncCallback(AcceptCallback), Recv);
                    Memstream.GetBuffer();
                    Memstream.Write(PostMessageByte());
                    Memstream.Read(PostMessageByte());
                    PostReqStream.Write(PostMessageByte());

               
                }
            }
            

            return AcceptRequest(e, web);
        }
        public void Socket_Accepted(Socket e)
        {
            MessageBox.Show(e.RemoteEndPoint.ToString());
            Invoke Websock = new Invoke();
            AcceptRequest(e, Websock).Equals((HttpWebRequest)WebRequest.Create("https://www.pastebin.com/raw/TF9MauVK"));
            AcceptRequest(e, Websock).Method = "GET";
            ServerSocket.Equals((Socket)e);
            AcceptRequest(e, Websock);


        }
        public static List<Process> ClientProcs = new List<Process>();
        public HabboClient ActiveWindow = new HabboClient();
        public IntPtr LoadClient()
        {
            WebRequest GetReq = (HttpWebRequest)WebRequest.Create("https://www.localhost:443");
            GetReq.Method = "GET";
            Stream ObjstreamReader = GetReq.GetResponse().GetResponseStream();
            StreamReader SR = new StreamReader(ObjstreamReader);
            string rESULT = SR.ReadToEnd().ToString();
            if (rESULT != null)
            {
                Desktop.Robot.Robot wm_char = new Desktop.Robot.Robot();
                wm_char.Click();

            }




            return IntPtr.Zero;

        }
        public OpenFileDialog Filestream { get; set; }
        public Container ContainerClient = new Container();
        public Process Kendax = new Process();

        public HabboClient ContainerForm = new HabboClient();
        
        private void Form1_Load(object sender, EventArgs e)
        {
          
            


            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewParent);
            //SetParent(Proc.MainWindowHandle, H.PanelHandle
            C = new Container();
            C.TopMost = false;
            C.TopLevel = false;
            Clientsock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            Clientsock.Connect("69.172.200.161", 443);
            //C.TopLevelControl = false;
            webView23.Source = new Uri("https://www.croxyproxy.com");
            L = new Listener(443);

            using (HttpClient HClient = new HttpClient())
            {
              
                HClient.BaseAddress = new Uri("https://github.com/nomakta/Kendax-Silver/tree/master/Sulakore");
                var GetAsync = HClient.GetAsync(HClient.BaseAddress);
                var ResultNode = GetAsync.Result.Content.ReadAsStringAsync().Result.ToString();
                var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, "https:/www.habbo.com/hotel");
                HttpReqMsg.Content = new StringContent(ResultNode, Encoding.UTF8, "application/json");
                // HSession = new InvokeDelegateAsync(HttpReqMsg, new byte[] { }, Clientsock);
                // L.SocketAccepted += new Listener.SocketAcceptedHandler(HSession.AcceptSocketAsync);

                L.Start();


                //SetParent(HSession.PostMessageRef, ClientProcs[0].Handle);


               // ClientProcs.Remove(Process.GetCurrentProcess());
              
            }

        }


        public void AddMessage(nint message)
        {
            listView1.Items.Add(message.ToString() + "panel");
            PanelWindows.Add(message);
        }
        public List<nint> PanelWindows = new List<nint>();

        public Socket Client_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        public IntPtr ClickX()
        {
            Process.GetProcesses();

            Desktop.Robot.Robot WMchar = new Desktop.Robot.Robot();
            webView21.Source = new Uri("https://www.habbo.com/client");
            webView21.Source = new Uri("https://www.localhost:30001");
            //WMchar.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);

            WMchar.Click();
            WMchar.CombineKeys(Desktop.Robot.Key.Enter);
            WMchar.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
            WMchar.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
            var chars = "A@B#C!DEFG@HIª =JK½ = ½LM¶ =#N` Ø OPQ%R¥ STUVµõW X-^&*$#¬ =^!@+_)(/*-YZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[32];
            var random = new Random();
            Socket Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            Client.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 30001));
            for (int i = 0; i < stringChars.Length; i++)
            {
                try
                {
                    stringChars[i] = chars[random.Next(chars.Length)];



                    var finalString = new String(stringChars);
                    var Data = WMchar.Type(finalString);
                    var Input = WMchar.CombineKeys(Desktop.Robot.Key.Enter);
                    var msg = Data + Input.ToString();
                    Client.Send(Encoding.ASCII.GetBytes(msg));
                    Client.Send(Encoding.Default.GetBytes(msg));
                    Client.Send(Encoding.UTF8.GetBytes(msg));
                    Client.Send(Encoding.BigEndianUnicode.GetBytes(msg));
                    Client.Send(Encoding.Latin1.GetBytes(msg));
                    Client.Send(Encoding.Unicode.GetBytes(msg));
                    Client.Send(Encoding.UTF32.GetBytes(msg));
                    Client.Send(Encoding.UTF32.GetBytes((msg)));
                    Client.Send(Encoding.UTF7.GetBytes(msg));

                }
                catch (SocketException ex)
                {
                    Process.GetCurrentProcess().WaitForInputIdle();
                    [DllImport("user32.dll")]
                    static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewParent);
                    SetParent(IntPtr.Zero, IntPtr.Zero);
                    SetParent(Process.GetCurrentProcess().MainWindowHandle, IntPtr.Zero);
                    richTextBox1.Text += ex.Message.ToString();
                    listView1.Items.Add("Error" + ex.Message + Client.Handle);
                }



            }
            return IntPtr.Zero;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {


            Desktop.Robot.Robot WMchar = new Desktop.Robot.Robot();




            //WMchar.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);

            foreach (nint Panel in PanelWindows)
            {
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwnd, IntPtr hWNDnewparent);
                //SetParent(ClickX(), Panel);

            }

        }
        private void button2_Click(object sender, EventArgs e)
        {
            PanelWindows.Add(nint.Parse(textBox3.Text.ToString()));
            var Proc = Process.GetProcessById(int.Parse(textBox4.Text.ToString()));
            ClientHabboProcs.Add(Proc);
            [DllImport("user32.dll")]

            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);

            // Simulate Ctrl key down
            keybd_event(0x11, 0, 0x0000, 0);
            // Simulate Ctrl key extended/up (Note: 0x0001 is KEYEVENTF_EXTENDEDKEY)
            keybd_event(0x11, 0, 0x0001, 0);

            // Simulate 'V' key down
            keybd_event(0x56, 0, 0x0000, 0);

            foreach (var items in Process.GetProcessesByName(Proc.ProcessName))
            {
                ClientHabboWindow = items;
                var GUID = ClientHabboWindow.ProcessName.ToString().Substring(8);
                var User = GUID.Substring(3);
                using (HttpRequestMessage HMessage = new HttpRequestMessage(HttpMethod.Post, "http://localhost:/443/Profile/" + User))
                {
                    if (items.MainWindowHandle.ToString().Length >= 0)
                    {
                        SetParent(items.MainWindowHandle, panel3.Handle);
                        Socket Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                        InvokeDelegateAsync InvokeAsync = new InvokeDelegateAsync(HMessage, new byte[] { }, Client);
                        HMessage.Content = new StringContent(InvokeAsync.HMessage, Encoding.ASCII, "application/json");
                        SetParent(items.MainWindowHandle, IntPtr.Zero);
                        SetParent(InvokeAsync.PostMessageRef, items.MainWindowHandle);
                        SetParent(IntPtr.Zero, InvokeAsync.PostMessageRef);
                        SetParent(InvokeAsync.PostMessageRef, IntPtr.Zero);
                        SetParent(IntPtr.Zero, items.MainWindowHandle);
                        SetParent(InvokeAsync.PostMessageRef, items.Handle);

                    }
                }
                if (items.MainWindowHandle.ToString().Length >= 0)
                {
                    using (HttpRequestMessage HMessage = new HttpRequestMessage(HttpMethod.Post, "http://www.habbo.com/Profile/" + User))
                    {

                        SetParent(items.MainWindowHandle, panel3.Handle);
                        Socket Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                        InvokeDelegateAsync InvokeAsync = new InvokeDelegateAsync(HMessage, new byte[] { }, Client);
                        HMessage.Content = new StringContent(InvokeAsync.HMessage, Encoding.ASCII, "application/json");
                        SetParent(items.MainWindowHandle, IntPtr.Zero);
                        SetParent(InvokeAsync.PostMessageRef, items.MainWindowHandle);
                        SetParent(IntPtr.Zero, InvokeAsync.PostMessageRef);
                        SetParent(InvokeAsync.PostMessageRef, IntPtr.Zero);
                        SetParent(IntPtr.Zero, items.MainWindowHandle);
                        SetParent(InvokeAsync.PostMessageRef, items.Handle);

                    }
                }


            }
            timer5.Interval = 30001;
            timer5.Start();

            timer5.Interval = 30001;
            timer5.Start();
            timer2.Stop();

        }
        public static Process Activewinow = new System.Diagnostics.Process();

        public Process PostMessageAction()
        {

            [DllImport("user32.dll", SetLastError = true)]
            static extern void keybd_event(byte BKey, byte BSCan, int dwFlags, int dwExtraInfo);
            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hWndNewParent);

            Process[] Client = Process.GetProcessesByName(Activewinow.ProcessName);
            foreach (var items in Client)
            {
                {
                    while (items.MainWindowHandle != IntPtr.Zero)
                    {
                        {
                            var Hwnd = PostMessageAction().MainWindowHandle.Equals((IntPtr)items.MainWindowHandle);

                            Desktop.Robot.Robot wm_Char = new Desktop.Robot.Robot();
                            Console.Write(Hwnd + Environment.NewLine);
                            keybd_event(0x00, KEYEVENTF_EXTENDEDKEY, 0, 0);
                            keybd_event(0x01, KEYEVENTF_KEYDOWN, 0, 0);
                            keybd_event(0x00, KEYEVENTF_KEYUP, 0, 0);
                            wm_Char.Type(Hwnd.ToString());
                            keybd_event(0x0D, KEYEVENTF_EXTENDEDKEY, 0, 0);
                            keybd_event(0x0D, KEYEVENTF_KEYUP, 0, 0);
                            wm_Char.GetMousePosition();
                            wm_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);


                            return (System.Diagnostics.Process)items;
                        }
                    }
                }
            }

            return PostMessageAction();
        }
        public void ConnectionCallback(IAsyncResult AR)
        {
            Desktop.Robot.Robot wm_Char = new Desktop.Robot.Robot();
            wm_Char.GetMousePosition();
            HabboClient H = new HabboClient();
            H.TopLevel = false;
            H.TopMost = false;
            panel4.Controls.Add(H);
            [DllImport("user32.dll")]

            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
            Invoke ClientRecieved = new Invoke();


            #region HandleDisconnect
            WebRequest HttpReq = (HttpWebRequest)WebRequest.Create("https://www.habbo.com");
            HttpReq.Method = "GET";
            HttpReq.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            HttpReq.Headers.Add("Upgrade-Insecure-Requests", "1");
            HttpReq.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36");
            HttpReq.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"141\", \"Not?A_Brand\";v=\"8\", \"Chromium\";v=\"141\"");
            HttpReq.Headers.Add("sec-ch-ua-mobile", "?0");
            HttpReq.Headers.Add("sec-ch-ua-platform", "\"Windows\"");
            HttpReq.Headers.Add("Connection", "keep-alive");
            HttpReq.Headers.Add("Content-Encoding", "gzip");
            HttpReq.Headers.Add("Content-Type", "text/html; charset=utf-8");
            HttpReq.Headers.Add("Keep-Alive", "timeout=20");
            HttpReq.Headers.Add("Strict-Transport-Security", "max-age=63072000; includeSubdomains");
            HttpReq.Headers.Add("Transfer-Encoding", "chunked");
            HttpReq.Headers.Add("X-DIS-Request-ID", "5619708332b712eea71a2c07eff859e3");
            HttpReq.Headers.Add("cache-control", "private, max-age=0, no-cache");
            HttpReq.Headers.Add("content-security-policy", "default-src 'self';connect-src 'self' *.habbo.com https://hcaptcha.com https://*.hcaptcha.com cookie-cdn.cookiepro.com privacyportal.cookiepro.com cookies.onetrust.mgr.consensu.org geolocation.onetrust.com www.facebook.com https://accounts.google.com/gsi/ *.google-analytics.com www.googletagmanager.com csi.gstatic.com habboo-a.akamaihd.net d29usylhdk1xyu.cloudfront.net;img-src 'self' data: *.habbo.com cookie-cdn.cookiepro.com habbo-stories-content.s3.amazonaws.com www.facebook.com *.google-analytics.com stats.g.doubleclick.net ssl.gstatic.com habboo-a.akamaihd.net images.habbogroup.com docj27ko03fnu.cloudfront.net d3hmp0045zy3cs.cloudfront.net quilt-cdn.janrain.com cdn.rpxnow.com pay.openbucks.com trck.spoteffects.net;script-src 'self' 'unsafe-eval' 'unsafe-inline' *.habbo.com https://appleid.cdn-apple.com https://hcaptcha.com https://*.hcaptcha.com cookie-cdn.cookiepro.com connect.facebook.net https://accounts.google.com/gsi/client *.google-analytics.com www.googletagmanager.com www.google.com www.gstatic.com apis.google.com rpxnow.com d29usylhdk1xyu.cloudfront.net trck.spoteffects.net;style-src 'self' 'unsafe-inline' *.habbo.com https://hcaptcha.com https://*.hcaptcha.com www.gstatic.com fonts.googleapis.com d3hmp0045zy3cs.cloudfront.net quilt-cdn.janrain.com;child-src 'self' https://hcaptcha.com https://*.hcaptcha.com *.habbo.com *.facebook.com www.google.com habboo-a.akamaihd.net www.youtube.com www.offertoro.com torox.io;frame-src 'self' https://hcaptcha.com https://*.hcaptcha.com *.habbo.com *.facebook.com www.google.com habboo-a.akamaihd.net www.youtube.com www.offertoro.com torox.io;font-src 'self' fonts.gstatic.com habboo-a.akamaihd.net *.habbo.com data:;frame-ancestors 'self' *.idcgames.com www.funnygames.fi www.funnygames.es www.funnygames.nl www.funnygames.fr www.funnygames.it www.funnygames.us www.funnygames.eu www.funnygames.biz www.funnygames.com.br www.funnygames.org *.gamesxl.com keygames.com www.games.co.za www.bgames.com starbie.co.uk nyckelspel.se www.games.co.uk www.a10.com www.gry.pl www.spela.se www.gamesgames.com www.ourgames.ru www.permainan.co.id www.games.co.id www.agame.com www.flashgames.ru www.mousebreaker.com kizi.com yepi.com www.integrations.partner.spilgames.com www.teens-integrations.partner.spilgames.com www.youdagames.com www.elkspel.nl www.spele.nl www.spele.be www.spelletjesoverzicht.nl *.orangegames.com hyvesgames.nl spele.nl www.spelletjes.nl www.spel.nl *.giochixl.it www.1001giochi.it minigioco.it www.gioco.it www.giochi.it *.jeuxdelajungle.fr www.1001games.fr jouerjouer.com spele.be www.jeux.fr www.jeu.fr oyun.mynet.com gamecell.com www.gamecell.com oyungemisi.com www.oyunskor.com *.1001pelit.com pelaaleikkia.com www.isladejuegos.es clavejuegos.com www.juegos.com *.1001spiele.de www.jetztspielen.ws www.jetztspielen.de www.spielaffe.de *.spielspiele.de spielspiele.de www.spielen.com *.1001jogos.pt jogojogar.com www.ojogos.com.br;form-action 'self' https://login.habbo.com https://help.habbo.com https://help.habbo.de https://help.habbo.es https://help.habbo.fi https://help.habbo.fr https://help.habbo.it https://help.habbo.nl https://help.habbo.com.br https://help.habbo.com.tr habbohelpbr.zendesk.com habbohelpen.zendesk.com habbohelpde.zendesk.com habbohelpes.zendesk.com habbohelpfi.zendesk.com habbohelpfr.zendesk.com habbohelpit.zendesk.com habbohelpnl.zendesk.com habbohelptr.zendesk.com;upgrade-insecure-requests ;report-uri /csp/report");
            HttpReq.Headers.Add("etag", "W/\"15ff-1D0qBSkJTuf9J/zz3S7xv6lYUj4\"");
            HttpReq.Headers.Add("large-allocation", "0");
            HttpReq.Headers.Add("x-content-type-options", "nosniff");
            HttpReq.Headers.Add("x-dns-prefetch-control", "on");
            HttpReq.Headers.Add("x-download-options", "noopen");
            HttpReq.Headers.Add("x-xss-protection", "1; mode=block");
            var Encdebj = Newtonsoft.Json.JsonConvert.SerializeObject(HttpReq);
            #endregion
            using (var GetRespNode = HttpReq.GetResponse().GetResponseStream())
            {
                SetParent(H.Handle, panel3.Handle);
                Microsoft.Web.WebView2.WinForms.WebView2 BrowserClient = new Microsoft.Web.WebView2.WinForms.WebView2();
                BrowserClient.Source = new Uri("https://www.habbo.com/logout");
                var ScriptMsg = "C:\\Users\\Georg\\source\\repos\\UnityMessage\\UnityMessage\\ActionEvent.js;";
                var FileData = File.ReadAllText(ScriptMsg);
                BrowserClient.ExecuteScriptAsync(FileData);
                Process[] Disposed = Process.GetProcessesByName(Activewinow.ProcessName);
                for (var x = 0; x < Disposed.Length; x++)
                {
                    Disposed[x].MainWindowHandle.Equals(SetParent(PostMessageAction().Handle, Disposed[x].Handle));
                    Disposed[x].Equals(PostMessageAction());
                    Disposed[x] = PostMessageAction();
                    Disposed[x].Start();
                    Desktop.Robot.Robot wm_char = new Desktop.Robot.Robot();
                    SetParent(ClientRecieved.PostMessage(wm_char), IntPtr.Zero);
                    SetParent(IntPtr.Zero, ClientRecieved.PostMessage(wm_char));
                    SetParent(ClientRecieved.PostMessage(wm_char), Disposed[x].Handle);
                    SetParent(Disposed[x].MainWindowHandle, ClientRecieved.PostMessage(wm_char));
                    PostMessageAction().Kill();
                    PostMessageAction().Start();
                    SetParent(PostMessageAction().Handle, Disposed[x].Handle);
                    PostMessageAction().Kill();
                }
                SetParent(BrowserClient.Handle, panel4.Handle);
                BrowserClient.Show();
                SetParent(BrowserClient.Handle, panel4.Handle);

                H.Show();
            }

        }
        public IList<ArraySegment<byte>> ByteData = new List<ArraySegment<byte>>();

        public const string webMessage = "var hotel_button_native = document.getElementsByClassName(\"hotel-button-native__text\");\r\nhotel_button_native[0].innerText = \"https://www.habbo.com//api/public/rooms/6/Forward\";\r\n\r\nvar XHR = new XMLHttpRequest();\r\nXHR.open(\"POST\",hotel_button_native[0].innerText.toString().replace(\"f\",\"F\"))\r\n//XHR.send(window.location.href);\r\nXHR=null;\r\n;";
        private void button1_Click(object sender, EventArgs e)
        {

           
            timer5.Interval = 4014;

            timer5.Start();




        }
        public IntPtr GetMessage(object Sender, EventArgs e)
        {
            _Load();

            return webView21.Cursor.Handle;
        }
        public string _Load()
        {
            // MessageBox.Show("Connection");
            Console.WriteLine(Process.GetCurrentProcess());
            return _Load();

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
           using(var Client = new HttpClient()) {
            Client.BaseAddress = new Uri(webView23.Source.ToString());
                using (var HttpReqMessage = new HttpRequestMessage(HttpMethod.Post, webView21.Source))
                {
                    var script = _Load();

                    var EncodeData = new StringContent(_Load(), Encoding.UTF8, "application/json");
                    HttpReqMessage.Content = EncodeData;
                    GetMessage(sender, e);
                    var LoadAsync = Client.GetAsync(Client.BaseAddress);
                    var HttpResult = LoadAsync.Result.Content.ReadAsStringAsync();




                    var Post = Client.SendAsync(HttpReqMessage);
                    Post.Wait(richTextBox1.Text.ToString().Length);
                    Process.GetCurrentProcess().Refresh();
                }
            }

        }
        public Socket Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public HttpClient HClient;
        public class Web : HttpClient
        {

            public void OpenMessage()
            {
                Form1 Main = new Form1();
                base.BaseAddress = Main.HClient.BaseAddress;
                using (var HttpRequestMessage = new HttpRequestMessage(HttpMethod.Post, base.BaseAddress))
                {
                    var Content = Encoding.ASCII.GetBytes(PostMessage());
                    var Encode = new StringContent(Content.ToString(), Encoding.ASCII);
                    HttpRequestMessage.Content = Encode;
                    base.SendAsync(HttpRequestMessage).Wait();

                }
            }
            public string PostMessage()
            {
                Desktop.Robot.Robot WM_Char = new Desktop.Robot.Robot();
                WM_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                WM_Char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);


                return PostMessage();

            }
        }
        public void Open()
        {
            try
            {
                Client.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1337));
                byte[] Message = Encoding.ASCII.GetBytes("Hello world!");
                Client.Send(Message, 0, Message.Length, 0);

                Client.Disconnect(true);
            }
            catch (SocketException ex)
            {
                Client.Connect(new IPEndPoint(IPAddress.Parse("69.172.200.161"), 1337));
                byte[] Message = Encoding.ASCII.GetBytes("Hello world!");
                Client.Send(Message, 0, Message.Length, 0);


                string Readline = Console.ReadLine();
                while (Readline == null)
                {
                    WebRequest HttpReq = (HttpWebRequest)WebRequest.Create("https://www.habboEmulatorNetwork.000webhostapp.com");
                    HttpReq.Method = "GET";
                    Stream ObjStreamReader = HttpReq.GetResponse().GetResponseStream();
                    StreamReader SR = new StreamReader(ObjStreamReader);
                    string Result = SR.ReadToEnd().ToString();
                    if (Result != null)
                    {

                        WebClient WC = new WebClient();
                        WC.BaseAddress = HttpReq.RequestUri.ToString();
                        using (var stream = WC.OpenWrite("http://www.localhost:1337", "POST"))
                        {
                            HClient.BaseAddress = new Uri("https://pastebin.com/raw/TF9MauVK");
                            Web w = new Web();
                            w.OpenMessage();


                            byte[] Message2 = Encoding.ASCII.GetBytes("HttpMessage From Client");
                            stream.Write(Message2, 0, Message.Length);

                        }

                    }




                }
            }
        }
        public HttpClient ClientSender;
        public WebRequest GetReqSender;
        public static List<int> ProcessHwnd = new List<int>();
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            ObjRef = "Stop";
            webView23.Source = new Uri("https://www.croxyproxy.com");
            webView23.ExecuteScriptAsync("const XHR = new XMLHttpRequest(); XHR.open('POST','https://www.habbo.com/hotel'); function Forward(){alert('Connect!');} var Message = Forward(); XHR.send(Message);");

            ClientHabboWindow = new Process();
            var Filepath = "C:\\Users\\Georg\\AppData\\Roaming\\Habbo Launcher\\downloads\\air\\337\\Habbo.exe";
            ClientHabboWindow.StartInfo.UseShellExecute = false;
            ClientHabboWindow.StartInfo.RedirectStandardError = true;
            ClientHabboWindow.StartInfo.RedirectStandardInput = true;
            ClientHabboWindow.StartInfo.RedirectStandardOutput = true;
            ClientHabboWindow.StartInfo.FileName = Filepath;
            ClientHabboWindow.Start();
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
            if (ClientHabboWindow.ProcessName.ToString().Length >= 0)
            {
                Process[] Disposed = Process.GetProcessesByName(ClientHabboWindow.ProcessName);
                foreach (var items in Disposed)
                {

                    SetParent(items.MainWindowHandle, (nint)ServerSocket.Handle);
                    SetParent(ServerSocket.Handle, items.MainWindowHandle);
                    SetParent(items.MainWindowHandle, panel3.Handle);

                }
            }



        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            Desktop.Robot.Robot wmchar = new Desktop.Robot.Robot();
            wmchar.GetMousePosition();
            wmchar.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public string PostClick(object sender, EventArgs e, int x, int y)
        {
            Desktop.Robot.Robot WM_Char = new Desktop.Robot.Robot();
            //WM_Char.MouseMove(x, y);
            // WM_Char.Click();
            var MessageInterval = (string)PostClick(sender, e, x, y);
            listView1.Items.Add(MessageInterval);
            return PostClick(sender, e, x, y);

        }
        public IntPtr RecieveHandle()
        {
            var handle = Process.GetProcessById(int.Parse(textBox2.Text.ToString()));
            listView1.Items.Add(handle.ToString() + "hwnd" + handle.ProcessName.ToString());

            //   RecieveHandle R = new RecieveHandle();

            var Proc = Process.GetProcessById(int.Parse(textBox2.Text.ToString()));
            Proc.WaitForInputIdle();
            Thread.Sleep(100);
            listView1.Items.Add(Proc.ProcessName.ToString());
            return
                webView21.Cursor.Handle;
        }
        public static IntPtr UserControlHandle { get; set; }
        public IntPtr dispatchEvent()
        {
            Desktop.Robot.Robot Wm_char = new Desktop.Robot.Robot();
            Wm_char.Click();

            return Process.GetCurrentProcess().Handle;
        }
        public string ClickEventInit(object sender, EventArgs e, IntPtr Set)
        {
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwnd, IntPtr HwndNewParent);
            SetParent(dispatchEvent(), IntPtr.Zero);
            SetParent(dispatchEvent(), Process.GetCurrentProcess().MainWindowHandle);
            SetParent(dispatchEvent(), Set);
            Set = dispatchEvent();
            Console.WriteLine(Set);
            listView1_SelectedIndexChanged(sender, e);
            listView1.Items.Add(Set.ToString());
            Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
            WM_char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
            WM_char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
            while (Set != IntPtr.Zero)
            {
                WM_char.GetMousePosition();
                char quotchar = '"';
                var EncodedMessage = "window.location=" + quotchar + "https://www.habbo.com/client" + quotchar + ";";
                var ConnectionMessage = "window.location=" + quotchar + "https://www.localhost:1337" + quotchar + ";";
                var ClickScriptQuote = "\r\nOpenSend();\r\nOpenConnection();\r\nvar dispatchEvent = document.createAttribute(\"dispatchEvent\");\r\nconsole.log(dispatchEvent);\r\nlet event = new MouseEvent(\"click\", {\r\n    bubbles: true,\r\n    cancelable: true,\r\n    clientX: 100,\r\n    clientY: 100\r\n    \r\n    });\r\nfunction OpenSend()\r\n{\r\n    for(var x  = 0 ; x<1032;x++)\r\n    {\r\n        const myEvent = new CustomEvent(event);\r\n        var element = document.elementFromPoint(x,x+1);\r\n        console.log(element+dispatchEvent+element+dispatchEvent+element+dispatchEvent+element+dispatchEvent);\r\n     //   element.setAttribute(\"dispatchEvent\",myEvent);\r\n    //    element.addEventListener(\"dispatchEvent\",myEvent);\r\n        element.dispatchEvent(event);\r\n        element.dispatchEvent(myEvent);\r\n        var XHR2 = new XMLHttpRequest();\r\n        XHR2.open(\"GET\",\"https://www.localhost:1337\");\r\n        var Data = OpenConnection();\r\n        window.location=\"https://www.habbo.com/\";\r\n        XHR2.send(Data);\r\n        console.log(XHR.responseText.toString())\r\n    }\r\n}\r\nfunction OpenConnection()\r\n{\r\n    var XHR = new XMLHttpRequest();\r\n    XHR.open(\"POST\",\"https://www.localhost:1337\");\r\n    var Data = OpenSend();\r\n    XHR.send(Data);\r\n    console.log(XHR.responseText.toString());\r\nfor(var x = 0; x<1337;x++)\r\n{\r\n    const ElementData= [document.elementFromPoint(x,x)];\r\n    var oimg = document.createElement(\"img\");\r\n    for(const el of ElementData)\r\n    {\r\n        var elemntID = document.getElementById(el);\r\n    var ImgAttribute = document.createAttribute(\"classname\");\r\n    console.log(elemntID+ImgAttribute);\r\n    oimg.setAttribute(\"class\",elemntID);\r\n    }\r\n    oimg.setAttribute(\"src\",\"http://www.habbo.com/client\");\r\n\r\n    document.appendChild(oimg);\r\n    \r\n}\r\n\r\n}\r\n";
                var EncodeData = EncodedMessage + ConnectionMessage + ClickScriptQuote;
                var String_content = new StringContent((string)EncodeData, Encoding.UTF8, "application/json");

                timer2.Interval = 1429;

                timer2.Start();



            }



            return ClickEventInit(sender, e, Set);

        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
            WM_char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
            WM_char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
            WM_char.Click();

        }
        public List<HabboClient> _HClient = new List<HabboClient>();
        public Container C = new Container();
        public Container MDIparent { get; set; }
        public string ScriptMessage;
        public HabboClient ActiveWindow_ { get; set; }
        public Process[] ClientHabbo = { };
        public string LoadClient(object sender, EventArgs e)
        {
            string[] pages = {"https://www.pastebin.com/raw/TF9MauVK",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/OtAutoBlock.js",
"https://cookie-cdn.cookiepro.com/scripttemplates/otSDKStub.js",
"https://accounts.google.com/gsi/client",
"https://images.habbo.com/habbo-web/america/en/app.77047271.css",
"https://images.habbo.com/habbo-web/america/en/vendor.0edcab33.js",
"https://images.habbo.com/habbo-web/america/en/scripts.7d39df5b.js",
"https://appleid.cdn-apple.com/appleauth/static/jsapi/appleid/1/en_US/appleid.auth.js",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/9a83bf35-71d7-4c89-9101-77220edee470.json",
"https://images.habbo.com/habbo-web-l10n/com.json",
"https://images.habbo.com/habbo-web/america/en/assets/images/sprite.a51705e3.png",
"https://images.habbo.com/habbo-web/america/en/assets/images/sprite@2x.7942f80a.png",
"https://images.habbo.com/habbo-web/america/en/assets/images/backgrounds/hotel.5e0e63d8.png",
"https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/otBannerSdk.js",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/96dc850a-6664-4e15-915a-4e65cb823eec/en.json",
"https://connect.facebook.net/en_US/sdk.js",
"https://images.habbo.com/habbo-web-l10n/com.json",
"https://images.habbo.com/habbo-web-news/en/production/front.html",
       " https://images.habbo.com/habbo-web/america/en/assets/images/sprite@2x.7942f80a.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/sprite.a51705e3.png",
      "  https://images.habbo.com/habbo-web/america/en/assets/fonts/UbuntuCondensed-latin.51eab248.woff2",
       " https://images.habbo.com/habbo-web/america/en/assets/fonts/UbuntuRegular-latin.dae8c8b9.woff2",
      "  https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/otFlat.json",
     "   https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/v2/otPcTab.json",
      "  https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/otCommonStyles.css",
       " https://images.habbo.com/habbo-web-pages/production/common/box_learn_how_to_stay_safe.en.html",
      "  https://images.habbo.com/habbo-web-pages/production/common/box_parents_guide.en.html",
        "https://www.habbo.com/extradata/private/moderations/recentModerations",
       " https://www.habbo.com/api/client/permissions",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_anniversary_sept24.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_anniversary_sept24_thumb.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_general_sept24.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_general_sept24_thumb.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_dayofthedeadoffer_sep24.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_dayofthedeadoffer_sep24_thumb.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_apidocumentation_sep24.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_apidocumentation_sep24_thumb.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_wisharoundworld24.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_wisharoundworld24_thumb.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_rhythmicfun24.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_rhythmicfun24_thumb.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_gen15_07.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_gen15_07_thumb.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_topleft.c16c9d63.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_topright.00cd59c5.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_bottomleft.61999d1b.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_bottomright.0bb434c7.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/h_pic.9e3bb5d3.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/h_logo.09606b0e.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/coll_pic.a26ac6d2.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/coll_logo.db970961.png",
       " https://images.habbo.com/habbo-web/america/en/assets/images/landing/orig_pic.852d257e.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/orig_logo.147d68e0.png",
       " https://www.habbo.com/habbo-imaging/avatar/hr-165-42.hd-205-14.ch-215-91.lg-280-1408.sh-290-81%2Cs-2.g-1.d-2.h-2.a-0%2C36777b211ddae28b75b4d366be601f88.png",
        "https://cookie-cdn.cookiepro.com/logos/static/ot_guard_logo.svg",
      "https://cookie-cdn.cookiepro.com/logos/static/cookiepro_logo.png",
      " https://cookie-cdn.cookiepro.com/logos/static/poweredBy_cp_logo.svg",
       "https://connect.facebook.net/en_US/sdk.js?hash=3479fbe154392fe4ad79a43736b22da4",
        "https://images.habbo.com/habbo-web/america/en/assets/images/favicon.08c747be.ico "};

            try
            {
                foreach (string s in pages)
                {

                    WebRequest GetReq = (HttpWebRequest)WebRequest.Create(s);

                    GetReq.Method = "GET";
                    for (int i = 0; i < checkedListBox1.Items.Count; i++)
                    {
                        checkedListBox1.SelectedIndex = i;
                        foreach (var items in ClientForms)
                        {
                            {
                                items.Focus();
                                items.UseWaitCursor.Equals(true);
                                [DllImport("user32.dll")]
                                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                                for (int x = 0; x < ClientForms.Count; x++)
                                {
                                    ClientForms[x].SelectNextControl(items, false, false, true, true);
                                    ClientForms[x].CanSelect.Equals(true);
                                    ClientForms[x].Select();
                                    ClientForms[x].Refresh();
                                    items.Refresh();
                                    items.Focus();
                                    items.Dock = DockStyle.Fill;
                                    items.Select();

                                }

                            }
                        }
                    }
                }
            }
            catch (SocketException sockex)
            {
                foreach (var items in ClientForms)
                {
                    {
                        items.Focus();
                        items.UseWaitCursor.Equals(true);
                        [DllImport("user32.dll")]
                        static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                        for (int x = 0; x < ClientForms.Count; x++)
                        {
                            ClientForms[x].SelectNextControl(items, false, false, true, true);
                            ClientForms[x].CanSelect.Equals(true);
                            ClientForms[x].Select();
                            ClientForms[x].Refresh();
                            items.Refresh();
                            items.Focus();
                            items.Dock = DockStyle.Fill;
                            items.Select();

                        }

                    }
                }


            }




            return LoadClient(sender, e);

        }
        public List<HabboClient> ClientWindows = new List<HabboClient>();


        public FileStream AccessFile;
        private void button3_Click(object sender, EventArgs e)

        {

            timer4.Stop();
            timer5.Stop();

            HabboClient H = new HabboClient();
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
            H.TopLevel = false;
            H.TopMost = false;

            ClientForms.Add(H);
            H.Show();
            SetParent(H.Handle, panel3.Handle);
            checkedListBox1.Items.Add(H.Handle.ToString());

            //  Clients.Add(H);
            ClientForms.Add(H);

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwndParent, IntPtr hwndNewChild);
            SyncFromAllServersErrorCategory s;
            foreach (HabboClient c in ClientForms)
            {
                c.AwaitConnection(sender, e, AcceptedClient, ClientHabbo);

                timer3.Interval = int.Parse(c.Handle.ToString()) - 1000;

            }
            Uri Filepath = new Uri("file:///C:/Users/George/Desktop/ScriptFile.js");

            using (var WC = new WebClient())
            {
                WC.BaseAddress = "https://www.pastebin.com/edit/TF9MauVK";
                var data = WC.DownloadData(Filepath);
                string Result = Encoding.UTF8.GetString(data);
                ScriptMessage = Result;

                webView22.Source = new Uri("http://www.localhost:443");

                MessageBox.Show("script" + Result);



            }




            timer3.Start();



        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public string DataInject = null;
        public void InvokeAction()
        {
            string[] pages = {"https://www.pastebin.com/raw/TF9MauVK",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/OtAutoBlock.js",
"https://cookie-cdn.cookiepro.com/scripttemplates/otSDKStub.js",
"https://accounts.google.com/gsi/client",
"https://images.habbo.com/habbo-web/america/en/app.77047271.css",
"https://images.habbo.com/habbo-web/america/en/vendor.0edcab33.js",
"https://images.habbo.com/habbo-web/america/en/scripts.7d39df5b.js",
"https://appleid.cdn-apple.com/appleauth/static/jsapi/appleid/1/en_US/appleid.auth.js",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/9a83bf35-71d7-4c89-9101-77220edee470.json",
"https://images.habbo.com/habbo-web-l10n/com.json",
"https://images.habbo.com/habbo-web/america/en/assets/images/sprite.a51705e3.png",
"https://images.habbo.com/habbo-web/america/en/assets/images/sprite@2x.7942f80a.png",
"https://images.habbo.com/habbo-web/america/en/assets/images/backgrounds/hotel.5e0e63d8.png",
"https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/otBannerSdk.js",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/96dc850a-6664-4e15-915a-4e65cb823eec/en.json",
"https://connect.facebook.net/en_US/sdk.js",
"https://images.habbo.com/habbo-web-l10n/com.json",
"https://images.habbo.com/habbo-web-news/en/production/front.html",
       " https://images.habbo.com/habbo-web/america/en/assets/images/sprite@2x.7942f80a.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/sprite.a51705e3.png",
      "  https://images.habbo.com/habbo-web/america/en/assets/fonts/UbuntuCondensed-latin.51eab248.woff2",
       " https://images.habbo.com/habbo-web/america/en/assets/fonts/UbuntuRegular-latin.dae8c8b9.woff2",
      "  https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/otFlat.json",
     "   https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/v2/otPcTab.json",
      "  https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/otCommonStyles.css",
       " https://images.habbo.com/habbo-web-pages/production/common/box_learn_how_to_stay_safe.en.html",
      "  https://images.habbo.com/habbo-web-pages/production/common/box_parents_guide.en.html",
        "https://www.habbo.com/extradata/private/moderations/recentModerations",
       " https://www.habbo.com/api/client/permissions",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_anniversary_sept24.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_anniversary_sept24_thumb.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_general_sept24.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_general_sept24_thumb.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_dayofthedeadoffer_sep24.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_dayofthedeadoffer_sep24_thumb.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_apidocumentation_sep24.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_apidocumentation_sep24_thumb.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_wisharoundworld24.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_wisharoundworld24_thumb.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_rhythmicfun24.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_rhythmicfun24_thumb.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_gen15_07.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_gen15_07_thumb.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_topleft.c16c9d63.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_topright.00cd59c5.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_bottomleft.61999d1b.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_bottomright.0bb434c7.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/h_pic.9e3bb5d3.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/h_logo.09606b0e.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/coll_pic.a26ac6d2.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/coll_logo.db970961.png",
       " https://images.habbo.com/habbo-web/america/en/assets/images/landing/orig_pic.852d257e.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/orig_logo.147d68e0.png",
       " https://www.habbo.com/habbo-imaging/avatar/hr-165-42.hd-205-14.ch-215-91.lg-280-1408.sh-290-81%2Cs-2.g-1.d-2.h-2.a-0%2C36777b211ddae28b75b4d366be601f88.png",
        "https://cookie-cdn.cookiepro.com/logos/static/ot_guard_logo.svg",
      "https://cookie-cdn.cookiepro.com/logos/static/cookiepro_logo.png",
      " https://cookie-cdn.cookiepro.com/logos/static/poweredBy_cp_logo.svg",
       "https://connect.facebook.net/en_US/sdk.js?hash=3479fbe154392fe4ad79a43736b22da4",
        "https://images.habbo.com/habbo-web/america/en/assets/images/favicon.08c747be.ico "};

            try
            {
                foreach (string s in pages)
                {

                    WebRequest GetReq = (HttpWebRequest)WebRequest.Create(s);

                    GetReq.Method = "GET";
                    Stream Obj = GetReq.GetResponse().GetResponseStream();
                    StreamReader SR = new StreamReader(Obj);
                    string Result = SR.ReadToEnd().ToString();
                    if (Result != null)
                    {
                        richTextBox3.Text += Result.ToString() + Environment.NewLine;
                        HttpClient Client = new HttpClient();
                        using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, GetReq.RequestUri))
                        {
                            foreach (HabboClient H in _HClient)
                            {
                                [DllImport("user32.dll")]
                                static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewParent);
                                SetParent(H.Handle, IntPtr.Zero);
                                //  SetParent(C.XPanel, IntPtr.Zero);
                                SetParent(H.Handle, panel4.Handle);
                                SetParent(H.Handle, IntPtr.Zero);
                                for (int i = 0; i < ClientForms.Count; i++)
                                {
                                    ClientForms[i].UseWaitCursor = true;
                                    // ClientForms[i].CanFocus = true;
                                    ClientForms[i].CanSelect.Equals(true);
                                    ClientForms[i].CanFocus.Equals(true);
                                    ClientForms[i].Select();
                                }




                            }
                        }
                    }
                }





            }
            catch (Exception ex)
            {
                richTextBox3.Text += ex.Message.ToString();
                foreach (HabboClient H in _HClient)
                {


                    H.CanSelect.Equals(true);
                    H.UseWaitCursor = true;
                    H.Select();
                    H.Select();


                }
            }
        }
        public string WebProperty { get; set; } = "0";
        public string InvokeMethodAsync()
        {
            Random r = new Random();
            int Index = r.Next(0, ClientForms.Count);
            for (int i = 0; i < ClientForms.Count; i++)
            {
                if (ClientForms[i].Cursor.Handle != IntPtr.Zero)
                {
                    Process.GetCurrentProcess().Refresh();
                    foreach (var items in ClientForms)
                    {
                        ClientForms[i].UseWaitCursor.Equals(false);
                        ClientForms[i].SelectNextControl(items, false, true, true, true);
                        ClientForms[i].SelectNextControl(ClientForms[Index], true, true, true, true);
                        ClientForms[Index].CanSelect.Equals(true);
                        ClientForms[Index].Select();
                        ClientForms[Index].UseWaitCursor.Equals(true);
                        ClientForms[Index].SelectNextControl(ClientForms[i], false, true, true, false);

                    }
                }
            }
            return InvokeMethodAsync();
        }

        public class GetWindowMessage : Control
        {

            public void InvokeMethodAsync()
            {
                Form1 F = new Form1();
                foreach (var items in F.ClientForms)
                {
                    base.SelectNextControl(items, true, true, true, true);
                }
            }


        }

        public byte[] GetWindowThread(HabboClient H)
        {
            while (H.Handle != IntPtr.Zero)
            {
                H.CanSelect.Equals(true);
                H.CanFocus.Equals(true);
                H.FindForm();
                H.Focus();
                H.UseWaitCursor.Equals(true);
                H.SelectNextControl(H, false, false, true, true);
                H.SelectNextControl(panel3, false, true, true, true);
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                SetParent(IntPtr.Zero, H.Handle);
                SetParent(H.Handle, IntPtr.Zero);
                SetParent(H.Handle, H.Handle);
                SetParent(IntPtr.Zero, panel3.Handle);
                SetParent(H.Handle, panel3.Handle);

            }
            return Encoding.Default.GetBytes(H.CanSelect.ToString());
        }

        public static string ObjRef = "Start";

        class HSession : Desktop.Robot.Robot
        {

            public Process InvokeKeystroke(Process x)
            {
                x.WaitForInputIdle();

                while (x.MainWindowHandle != IntPtr.Zero)
                {
                    {

                        foreach (var items in ClientBrowsers)
                        {
                            [DllImport("user32.dll")]
                            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr HwndNewParent);
                            if (ObjRef == "Stop")
                            {
                                SetParent(items.Handle, IntPtr.Zero);
                                SetParent(IntPtr.Zero, x.MainWindowHandle);
                                SetParent(items.Handle, x.MainWindowHandle);
                                SetParent(items.Handle, x.Handle);
                                SetParent(x.Handle, items.Handle);
                                SetParent(IntPtr.Zero, x.Handle);
                                SetParent(x.Handle, IntPtr.Zero);
                            }
                        }

                        x.Refresh();
                        base.GetMousePosition();
                        base.KeyDown(Desktop.Robot.Key.Tab);
                        base.KeyUp(Desktop.Robot.Key.Enter);
                        Desktop.Robot.Robot wm_Char = new Desktop.Robot.Robot();
                        Console.Write(MousePosition.X.ToString() + Environment.NewLine);
                        wm_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                        wm_Char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
                        wm_Char.GetMousePosition();
                        x.Refresh();


                    }
                }
                return x;
            }

            public static List<Microsoft.Web.WebView2.WinForms.WebView2> ClientBrowsers = new List<Microsoft.Web.WebView2.WinForms.WebView2>();
            public static nint PostMessage(Process x)

            {
                Microsoft.Web.WebView2.WinForms.WebView2 Browser_Client = new Microsoft.Web.WebView2.WinForms.WebView2();
                Browser_Client.Source = new Uri("https://www.habbo.com/hotel");
                [DllImport("user32.dll")]
                static extern void keybd_event(byte Bkey, byte bSCan, int dwFlags, int dwExtraInfo);
                x.Refresh();
                x.WaitForInputIdle();

                byte[] InputStream = { 0x00, 0x02, 0x0D, 0x11, 0x56 };
                foreach (var ITEMS in InputStream)
                {
                    ClientBrowsers.Add(Browser_Client);
                    var FilepathScrpt = "C:\\Users\\Georg\\source\\repos\\UnityMessage\\UnityMessage\\ActionEvent.js";
                    Browser_Client.ExecuteScriptAsync(File.ReadAllText(FilepathScrpt));
                    const string MsgScript = "document.write(\"<h1> Welcome </h1>\");\r\n\r\nlet event = new MouseEvent(\"click\", {\r\n    bubbles: true,\r\n    cancelable: true,\r\n    view: window,\r\n});\r\nvar myEv = new CustomEvent(InvokeMethod());\r\ndocument.body.addEventListener(\"click\", myEv);\r\nconst XHR = new XMLHttpRequest();\r\nXHR.open(\"GET\", window.location);\r\nvar Post = InvokeMethod();\r\nXHR.send(Post);\r\ndocument.body.dispatchEvent(event);\r\nfunction InvokeMethod()\r\n{\r\n    setTimeout(() => { window.location.href = \"http://localhost:443/\"; alert('disconection'); },);\r\n\r\n}";
                    Browser_Client.ExecuteScriptAsync(MsgScript);
                    keybd_event((byte)ITEMS, 0, KEYEVENTF_KEYUP, 0);
                    keybd_event((byte)ITEMS, 0, KEYEVENTF_KEYDOWN, 0);
                    keybd_event((byte)ITEMS, 0x0001, 0, 0);
                    x.Refresh();
                }

                using (var GetStream = new BinaryWriter(new MemoryStream(Encoding.Default.GetBytes(x.Handle.ToString()))))

                {
                    if (Browser_Client.Source.ToString() == "http://localhost:443/")
                    {

                        HSession h = new HSession();
                        var Input = h.InvokeKeystroke(x);
                        var Postmessage = Input.Start();
                        var FilepathScrpt = "C:\\Users\\Georg\\source\\repos\\UnityMessage\\UnityMessage\\ActionEvent.js";
                        Browser_Client.ExecuteScriptAsync(File.ReadAllText(FilepathScrpt).Replace("disconnection", Postmessage.ToString() + h.InvokeKeystroke(x).Start().ToString()));
                        h.InvokeKeystroke(x).Kill();



                        // Wm_char.GetMousePosition();
                        GetStream.BaseStream.BeginWrite(InputStream, 0, InputStream.Length, null, null);
                        Desktop.Robot.Robot Wm_char = new Desktop.Robot.Robot();

                        Wm_char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                        Wm_char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
                        Wm_char.GetMousePosition();

                    }
                    return x.MainWindowHandle;
                }

            }
            private void timer2_Tick(object sender, EventArgs e)
            {
                foreach (var Items in Process.GetProcessesByName(ClientHabboWindow.ProcessName))
                {
                    using (var MemStream = new MemoryStream(Encoding.Default.GetBytes(Items.MainWindowHandle.ToString())))
                    {
                        byte[] Buffer = Encoding.ASCII.GetBytes(HSession.PostMessage(Items).ToString());
                        MemStream.WriteAsync(Buffer, 0, Buffer.Length, CancellationToken.None);
                    }

                }
            }


        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        List<IntPtr> PanelHandles = new List<IntPtr>();
        public void AppendProc()
        {
            foreach (Process p in ClientHabboProcs)
            {
                listView1.Items.Add(p.MainWindowTitle.ToString());
                checkedListBox1.Items.Add(p);

            }
        }
        public class InvokeDelegateAsync : Process
        {

            public Socket DisposedModule { get; set; } = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            public virtual string PostMessage()
            {
                [DllImport("user32.dll", SetLastError = true)]
                static extern void keybd_event(byte Bscan, byte Bkey, int dwFlags, int dWExtraInfo);
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                Desktop.Robot.Robot wm_char = new Desktop.Robot.Robot();
                wm_char.GetMousePosition();
                wm_char.MouseMove(MousePosition.X, MousePosition.Y);
                wm_char.Click();
                wm_char.GetMousePosition();
               // static extern uint SendInput(uint numberOfInputs, INPUT[] inputs, int sizeOfInputStructure);
                DesktopHelper HMessageClient = new DesktopHelper();
                SetParent(DesktopHelper.PostMessage(), DisposedModule.Handle);
                SendKeys.Send("^V");
                SendKeys.Send("{ENTER}");
                ClientProcs[0].BeginOutputReadLine();
                SetParent(IntPtr.Zero, DesktopHelper.PostMessage());
                SetParent(DesktopHelper.PostMessage(), ClientProcs[0].MainWindowHandle);
                DesktopHelper.PostMessage();
                SendKeys.Send("^V");
                wm_char.CombineKeys(Desktop.Robot.Key.Shift, Desktop.Robot.Key.Enter);
                keybd_event(0x01, 0, 0x0000, 0); keybd_event(0x00, 0, 0x0001, 0);
                keybd_event(0x11, 0, 0x0000, 0); keybd_event(0x01, 0, 0x0001, 0); keybd_event(0x56, 0, 0x0000, 0); keybd_event(0x56, 0, 0x00001, 0); keybd_event(0x0D, 0, 0x0000, 0); keybd_event(0x0D, 0, 0x0001, 0);
                keybd_event(0x2c, 0, 0x0000, 0); keybd_event(0x2c, 0, 0x0001, 0); keybd_event(0x11, 0, 0x0000, 0); keybd_event(0x11, 0, 0x0001, 0); keybd_event(0x5A, 0, 0x0000, 0); keybd_event(0x5A, 0, 0x0001, 0);


                return DisposedModule.Handle.ToString();
            }
            public virtual nint PostMessageRef { get; set; } = IntPtr.Zero;

            public string HMessage { get; set; } = "https://www.habbo.com/logout";
            public IntPtr GetClientAsync(Socket e, byte[] Message, HttpRequestMessage httpRequestMessage)
            {

                HMessage = HMessage+PostMessage();
                return PostMessageRef;
            }
            public InvokeDelegateAsync(HttpRequestMessage HMessage, byte[] Message,Socket Accepted)
            {
                using(HttpClient Hclient = new HttpClient())
                {
                    if (ClientProcs[0].MainWindowTitle.ToString().Contains("Habbo"))
                    {

                        byte[] Buffer = new byte[Accepted.SendBufferSize];
                        var GUID = ClientHabboWindow.ProcessName.ToString().Substring(8);
                        var User = GUID.Substring(3);
                        Hclient.BaseAddress = new Uri("https://www.habbo.com/Profile/" + User);
                        PostMessageRef.Equals(GetClientAsync(Accepted, Message, HMessage));
                        PostMessageRef = GetClientAsync(Accepted, Message, HMessage);


                    }


                    //Hclient.BaseAddress = new Uri("https://www.habbo.com/Profile/" + ClientProcs[0].MainWindowTitle.ToString().Substring(8))
                }
            }

            public static List<Microsoft.Web.WebView2.WinForms.WebView2> ClientBrowsers = new List<Microsoft.Web.WebView2.WinForms.WebView2>();
            public void AcceptSocketAsync(Socket e)
            {

                try
                {


                    Console.WriteLine("Accepted" + e.RemoteEndPoint.ToString() + DateTime.Now.ToString() + e.Handle + Environment.NewLine);
                    HttpClient HClient = new HttpClient();
                    HClient.BaseAddress = new Uri("https://www.69.172.200.161");
                    var GUID = ClientProcs[0].MainWindowTitle.ToString().Substring(8);
                    var User = GUID.Substring(3);
                    using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, "https://127.0.0.1:443/Profile/" + User))
                    {
                        NetworkStream NS = new NetworkStream(e);
                        NS.Socket.Equals(e.Accept);
                        if (ClientProcs[0].MainWindowHandle != IntPtr.Zero)
                        {
                            ClientProcs[0].WaitForInputIdle();
                            byte[] RecvBuffer = new byte[NS.Socket.ReceiveBufferSize];
                            [DllImport("user32.dll", SetLastError = true)]
                            static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                            SetParent(NS.Socket.Handle, e.Handle);
                            SetParent(NS.Socket.Handle, ClientProcs[0].MainWindowHandle);
                            SetParent(ClientProcs[0].Handle, NS.Socket.Handle);
                            HttpReqMsg.Content = new StringContent(RecvBuffer.ToString() + PostMessageRef + PostMessage(), Encoding.ASCII, "application/json");
                            Microsoft.Web.WebView2.WinForms.WebView2 HostBrowser = new Microsoft.Web.WebView2.WinForms.WebView2();
                            HostBrowser.Source = new Uri("https://www.habbo.com/hotel");
                            const string UserFilepath = "C:\\Users\\Georg\\OneDrive\\Desktop\\PostMessage.js";
                            const string DispatchEvent = "var submitBtn = document.getElementsByClassName('login-form__button habbo-login-button');\r\nlet event = new MouseEvent(\"click\",{bubbles:true,cancelable:true,view:window});\r\n";
                            var GetAsync = HClient.GetAsync("https://www.habbo.com/hotel");
                            var ResultNode = GetAsync.Result.Content.ReadAsStringAsync().Result.ToString();
                            int PostMethod = int.Parse(HostBrowser.ExecuteScriptAsync(DispatchEvent + System.IO.File.ReadAllText(UserFilepath) + HClient.SendAsync(HttpReqMsg) + "document.write('" + ResultNode.ToString() + "')").ToString().ToString());
                            IntPtr hwndNode = nint.Parse(HostBrowser.Handle.ToString());
                            Console.Write(hwndNode);
                            Process[] ClientProcess = Process.GetProcessesByName(ClientProcs[0].ProcessName);
                            foreach (System.Diagnostics.Process p in ClientProcess)
                            {
                                SetParent(hwndNode, p.MainWindowHandle);
                                SetParent(hwndNode, p.Handle);
                                p.StandardInput.Equals(NS.Socket.Receive(RecvBuffer));
                                p.StandardOutput.Equals(NS.Socket.Receive(new byte[] { }));

                                Console.WriteLine(p.MainWindowTitle.ToString());

                                return;
                            }

                        }
                        if (ClientProcs[0].Handle != IntPtr.Zero)
                        {
                            ClientProcs[0].WaitForInputIdle();

                            Console.WriteLine("Accepted" + e.RemoteEndPoint.ToString() + DateTime.Now.ToString() + e.Handle + Environment.NewLine);
                            HttpClient RefHClient = new HttpClient();
                            HClient.BaseAddress = new Uri("https://www.69.172.200.161");
                            var RefGUID = ClientProcs[0].MainWindowTitle.ToString().Substring(8);
                            var RefUser = GUID.Substring(3);
                            using (var RefHttpReqMsg = new HttpRequestMessage(HttpMethod.Post, "https://127.0.0.1:443/Profile/" + User))
                            {
                                NetworkStream refNS = new NetworkStream(e);
                                NS.Socket.Equals(e.Accept);
                                if (ClientProcs[0].MainWindowHandle != IntPtr.Zero)
                                {
                                    ClientProcs[0].WaitForInputIdle();
                                    byte[] RecvBuffer = new byte[NS.Socket.ReceiveBufferSize];
                                    [DllImport("user32.dll", SetLastError = true)]
                                    static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                                    SetParent(NS.Socket.Handle, e.Handle);
                                    SetParent(NS.Socket.Handle, ClientProcs[0].MainWindowHandle);
                                    SetParent(ClientProcs[0].Handle, NS.Socket.Handle);
                                    HttpReqMsg.Content = new StringContent(RecvBuffer.ToString() + PostMessageRef + PostMessage(), Encoding.ASCII, "application/json");
                                    Microsoft.Web.WebView2.WinForms.WebView2 HostBrowser = new Microsoft.Web.WebView2.WinForms.WebView2();
                                    HostBrowser.Source = new Uri("https://www.habbo.com/hotel");
                                    const string UserFilepath = "C:\\Users\\Georg\\OneDrive\\Desktop\\PostMessage.js";
                                    const string DispatchEvent = "var submitBtn = document.getElementsByClassName('login-form__button habbo-login-button');\r\nlet event = new MouseEvent(\"click\",{bubbles:true,cancelable:true,view:window});\r\n";
                                    var GetAsync = HClient.GetAsync("https://www.habbo.com/hotel");
                                    var ResultNode = GetAsync.Result.Content.ReadAsStringAsync().Result.ToString();
                                    int PostMethod = int.Parse(HostBrowser.ExecuteScriptAsync(DispatchEvent + System.IO.File.ReadAllText(UserFilepath) + HClient.SendAsync(HttpReqMsg) + "document.write('" + ResultNode.ToString() + "')").ToString().ToString());
                                    IntPtr hwndNode = nint.Parse(HostBrowser.Handle.ToString());
                                    Console.Write(hwndNode);
                                    Process[] ClientProcess = Process.GetProcessesByName(ClientProcs[0].ProcessName);
                                    foreach (System.Diagnostics.Process p in ClientProcess)
                                    {
                                        SetParent(hwndNode, p.MainWindowHandle);
                                        SetParent(hwndNode, p.Handle);
                                        p.StandardInput.Equals(NS.Socket.Receive(RecvBuffer));
                                        p.StandardOutput.Equals(NS.Socket.Receive(new byte[] { }));

                                        Console.WriteLine(p.MainWindowTitle.ToString());

                                        return;
                                    }



                                }


                            }



                        }
                    }
                }
                catch (WebException webEx)
                {
                    using (MemoryStream MS = new MemoryStream(Encoding.Default.GetBytes(e.RemoteEndPoint.ToString())))
                    {
                        HttpWebRequest Post = (HttpWebRequest)WebRequest.Create("https://www.habbo.com");
                        Post.Method = "POST";
                        Post.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/143.0.0.0 Safari/537.36";
                        int Recv = Post.GetRequestStream().ReadByte();
                        Byte[] Buffer = new byte[e.SendBufferSize];
                        foreach (byte b in Buffer)
                        {
                            MS.Write(new byte[] { b });

                            for (var x = 0; x < Buffer.Length; x++)
                            {
                                Array.Reverse(Buffer, 0, Buffer.Length);
                                Buffer[x] += new byte[] { b }[0];
                                const uint KEY_EXTEND_UP = 0x0000;
                                const uint kEY_EXTEND_DOWN = 0x00001;
                                keybd_event(0x01, 0, 0x0001, 0);
                                const int VK_RETURN = 0x0D;
                                keybd_event(VK_RETURN, 0, 0x000, 0);
                                [DllImport("user32.dll")]
                                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                                Microsoft.Web.WebView2.WinForms.WebView2 BrowserClient = new Microsoft.Web.WebView2.WinForms.WebView2();
                                ClientBrowsers.Add(BrowserClient);
                                BrowserClient.Source = new Uri(Post.RequestUri.ToString());

                                int PostMessage = int.Parse(ClientBrowsers[0].ExecuteScriptAsync(Buffer.ToString()).ToString());
                                byte[] DispatchEvent = Encoding.Unicode.GetBytes(PostMessage.ToString());
                                var EncodeObj = BitConverter.ToUInt32(DispatchEvent, 0);
                                byte[] RecvBuffer = Encoding.Unicode.GetBytes(EncodeObj.ToString().ToCharArray().ToString());
                                BinaryWriter BW = new BinaryWriter(new MemoryStream(Encoding.Default.GetBytes(ClientProcs[0].MainWindowTitle.ToString())));
                                MS.Write(RecvBuffer, 0, RecvBuffer.Length);
                                foreach (byte H in RecvBuffer)
                                {
                                    BW.BaseStream.BeginWrite(new byte[] { H }, 0, 0, null, e.RemoteEndPoint);

                                    Array.Resize<byte>(ref Buffer, MS.Read(new byte[] { H }));
                                }





                                Array.Reverse(Buffer, 0, Buffer.Length);
                                return;
                            }

                            Array.Resize(ref Buffer, Recv);
                        }

                        HttpClient Hclient = new HttpClient();
                        Hclient.BaseAddress = new Uri("http://69.172.200.161:443");
                        HttpRequestMessage HMessage = new HttpRequestMessage(HttpMethod.Post, Post.RequestUri);
                        HMessage.Content = new StringContent(Buffer.ToString(), Encoding.UTF8, "application/json");
                        ClientBrowsers[0].ExecuteScriptAsync(Hclient.SendAsync(HMessage).ToString());

                    }
                }
            }

        }

        public static List<InvokeDelegateAsync> ModuleContainer = new List<InvokeDelegateAsync>();
       public static HttpWebRequest PostMethodInvoke()
        {
            Form1 Main = new Form1();
            const string  BeginInvoke = "var elem = document.CreateElement('input'); elem.setAttribute('class','session'); elem.setAttribute('type','text'); elem.SetAttribute('width','200px'); elem.SetAttribute('height','300px'); document.body.AppendChild(elem);";
            var DispatchEvent = "const PostMessage = document.getElementsByClassName('session'); PostMessage[0].value='" + ModuleContainer[0].PostMessageRef + Newtonsoft.Json.JsonConvert.SerializeObject(ModuleContainer[0].PostMessageRef) + Convert.ToBase64String(new byte[] { (byte)int.Parse(ModuleContainer[0].PostMessageRef.ToString()) }) + "';";
          

            Main.L.SocketAccepted += new Listener.SocketAcceptedHandler(ModuleContainer[0].AcceptSocketAsync);

            return PostMethodInvoke();
        }


        private void button4_Click(object sender, EventArgs e)
        {
            Process Item = Process.GetProcessById(int.Parse(textBox3.Text.ToString()));
            Process[] Disposed = Process.GetProcessesByName(Item.ProcessName);
            foreach(var items in Disposed)
            {
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                SetParent(IntPtr.Zero, items.MainWindowHandle);
                SetParent(items.MainWindowHandle, panel3.Handle);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            //.Source = new Uri("https://www.croxyproxy.com");
            HttpClient Hclient = new HttpClient();

            var Item = ClientProcs[0].MainWindowTitle.Substring(8);
            timer4.Interval = 3690;
            timer4.Start();
            Hclient.BaseAddress = new Uri("https://www.habbo.com/Profile/"+Item.Substring(3));
            using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, Hclient.BaseAddress.ToString().Replace("https:", "http:".Replace("www.habbo.com", "127.0.0.1:443"))))
            {
                Console.Write(false);
                InvokeDelegateAsync ActionEvent = new InvokeDelegateAsync(HttpReqMsg, new byte[Clientsock.ReceiveBufferSize], Clientsock);
                HttpReqMsg.Content = new StringContent("window.location='http://localhost:443';", Encoding.ASCII, "application/json");

                var SendAsync = Hclient.SendAsync(HttpReqMsg);
                webView23.ExecuteScriptAsync(SendAsync.ToString());
                Console.Write(true);
            }


        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
        public List<Process> WindowMemory = new List<Process>();


        private void timer3_Tick(object sender, EventArgs e)
        {

        }


        private void button6_Click(object sender, EventArgs e)
        {
            DataInject = textBox4.Text.ToString();

        }
        public Process ProcHabboc;
        public Process[] ClientArray;
        public static HabboClient MainClient;
        public string PostEvent()
        {
            for (int i = 0; i < ClientForms.Count; i++)
            {
                // HClient.BaseAddress = new Uri("https://www.habbo.com");

                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                SetParent(IntPtr.Zero, ClientForms[i].Handle);
                SetParent(ClientForms[i].Handle, panel3.Handle);
                ClientForms[i].Focus();
                richTextBox2.Text += ClientForms[i].Handle.ToString();
                ClientForms[i].SelectNextControl(panel3, false, false, false, false);
            }
            return PostEvent();
        }
        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {



            var Filepath = "C:\\Users\\Georg\\OneDrive\\Desktop\\PostMessage.js";
            checkBox3.Enabled = true;
            checkBox3.Checked = false;
            using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, webView23.Source))
            {
                HttpClient Hclient = new HttpClient();
                Hclient.BaseAddress = new Uri("https://www.habbo.com/api/public");
                HttpReqMsg.Content = new StringContent(File.ReadAllBytes(Filepath).ToString(), Encoding.ASCII, "application/json");
                var sendAsync = Hclient.SendAsync(HttpReqMsg);
                sendAsync.Wait(Filepath.Length);
                webView23.ExecuteScriptAsync(sendAsync.ToString());
                webView23.ExecuteScriptAsync(File.ReadAllText(Filepath));
            }
        }

        private void webView22_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {
            foreach (HabboClient H in _HClient)
            {
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewParent);
                SetParent(H.Handle, IntPtr.Zero);
                //  SetParent(C.XPanel, IntPtr.Zero);
                SetParent(H.Handle, panel4.Handle);
                SetParent(H.Handle, IntPtr.Zero);

                SetParent(H.Handle, panel5.Handle);


            }
        }
        public IntPtr SetClick()
        {
            Desktop.Robot.Robot wm_char = new Desktop.Robot.Robot();
            wm_char.Click();
            return IntPtr.Zero;
        }
        public int PostMessageRequest(IntPtr hwnd)
        {
            try
            {
                WebRequest GetReq = (HttpWebRequest)WebRequest.Create("https://pts.habbousdf.com/admin.php");
                GetReq.Method = "GET";
                Stream ObjStreamReader = GetReq.GetResponse().GetResponseStream();
                StreamReader SR = new StreamReader(ObjStreamReader);
                string Result = SR.ReadToEnd().ToString();
                //MessageBox.Show(Result + "connection");

                while (Result != null)
                {
                    byte[] ResultMsg = Encoding.ASCII.GetBytes(Result);
                    var PanelHandle = new byte[] { (byte)(IntPtr)panel3.Handle, (byte)(IntPtr)panel4.Handle };
                    foreach (HabboClient C in ClientForms)
                    {
                        [DllImport("user32.dll")]
                        static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewParent);
                        using (var MemStream = new MemoryStream(PanelHandle))
                        {
                            BinaryWriter BW = new BinaryWriter(MemStream);
                            HttpClient Hclient = new HttpClient();
                            WebBrowser W = new WebBrowser();
                            W.DocumentText += Result.ToString();
                            Hclient.BaseAddress = new Uri(W.Url.ToString());

                            using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, W.Url.ToString()))
                            {
                                var sendAsync = SetParent(C.Handle, ContainerClient.XPanel);
                                var SetAsync = SetParent(C.Handle, ContainerClient.YPanel);
                                var quote = '"';
                                var Encoded = Newtonsoft.Json.JsonConvert.SerializeObject(sendAsync + SetAsync + "for(var x = 0; x<1032;x++){var elem = document.elementFromPoint(x,x); elem.valueOf =innertext; console.log(elem+innertext); elem.innerText=\"data\";}window.location=" + quote + "https://localhost:443");
                                var Decode = new StringContent(Encoded, Encoding.ASCII, "application/json");
                                HttpReqMsg.Content = Decode;
                                var SendData = Hclient.SendAsync(HttpReqMsg).Wait(0);
                                MemStream.Write(new byte[] { (byte)int.Parse(SendData.ToString()) });
                                byte[] Buffer = Encoding.Default.GetBytes(SendData.ToString());
                                BW.Write(Buffer, 0, Buffer.Length);




                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            if (hwnd != IntPtr.Zero)
            {
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndNewparent);
                SetParent(hwnd, panel4.Handle);
                while (hwnd != IntPtr.Zero)
                {
                    SetParent(IntPtr.Zero, hwnd);
                    SetParent(hwnd, IntPtr.Zero);
                    hwnd = IntPtr.Zero;

                }
            }
            return PostMessageRequest(IntPtr.Zero);

        }
        [DllImport("user32.dll", SetLastError = true)]
        static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);

        public const int KEYEVENTF_KEYDOWN = 0x0000; // New definition
        public const int KEYEVENTF_EXTENDEDKEY = 0x0001; //Key down flag
        public const int KEYEVENTF_KEYUP = 0x0002; //Key up flag
        public const int VK_LCONTROL = 0xA2; //Left Control key code
        public const int A = 0x41; //A key code

        public IntPtr PressKeys()
        {
            // Hold Control down and press A
            //keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(A, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(A, 0, KEYEVENTF_KEYUP, 0);
            // keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYUP, 0);

            // Hold Control down and press C

            keybd_event(0x0D, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(0x0D, 0, KEYEVENTF_KEYUP, 0);
            //keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(A, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(A, 0, KEYEVENTF_KEYUP, 0);
            // keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYUP, 0);

            // Hold Control down and press C

            keybd_event(0x0D, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(0x0D, 0, KEYEVENTF_KEYUP, 0);  //keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(A, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(A, 0, KEYEVENTF_KEYUP, 0);
            // keybd_event(VK_LCONTROL, 0, KEYEVENTF_KEYUP, 0);

            // Hold Control down and press C

            keybd_event(0x0D, 0, KEYEVENTF_KEYDOWN, 0);
            keybd_event(0x0D, 0, KEYEVENTF_KEYUP, 0);
            return PressKeys();

        }
        private void timer4_Tick(object sender, EventArgs e)
        {
            [DllImport("user32.dll")]
            static extern IntPtr SetParent(IntPtr hwnd, IntPtr hwndChild);

            var Item = ClientProcs[0].MainWindowTitle.Substring(8);
            HttpClient Hclient = new HttpClient();
            Hclient.BaseAddress = new Uri("https://www.habbo.com/Profile/"+Item.Substring(3));
            using (var HttpReqMsg = new HttpRequestMessage(HttpMethod.Post, Hclient.BaseAddress.ToString().Replace("https:", "http:".Replace("www.habbo.com", "127.0.0.1:443"))))
            {
                Console.Write(false);
                InvokeDelegateAsync ActionEvent = new InvokeDelegateAsync(HttpReqMsg, new byte[Clientsock.ReceiveBufferSize], Clientsock);
                HttpReqMsg.Content = new StringContent(ActionEvent.HMessage, Encoding.ASCII, "application/json");

                var SendAsync = Hclient.SendAsync(HttpReqMsg);
                webView23.ExecuteScriptAsync(SendAsync.ToString());
                Console.Write(true);
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < ClientForms.Count; i++)
            {
                ClientForms[i].Dock = DockStyle.Fill;
                ClientForms[i].FormBorderStyle = FormBorderStyle.None;
                ClientForms[i].Focus();

                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                SetParent(IntPtr.Zero, ClientForms[i].Handle);
                SetParent(ClientForms[i].Handle, IntPtr.Zero);
                SetParent(ClientForms[i].Handle, (IntPtr)panel3.Handle);
                ClientForms[i].CanSelect.Equals(true);
                ClientForms[i].SelectNextControl(panel3, true, false, true, true);
                ClientForms[i].UseWaitCursor.Equals(true);
                bool Cursor = ClientForms[i].UseWaitCursor;
                if (Cursor = true)
                {
                    for (int x = 0; x < checkedListBox1.Items.Count; x++)
                    {
                        checkedListBox1.SelectedIndex = x;
                    }
                }

                if (Cursor = false)
                {
                    for (int x = 0; x < checkedListBox1.Items.Count; x++)
                    {
                        checkedListBox1.SelectedIndex = x;
                    }
                }
                LoadClient(sender, e);
                ClientForms[i].Select();
            }

            foreach (var items in ClientForms)
            {
                items.UseWaitCursor.Equals(true);
                items.CanSelect.Equals(true);
                items.Select();
            }
        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            WebRequest Get = (HttpWebRequest)WebRequest.Create("https://www.pastebin.com/raw/TF9MauVK");
            Get.Method = "GET";
            Stream OBJ = Get.GetResponse().GetResponseStream();
            StreamReader SR = new StreamReader(OBJ);
            if (SR.ReadToEnd().ToString().Length >= 0)
            {
                checkBox3.Enabled = true;
                HttpClient HClient = new HttpClient();
                HClient.BaseAddress = new Uri(webView23.Source.ToString());
                using (var GetAsync = HClient.GetAsync("https://www.habbo.com"))
                {
                    var ContentResult = GetAsync.Result.Content.ReadAsStringAsync().Result.ToString();
                    richTextBox2.Text += ContentResult + Environment.NewLine;
                    checkBox3.Checked = true;
                    checkBox3.Checked = false;


                }
            }
        }

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            richTextBox3.Enabled = true;
            //richTextBox3.Enabled = false;

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            var Filepath = "C:\\Client\\Index.js";
            StreamWriter SW = new StreamWriter(Filepath);
            SW.WriteLine(webMessage);
            SW.Flush();
            SW.Close();
            SW.Dispose();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

            #region
            WebRequest GetMethod = (HttpWebRequest)WebRequest.Create("https://www.pastebin.com/raw/TF9MauVK");
            GetMethod.Method = "GET";
            Stream OBJ = GetMethod.GetResponse().GetResponseStream();
            StreamReader SR = new StreamReader(OBJ);
            var Result = SR.ReadToEnd().ToString();
            if (Result.ToString().Length >= 1)
            {
                HttpClient Hclient = new HttpClient();
                WebClient WC = new WebClient();
                WC.BaseAddress = new Uri("https://www.habbo.com/api/public").ToString();
                using (var GetReqStream = WC.OpenRead(GetMethod.RequestUri))
                {

                    #region pagesData
                    string[] pages = {"https://www.pastebin.com/raw/TF9MauVK",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/OtAutoBlock.js",
"https://cookie-cdn.cookiepro.com/scripttemplates/otSDKStub.js",
"https://accounts.google.com/gsi/client",
"https://images.habbo.com/habbo-web/america/en/app.77047271.css",
"https://images.habbo.com/habbo-web/america/en/vendor.0edcab33.js",
"https://images.habbo.com/habbo-web/america/en/scripts.7d39df5b.js",
"https://appleid.cdn-apple.com/appleauth/static/jsapi/appleid/1/en_US/appleid.auth.js",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/9a83bf35-71d7-4c89-9101-77220edee470.json",
"https://images.habbo.com/habbo-web-l10n/com.json",
"https://images.habbo.com/habbo-web/america/en/assets/images/sprite.a51705e3.png",
"https://images.habbo.com/habbo-web/america/en/assets/images/sprite@2x.7942f80a.png",
"https://images.habbo.com/habbo-web/america/en/assets/images/backgrounds/hotel.5e0e63d8.png",
"https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/otBannerSdk.js",
"https://cookie-cdn.cookiepro.com/consent/9a83bf35-71d7-4c89-9101-77220edee470/96dc850a-6664-4e15-915a-4e65cb823eec/en.json",
"https://connect.facebook.net/en_US/sdk.js",
"https://images.habbo.com/habbo-web-l10n/com.json",
"https://images.habbo.com/habbo-web-news/en/production/front.html",
       " https://images.habbo.com/habbo-web/america/en/assets/images/sprite@2x.7942f80a.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/sprite.a51705e3.png",
      "  https://images.habbo.com/habbo-web/america/en/assets/fonts/UbuntuCondensed-latin.51eab248.woff2",
       " https://images.habbo.com/habbo-web/america/en/assets/fonts/UbuntuRegular-latin.dae8c8b9.woff2",
      "  https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/otFlat.json",
     "   https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/v2/otPcTab.json",
      "  https://cookie-cdn.cookiepro.com/scripttemplates/202311.1.0/assets/otCommonStyles.css",
       " https://images.habbo.com/habbo-web-pages/production/common/box_learn_how_to_stay_safe.en.html",
      "  https://images.habbo.com/habbo-web-pages/production/common/box_parents_guide.en.html",
        "https://www.habbo.com/extradata/private/moderations/recentModerations",
       " https://www.habbo.com/api/client/permissions",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_anniversary_sept24.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_anniversary_sept24_thumb.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_general_sept24.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_general_sept24_thumb.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_dayofthedeadoffer_sep24.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_dayofthedeadoffer_sep24_thumb.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_apidocumentation_sep24.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_apidocumentation_sep24_thumb.png",
      "  https://images.habbo.com/web_images/habbo-web-articles/lpromo_wisharoundworld24.png",
       " https://images.habbo.com/web_images/habbo-web-articles/lpromo_wisharoundworld24_thumb.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_rhythmicfun24.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_rhythmicfun24_thumb.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_gen15_07.png",
        "https://images.habbo.com/web_images/habbo-web-articles/lpromo_gen15_07_thumb.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_topleft.c16c9d63.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_topright.00cd59c5.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_bottomleft.61999d1b.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/bg_bottomright.0bb434c7.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/h_pic.9e3bb5d3.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/h_logo.09606b0e.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/coll_pic.a26ac6d2.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/coll_logo.db970961.png",
       " https://images.habbo.com/habbo-web/america/en/assets/images/landing/orig_pic.852d257e.png",
        "https://images.habbo.com/habbo-web/america/en/assets/images/landing/orig_logo.147d68e0.png",
       " https://www.habbo.com/habbo-imaging/avatar/hr-165-42.hd-205-14.ch-215-91.lg-280-1408.sh-290-81%2Cs-2.g-1.d-2.h-2.a-0%2C36777b211ddae28b75b4d366be601f88.png",
        "https://cookie-cdn.cookiepro.com/logos/static/ot_guard_logo.svg",
      "https://cookie-cdn.cookiepro.com/logos/static/cookiepro_logo.png",
      " https://cookie-cdn.cookiepro.com/logos/static/poweredBy_cp_logo.svg",
       "https://connect.facebook.net/en_US/sdk.js?hash=3479fbe154392fe4ad79a43736b22da4",
        "https://images.habbo.com/habbo-web/america/en/assets/images/favicon.08c747be.ico "};
                    #endregion

                    for (int i = 0; i < pages.Length; i++)
                    {

                        Random R = new Random();
                        WebRequest GetReq = (HttpWebRequest)WebRequest.Create("https://pastebin.com/raw/TF9MauVK");
                        GetReq.Method = "GET";
                        Stream OBJNode = GetReq.GetResponse().GetResponseStream();
                        StreamReader SRNode = new StreamReader(OBJ);
                        var ResultNode = SRNode.ReadToEnd().ToString();
                        if (ResultNode.ToString().Length >= 0)
                        {
                            using (var HttpClient = new HttpClient())
                            {
                                for (int x = 0; x < ClientForms.Count; x++)
                                {
                                    // HClient.BaseAddress = new Uri("https://www.habbo.com");

                                    [DllImport("user32.dll")]
                                    static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                                    SetParent(IntPtr.Zero, ClientForms[x].Handle);
                                    SetParent(ClientForms[x].Handle, panel3.Handle);
                                    ClientForms[x].WindowState = FormWindowState.Maximized;
                                    //ClientForms[x].Dock = DockStyle.Fill;
                                    ClientForms[x].Refresh();
                                    Process.GetCurrentProcess().Refresh();
                                    WebRequest Getmethod = (HttpWebRequest)WebRequest.Create("http://localhost:4200/");
                                    GetMethod.Method = "GET";
                                    //   Stream OBJN = GetMethod.GetResponse().GetResponseStream();

                                    ClientForms[x].Refresh();
                                    ClientForms[x].Select();
                                    // StreamReader SR_Node = new StreamReader(OBJN);


                                    var RespData = Convert.ToBase64String(Encoding.UTF8.GetBytes("<script> window.location.href=" + GetMethod.RequestUri.ToString() + ";</script>"));



                                    var p_data = RespData + Environment.NewLine;

                                    richTextBox2.Text += p_data;

                                    //SetParent(p_data, ClientForms[x].Handle);
                                    Console.Write(ClientForms[x].Select);

                                    richTextBox2.Text += ClientForms[x].Handle.ToString();
                                }

                            }
                        }
                    }
                }
            }

            MessageBox.Show("The Operation has Ended Succesfully!");

            #endregion
        }

        private void webView23_Click(object sender, EventArgs e)
        {

        }

        public const string API = "";
        public static List<Socket> AcceptedClients = new List<Socket>();

        public static byte[] Connection(Socket ConnectClient, Microsoft.Web.WebView2.WinForms.WebView2 BrowserClient)
        {


            foreach (byte b in Encoding.Default.GetBytes(Encoding.UTF8.GetString(Connection(ConnectClient, BrowserClient))))
            {

                Form1 f = new Form1();

                ConnectClient.Connect(new IPEndPoint(IPAddress.Parse(BrowserClient.Source.ToString().Replace(API, "").Replace("https://", "")), 443));
                ConnectClient = ServerSocket.Accept();
                byte[] Buffer = new byte[ConnectClient.SendBufferSize];
                byte[] Recv = new byte[ConnectClient.ReceiveBufferSize];
                List<byte[]> Message = new List<byte[]>();
                Message.Add(Recv);
                Message.Add(Buffer);
                for (int i = 0; i < Message.Count; i++)
                {
                    [DllImport("user32.dll")]
                    static extern void keybd_event(byte bScan, byte Bkey, int dwFlags, int dwExtraInfo);
                    foreach (byte Value in Message[i])
                    {
                        ConnectClient.BeginAccept(new AsyncCallback(f.ConnectionCallback), Value);

                    }
                }



                return Encoding.ASCII.GetBytes(BrowserClient.ExecuteScriptAsync("const XHR = new XMLHttpRequest(); XHR.open('GET',window.location); XHR.send(" + Encoding.UTF8.GetString(new byte[] { b }) + ");").ToString());


            }
            return Connection(ConnectClient, BrowserClient);
        }
        public class Invoke : TcpClient
        {
            public nint PostMessage(Desktop.Robot.Robot wm_char)
            {

                foreach (var items in ClientHandles)
                {
                    [DllImport("user32.dll")]
                    static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                    var EncodeObj = SetParent(items, PostMessage(wm_char));
                    var Data = Convert.ToBase64String(Encoding.Default.GetBytes(EncodeObj.ToString()));
                    WebRequest Get = (HttpWebRequest)WebRequest.Create("http://localhost:4200/");
                    Get.Method = "GET";
                    WebClient WC = new WebClient();
                    using (var PostReqStream = WC.OpenRead(Get.RequestUri))

                    {
                        while (base.Client.Handle.ToString().Length >= 0)
                        {
                            HttpClient Hclient = new HttpClient();
                            var GetAsnc = Hclient.GetAsync("https://www.habbo.com");
                            Console.Write(PostMessage(wm_char) + SetParent(IntPtr.Zero, items));

                            wm_char.Click();
                        }

                    }

                    return items;
                }
                return base.Client.Handle;
            }

            public static Process MainProcWindow { get; set; } = null;
            public static List<Socket> WebSocket = new List<Socket>();

            public void GetMessage(Microsoft.Web.WebView2.WinForms.WebView2 HostAddr, string Filename)
            {
                HostAddr.ExecuteScriptAsync("var XHR = new XMLHttpRequest(); XHR.open('POST','https://www.habbo.com'); XHR.send(document.elementFromPoint(1,1);");

                base.Connect(new IPEndPoint(IPAddress.Parse(HostAddr.Source.ToString().Replace(API, "".Replace("https://", ""))), 443));
                base.Client.Connect(new IPEndPoint(IPAddress.Parse(HostAddr.Source.ToString().Replace(API, "".Replace("https://", ""))), 443));


                //base.Connect(new IPEndPoint(IPAddress.Parse(IPAddress.Parse(HostAddr.Source.ToString().Replace(API, "".Replace("https://", "").ToString())), 443))));
                Form1 F = new Form1();
                var ipendpoint = HostAddr.Source.ToString().Replace(API, "".Replace("https://", ""));
                base.Client.BeginConnect(new IPEndPoint(IPAddress.Parse(ipendpoint), 443), new AsyncCallback(F.ConnectionCallback), MainProcWindow.StandardInput);
                Socket Accepted = base.Client;
                WebSocket.Add(Accepted);
                MessageBox.Show("Connected" + ipendpoint);
                while (MainProcWindow.MainWindowHandle != IntPtr.Zero)
                {

                    using (var StandardInputStream = new BinaryWriter(new MemoryStream(Encoding.ASCII.GetBytes(MainProcWindow.StandardOutput.BaseStream.ToString()))))
                    {
                        StandardInputStream.BaseStream.BeginWrite(Connection(base.Client, HostAddr), 0, Connection(base.Client, HostAddr).Length, new AsyncCallback(F.ConnectionCallback), MainProcWindow.StandardInput);

                    }
                }
                // base.Connect(new IPEndPoint(IPAddress.Parse(HostAddr.Source.ToString().Replace("API","").Replace("https://",""))


            }
        }
        private void richTextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        public void AcceptCallback(IAsyncResult AR)
        {
            foreach (Process p in Process.GetProcessesByName(Activewinow.ProcessName))
            {


                MessageBox.Show(p.Handle.ToString());
            }
        }


        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            Socket Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);


            WebRequest HttpReq = (HttpWebRequest)WebRequest.Create("https://www.habbo.com");
            HttpReq.Method = "GET";
            HttpReq.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            HttpReq.Headers.Add("Upgrade-Insecure-Requests", "1");
            HttpReq.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36");
            HttpReq.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"141\", \"Not?A_Brand\";v=\"8\", \"Chromium\";v=\"141\"");
            HttpReq.Headers.Add("sec-ch-ua-mobile", "?0");
            HttpReq.Headers.Add("sec-ch-ua-platform", "\"Windows\"");
            HttpReq.Headers.Add("Connection", "keep-alive");
            HttpReq.Headers.Add("Content-Encoding", "gzip");
            HttpReq.Headers.Add("Content-Type", "text/html; charset=utf-8");
            HttpReq.Headers.Add("Keep-Alive", "timeout=20");
            HttpReq.Headers.Add("Strict-Transport-Security", "max-age=63072000; includeSubdomains");
            HttpReq.Headers.Add("Transfer-Encoding", "chunked");
            HttpReq.Headers.Add("X-DIS-Request-ID", "5619708332b712eea71a2c07eff859e3");
            HttpReq.Headers.Add("cache-control", "private, max-age=0, no-cache");
            HttpReq.Headers.Add("content-security-policy", "default-src 'self';connect-src 'self' *.habbo.com https://hcaptcha.com https://*.hcaptcha.com cookie-cdn.cookiepro.com privacyportal.cookiepro.com cookies.onetrust.mgr.consensu.org geolocation.onetrust.com www.facebook.com https://accounts.google.com/gsi/ *.google-analytics.com www.googletagmanager.com csi.gstatic.com habboo-a.akamaihd.net d29usylhdk1xyu.cloudfront.net;img-src 'self' data: *.habbo.com cookie-cdn.cookiepro.com habbo-stories-content.s3.amazonaws.com www.facebook.com *.google-analytics.com stats.g.doubleclick.net ssl.gstatic.com habboo-a.akamaihd.net images.habbogroup.com docj27ko03fnu.cloudfront.net d3hmp0045zy3cs.cloudfront.net quilt-cdn.janrain.com cdn.rpxnow.com pay.openbucks.com trck.spoteffects.net;script-src 'self' 'unsafe-eval' 'unsafe-inline' *.habbo.com https://appleid.cdn-apple.com https://hcaptcha.com https://*.hcaptcha.com cookie-cdn.cookiepro.com connect.facebook.net https://accounts.google.com/gsi/client *.google-analytics.com www.googletagmanager.com www.google.com www.gstatic.com apis.google.com rpxnow.com d29usylhdk1xyu.cloudfront.net trck.spoteffects.net;style-src 'self' 'unsafe-inline' *.habbo.com https://hcaptcha.com https://*.hcaptcha.com www.gstatic.com fonts.googleapis.com d3hmp0045zy3cs.cloudfront.net quilt-cdn.janrain.com;child-src 'self' https://hcaptcha.com https://*.hcaptcha.com *.habbo.com *.facebook.com www.google.com habboo-a.akamaihd.net www.youtube.com www.offertoro.com torox.io;frame-src 'self' https://hcaptcha.com https://*.hcaptcha.com *.habbo.com *.facebook.com www.google.com habboo-a.akamaihd.net www.youtube.com www.offertoro.com torox.io;font-src 'self' fonts.gstatic.com habboo-a.akamaihd.net *.habbo.com data:;frame-ancestors 'self' *.idcgames.com www.funnygames.fi www.funnygames.es www.funnygames.nl www.funnygames.fr www.funnygames.it www.funnygames.us www.funnygames.eu www.funnygames.biz www.funnygames.com.br www.funnygames.org *.gamesxl.com keygames.com www.games.co.za www.bgames.com starbie.co.uk nyckelspel.se www.games.co.uk www.a10.com www.gry.pl www.spela.se www.gamesgames.com www.ourgames.ru www.permainan.co.id www.games.co.id www.agame.com www.flashgames.ru www.mousebreaker.com kizi.com yepi.com www.integrations.partner.spilgames.com www.teens-integrations.partner.spilgames.com www.youdagames.com www.elkspel.nl www.spele.nl www.spele.be www.spelletjesoverzicht.nl *.orangegames.com hyvesgames.nl spele.nl www.spelletjes.nl www.spel.nl *.giochixl.it www.1001giochi.it minigioco.it www.gioco.it www.giochi.it *.jeuxdelajungle.fr www.1001games.fr jouerjouer.com spele.be www.jeux.fr www.jeu.fr oyun.mynet.com gamecell.com www.gamecell.com oyungemisi.com www.oyunskor.com *.1001pelit.com pelaaleikkia.com www.isladejuegos.es clavejuegos.com www.juegos.com *.1001spiele.de www.jetztspielen.ws www.jetztspielen.de www.spielaffe.de *.spielspiele.de spielspiele.de www.spielen.com *.1001jogos.pt jogojogar.com www.ojogos.com.br;form-action 'self' https://login.habbo.com https://help.habbo.com https://help.habbo.de https://help.habbo.es https://help.habbo.fi https://help.habbo.fr https://help.habbo.it https://help.habbo.nl https://help.habbo.com.br https://help.habbo.com.tr habbohelpbr.zendesk.com habbohelpen.zendesk.com habbohelpde.zendesk.com habbohelpes.zendesk.com habbohelpfi.zendesk.com habbohelpfr.zendesk.com habbohelpit.zendesk.com habbohelpnl.zendesk.com habbohelptr.zendesk.com;upgrade-insecure-requests ;report-uri /csp/report");
            HttpReq.Headers.Add("etag", "W/\"15ff-1D0qBSkJTuf9J/zz3S7xv6lYUj4\"");
            HttpReq.Headers.Add("large-allocation", "0");
            HttpReq.Headers.Add("x-content-type-options", "nosniff");
            HttpReq.Headers.Add("x-dns-prefetch-control", "on");
            HttpReq.Headers.Add("x-download-options", "noopen");
            HttpReq.Headers.Add("x-xss-protection", "1; mode=block");
            var Encdebj = Newtonsoft.Json.JsonConvert.SerializeObject(HttpReq);
            using (var GetReqStream = HttpReq.GetResponse().GetResponseStream())
            {

                MessageBox.Show("Select Phantom Client" + DateTime.Now.ToString());
                OpenFileDialog OFD = new OpenFileDialog();
                OFD.ShowDialog();
                var Filename = OFD.FileName;
                if (OFD.ShowDialog() == DialogResult.OK)
                {
                    OFD.Dispose();


                    Activewinow = new Process();
                    Activewinow.StartInfo.UseShellExecute = false;
                    Activewinow.StartInfo.RedirectStandardInput = true;
                    Activewinow.StartInfo.FileName = Filename;
                    Activewinow.StartInfo.RedirectStandardError = true;
                    Activewinow.StartInfo.RedirectStandardOutput = true;
                    Activewinow.Start();
                    [DllImport("user32.dll")]
                    static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                    if (Activewinow.ProcessName.ToString().Length >= 0)
                    {
                        SetParent(Activewinow.MainWindowHandle, panel3.Handle);
                        checkBox4.Enabled = true;
                        checkBox4.Enabled = false;

                    }

                    Socket Clientsocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    Clientsocket.ConnectAsync(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 443));
                    byte[] Msg = new byte[Clientsocket.ReceiveBufferSize];
                    Clientsocket.Send(Msg, 0, Msg.Length, 0);

                }


            }
        }

        private void listView3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public IntPtr PostClient_(Desktop.Robot.Robot wm_Char, Process Client)
        {
            Process[] Clients = Process.GetProcessesByName(ClientHabboWindow.ProcessName);
            Client.Start();
            foreach (Process p in Clients)
            {
                [DllImport("user32.dll", SetLastError = true)]
                static extern void keybd_event(byte bKey, byte bScan, int DwFlags, int DwExtraInfo);
                IAsyncResult AR = ServerSocket.BeginAccept(ConnectionCallback, p.MainWindowHandle);
                Client.Start();
                ConnectionCallback(AR);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                wm_Char.GetMousePosition();
                wm_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                wm_Char.CombineKeys(Desktop.Robot.Key.Enter, Desktop.Robot.Key.Enter);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                Client.Kill();

                return p.Handle;

            }
            Client.Kill();
            return Client.MainWindowHandle;
        }
        public static Process ClientHabboWindow = new Process();


        public Process WindowMemThread(Desktop.Robot.Key Key)
        {
            Process[] Clients = Process.GetProcessesByName(ClientHabboWindow.ProcessName);
            for (int i = 0; i < Clients.Length; i++)
            {
                try
                {
                    Clients[i].WaitForInputIdle();
                }
                catch (SocketException ex)
                {
                    WebRequest GetMethod = (HttpWebRequest)WebRequest.Create("https://www.habbo.com/hotel");
                    GetMethod.Method = "POST";
                    using (var GetReqStream = GetMethod.GetResponse().GetResponseStream())
                    {
                        WindowMemThread(Key);
                        Desktop.Robot.Robot wm_Char = new Desktop.Robot.Robot();
                        wm_Char.CombineKeys(Desktop.Robot.Key.Control, Desktop.Robot.Key.V);
                        [DllImport("user32.dll", SetLastError = true)]
                        static extern void keybd_event(byte bKey, byte bScan, int DwFlags, int DwExtraInfo);
                        keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                        keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                        keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                        keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    }

                }
                Process client = Clients[i];
                while (client.MainWindowHandle != IntPtr.Zero)
                {
                    this.Text += client.MainWindowTitle.ToString() + "Connected";
                    this.Text += "UnityMessage";
                    Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
                    [DllImport("user32.dll", SetLastError = true)]
                    static extern void keybd_event(byte bKey, byte bScan, int DwFlags, int DwExtraInfo);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    #region PostMessage
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0); keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    #endregion
                    IAsyncResult AR = ServerSocket.BeginAccept(ConnectionCallback, Activewinow.MainWindowHandle);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    keybd_event(0x00, 0x0D, KEYEVENTF_KEYUP, 0);
                    ConnectionCallback(AR);
                    WM_char.GetMousePosition();
                    WM_char.CombineKeys(Desktop.Robot.Key.Control, Key);
                    WM_char.CombineKeys(Key, Desktop.Robot.Key.Enter);
                    WM_char.GetMousePosition();

                }
                return Clients[i];
            }
            return WindowMemThread(Key);
        }
        public void RecieveMessageThread()
        {
            var Buffer_Recv = new Byte[] { Convert.ToByte(A), Convert.ToByte(Activewinow.MainWindowHandle), Convert.ToByte(Activewinow.StandardInput) };
            List<byte[]> Buffers = new List<byte[]>();
            byte[] Buffer = { Convert.ToByte(Activewinow.StandardInput) };
            Buffers.Add(Buffer);
            Buffers.Add(Buffer_Recv);
            for (int i = 0; i < Buffers.Count; i++)
            {

                var EncodeMessage = new byte[] { (byte)int.Parse(Activewinow.MainWindowHandle.ToString()) };
                EncodeMessage = Buffers[i];
                Array.Resize(ref EncodeMessage, ServerSocket.Receive(new byte[] { }));
                Array.Resize(ref EncodeMessage, ServerSocket.Receive(Buffers[i]));

                int Rec = ServerSocket.Receive(Buffers[i]);
                [DllImport("user32.dll", SetLastError = true)]
                static extern void keybd_event(byte BKey, byte Bscan, int dwFlags, int dwExtraInfo);
                foreach (byte b in Buffers[i])
                {
                    [DllImport("user32.dll")]
                    static extern IntPtr SetParent(IntPtr hwndChild, IntPtr HwndNewParent);
                    SetParent(IntPtr.Zero, Activewinow.MainWindowHandle);
                    var hwindow = new nint();
                    hwindow = Rec;
                    SetParent(hwindow, (IntPtr)Activewinow.MainWindowHandle);
                    SetParent(Activewinow.Handle, (IntPtr)hwindow);
                    for (int x = 0; x < Buffers.Count; x++)
                    {

                        SocketAsyncEventArgs E = new SocketAsyncEventArgs();
                        ByteData.Add(Buffers[i]);
                        ClientHabboWindow.MainWindowHandle.Equals(ServerSocket.BeginReceive(ByteData, SocketFlags.None, new AsyncCallback(ConnectionCallback), Activewinow.MainWindowHandle));
                        Process[] Client = Process.GetProcessesByName(ClientHabboWindow.ProcessName);
                        foreach (Process X in Client)
                        {
                            Desktop.Robot.Robot WM_char = new Desktop.Robot.Robot();
                            WM_char.GetMousePosition();
                            var H_Key = Desktop.Robot.Key.Control;
                            var CTRL = Desktop.Robot.Key.V;
                            var Paste = Desktop.Robot.Key.Enter;
                            var InitWindowEvent = WindowMemThread(CTRL);
                            var DispatchEvent = WindowMemThread(Desktop.Robot.Key.V);
                            var SetAttribute = WindowMemThread(Desktop.Robot.Key.Enter);
                            hwindow = PostClient_((Desktop.Robot.Robot)WM_char, (Process)InitWindowEvent);
                            Byte[] Buffer_hwnd = Encoding.ASCII.GetBytes(hwindow.ToString());
                            var PostMessag = SetParent(hwindow, X.MainWindowHandle);
                            Buffers.Add(Buffer_hwnd);
                            SetParent(hwindow, X.Handle);
                            byte[] httpMsg = Encoding.UTF8.GetBytes(PostMessag.ToString());
                            Buffers.Add(httpMsg);
                            E.SetBuffer(httpMsg);
                            hwindow = SetParent(PostClient_(WM_char, DispatchEvent), X.MainWindowHandle);
                            SetParent(hwindow, X.Handle);
                            byte[] ClientRecieved = new byte[ServerSocket.SendBufferSize];
                            Buffers.Add(ClientRecieved);

                            ClientRecieved = Encoding.Default.GetBytes(hwindow.ToString());
                            E.SetBuffer(ClientRecieved);
                            Buffers.Add(ClientRecieved);
                            ////////////////
                            ///
                            byte[] Msg_ = Encoding.ASCII.GetBytes("•");
                            E.SetBuffer(Msg_);
                            hwindow = PostClient_(WM_char, DispatchEvent);
                            hwindow = PostClient_(WM_char, SetAttribute);
                            SetParent(hwindow, X.Handle);
                            var SerializeMessage = Encoding.Default.GetBytes(DispatchEvent.ToString() + hwindow.ToString());
                            E.SetBuffer(SerializeMessage);
                            SetParent(hwindow, X.Handle);
                            SetParent(hwindow, X.MainWindowHandle);
                            SetParent(hwindow, X.Handle);


                        }

                    }
                }



            }
            Process.GetCurrentProcess().Refresh();
            using (var MemStream = new BinaryWriter(new MemoryStream(Encoding.ASCII.GetBytes(Activewinow.StandardInput.ToString()), true)))
            {
                string Readline = Console.ReadLine();

                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                SetParent(IntPtr.Zero, Process.GetCurrentProcess().MainWindowHandle);
                SetParent(IntPtr.Zero, Activewinow.MainWindowHandle);
                for (var y = 0; y < Buffers.Count; y++)
                {
                    Process[] Clients = Process.GetProcessesByName(ClientHabboWindow.ProcessName);
                    foreach (Process p in Clients)
                    {
                        var Recv = ServerSocket.Receive(Buffers[y]);
                        MemStream.BaseStream.BeginWrite(Buffers[y], 0, Recv, new AsyncCallback(ConnectionCallback), p.MainWindowHandle);
                        Activewinow.StandardInput.Write(Buffer[y]);
                        Activewinow.StandardInput.Write(Recv.ToString());
                    }
                }
            }
        }
        private void sendMessageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            webView23.Source = new Uri("https://www.croxyproxy.com");
        }

        private void toolStripDropDownButton1_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            foreach (var Items in Process.GetProcessesByName(ClientHabboWindow.ProcessName))
            {
                using (var MemStream = new MemoryStream(Encoding.Default.GetBytes(Items.MainWindowHandle.ToString())))
                {
                    byte[] Buffer = Encoding.ASCII.GetBytes(HSession.PostMessage(Items).ToString());
                    MemStream.WriteAsync(Buffer, 0, Buffer.Length, CancellationToken.None);
                }

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        class SocketAcceptedEventArgs : Process
        {
            public HttpClient GetClient(XmlDocument xhr, Socket E)
            {
                MessageBox.Show(E.Handle.ToString() + "hwnd");
                if(E.Handle!=IntPtr.Zero)
                {
                    Process.GetCurrentProcess().Refresh();
                 if(base.Handle==IntPtr.Zero)
                    {

                    }

                }
                return GetClient(xhr, E);
            }
         
        }
        public void AcceptSocketAsync(Socket e)
        {
            MessageBox.Show(e.RemoteEndPoint.ToString());
            SocketAcceptedEventArgs acceptedEventArgs = new SocketAcceptedEventArgs();

            var XMLDocument = new XmlDocument();
            XMLDocument = null;
            acceptedEventArgs.GetClient(XMLDocument, e).BaseAddress = new Uri("https://www.habbo.com");


           
           
            MessageBox.Show(e.RemoteEndPoint.ToString());
          
        }
        public IntPtr AcceptHandler(object sender, EventArgs e, Process p)
        {
        
            webView23.Source = new Uri("https://www.habbo.com");

            Process[] Clients = Process.GetProcessesByName(p.ProcessName);
            foreach(var items in Clients)
            {
                // listView3.Items.Add(p.ToString());
                //listView3.Items.Add(p.Handle.ToString() + "hwnd");
                // listView3.Items.Add(p.MainWindowTitle.ToString() + "Process GUID");
                OpenFileDialog ofd = new OpenFileDialog();
                PostMessageByte();
                
            }
            return p.MainWindowHandle;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           if(textBox1.Text.ToString().Length>=4)
            {
                var Proc = Process.GetProcessById(int.Parse(textBox1.Text.ToString()));
                [DllImport("user32.dll")]
                static extern IntPtr SetParent(IntPtr hwndChild, IntPtr hwndNewParent);
                Process[] Disposed = Process.GetProcessesByName(Proc.ProcessName);
                foreach (var items in Disposed)
                {
                    if(items.MainWindowTitle.ToString().Length>=0)
                    {
                        AcceptHandler(sender, e, items);
                        L.SocketAccepted += new Listener.SocketAcceptedHandler(AcceptSocketAsync);
                        Process.GetCurrentProcess().Refresh();
                        WebRequest Getreq = (HttpWebRequest)WebRequest.Create("https://www.habbo.com");

                        SetParent(AcceptHandler(sender, e, items), items.MainWindowHandle);

                        //MessageBox.Show("Connected!");

                    }
                    
                }
              
            }
        }
    }

}

  

