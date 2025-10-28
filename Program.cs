using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        const int PORT = 9000;
        TcpListener server = new TcpListener(IPAddress.Any, PORT);
        server.Start();
        Console.WriteLine($"[SERVER] Listening on port {PORT}...");

        while (true)
        {
            using var client = server.AcceptTcpClient();
            using var ns = client.GetStream();

            // 1️⃣ 파일 크기 받기
            byte[] lenBuf = new byte[4];
            int read = ns.Read(lenBuf, 0, 4);
            if (read != 4)
            {
                Console.WriteLine("[WARN] 파일 크기 수신 실패");
                continue;
            }

            int fileSize = BitConverter.ToInt32(lenBuf, 0);
            Console.WriteLine($"[INFO] Expecting {fileSize} bytes...");

            // 2️⃣ 이미지 데이터 수신
            byte[] data = new byte[fileSize];
            int total = 0;
            while (total < fileSize)
            {
                int r = ns.Read(data, total, fileSize - total);
                if (r <= 0) break;
                total += r;
            }

            if (total == fileSize)
            {
                string saveDir = Path.Combine(Environment.CurrentDirectory, "recv_images");
                Directory.CreateDirectory(saveDir);

                string fileName = $"capture_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                string savePath = Path.Combine(saveDir, fileName);

                File.WriteAllBytes(savePath, data);
                Console.WriteLine($"[SAVED] {savePath}");
            }
            else
            {
                Console.WriteLine($"[ERROR] 수신 중단 ({total}/{fileSize})");
            }

            // 3️⃣ 응답 보내기
            string response = "OK: 이미지 수신 완료";
            byte[] msg = Encoding.UTF8.GetBytes(response);
            ns.Write(msg, 0, msg.Length);
        }
    }
}
