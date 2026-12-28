using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace CWChess
{
    static class Program
    {
        private static readonly StringBuilder LogBuffer = new StringBuilder();
        private static readonly object LogLock = new object();
        private static bool ServerStarted;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            StartServer();

            var form = new Form
            {
                Text = "CWChess",
                Width = 1100,
                Height = 760
            };

            var webView = new WebView2 { Dock = DockStyle.Fill };
            form.Controls.Add(webView);

            form.Shown += async (_, __) =>
            {
                await webView.EnsureCoreWebView2Async();
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string html = File.Exists(Path.Combine(baseDir, "i.html"))
                    ? Path.Combine(baseDir, "i.html")
                    : Path.Combine(baseDir, "index.html");

                if (File.Exists(html))
                {
                    webView.CoreWebView2.Navigate(new Uri(html).AbsoluteUri);
                }
                else
                {
                    webView.CoreWebView2.NavigateToString(
                        "<h3>Положите i.html или index.html рядом с CWChess.exe</h3>"
                    );
                }
            };

            Application.Run(form);
        }

        private static void StartServer()
        {
            lock (LogLock)
            {
                if (ServerStarted) return;
                ServerStarted = true;
            }

            new Thread(() =>
            {
                try
                {
                    var listener = new TcpListener(IPAddress.Any, 8765);
                    listener.Start();

                    while (true)
                    {
                        using var client = listener.AcceptTcpClient();
                        client.ReceiveTimeout = 1000;
                        using var stream = client.GetStream();
                        using var reader = new StreamReader(stream, Encoding.UTF8);

                        string requestLine = reader.ReadLine() ?? "";
                        string path = "/";
                        var parts = requestLine.Split(' ');
                        if (parts.Length >= 2) path = parts[1];

                        string body;
                        lock (LogLock)
                        {
                            if (path.StartsWith("/add?m="))
                            {
                                string msg = Uri.UnescapeDataString(path.Substring(7));
                                if (LogBuffer.Length < 60000)
                                    LogBuffer.Append(msg).Append(';');
                                body = LogBuffer.ToString();
                            }
                            else if (path == "/reset")
                            {
                                LogBuffer.Clear();
                                body = "";
                            }
                            else if (path == "/ip")
                            {
                                body = GetLocalIPv4();
                            }
                            else
                            {
                                body = LogBuffer.ToString();
                            }
                        }

                        byte[] bodyBytes = Encoding.UTF8.GetBytes(body);
                        string headers =
                            "HTTP/1.1 200 OK\r\n" +
                            "Access-Control-Allow-Origin: *\r\n" +
                            "Access-Control-Allow-Private-Network: true\r\n" +
                            $"Content-Length: {bodyBytes.Length}\r\n" +
                            "Connection: close\r\n\r\n";

                        byte[] headerBytes = Encoding.ASCII.GetBytes(headers);
                        stream.Write(headerBytes, 0, headerBytes.Length);
                        stream.Write(bodyBytes, 0, bodyBytes.Length);
                    }
                }
                catch
                {
                }
            })
            { IsBackground = true }.Start();
        }

        private static string GetLocalIPv4()
        {
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                    return ip.ToString();
            }
            return "127.0.0.1";
        }
    }
}
