using System.Net.Sockets;
using System.Text;

public class Client
{
    private const string SERVER_IP = "127.0.0.1";
    private const int PORT = 12345;
    private static bool isLoggedIn = false;

    public static async Task Main(string[] args)
    {
        using TcpClient client = new TcpClient();
        try
        {
            Console.WriteLine("Serverə qoşulunur...");
            await client.ConnectAsync(SERVER_IP, PORT);
            Console.WriteLine("Serverə qoşulma uğurlu.");

            NetworkStream stream = client.GetStream();

            _ = ReceiveMessagesAsync(stream);

            while (!isLoggedIn)
            {
                Console.WriteLine("\n-------------------------");
                Console.WriteLine("1. Daxil Ol (Sign In)");
                Console.WriteLine("2. Qeydiyyatdan Keç (Sign Up)");
                Console.Write("Seçiminizi daxil edin (1 və ya 2): ");
                string choice = Console.ReadLine();

                string dataToSend = string.Empty;

                if (choice == "1")
                {
                    Console.Write("İstifadəçi adı: ");
                    string username = Console.ReadLine();
                    Console.Write("Şifrə: ");
                    string password = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("[ERROR] İstifadəçi adı və ya şifrə boş ola bilməz.");
                        continue;
                    }

                    dataToSend = $"SIGNIN:{username}:{password}";
                }
                else if (choice == "2")
                {
                    Console.Write("Client Adı (Məs: Client1): ");
                    string clientName = Console.ReadLine();
                    Console.Write("İstifadəçi adı: ");
                    string username = Console.ReadLine();
                    Console.Write("Şifrə: ");
                    string password = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(clientName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("[ERROR] Bütün sahələri doldurun.");
                        continue;
                    }

                    dataToSend = $"SIGNUP:{clientName}:{username}:{password}";
                }
                else
                {
                    Console.WriteLine("[ERROR] Yalnış seçim. Yenidən cəhd edin.");
                    continue;
                }

                byte[] buffer = Encoding.UTF8.GetBytes(dataToSend);
                await stream.WriteAsync(buffer, 0, buffer.Length);
                await Task.Delay(200);
            }

            Console.WriteLine("\n--- Serverə mesaj göndərməyə başlaya bilərsiniz. ---");
            Console.WriteLine("Qeyd: Hər simvol daxil edildikcə serverə gedir. Tamamlandıqda ENTER basın.");

            while (client.Connected)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                char key = keyInfo.KeyChar;

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.Write('\n');
                    byte[] buffer = Encoding.UTF8.GetBytes("\n");
                    await stream.WriteAsync(buffer, 0, buffer.Length);
                    continue;
                }

                Console.Write(key);

                byte[] charBuffer = Encoding.UTF8.GetBytes(key.ToString());
                await stream.WriteAsync(charBuffer, 0, charBuffer.Length);
            }
        }
        catch (SocketException)
        {
            Console.WriteLine("\n[XƏTA] Serverə qoşulmaq mümkün olmadı.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[XƏTA] Bir xəta baş verdi: {ex.Message}");
        }
    }

    private static async Task ReceiveMessagesAsync(NetworkStream stream)
    {
        try
        {
            byte[] buffer = new byte[1024];
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) != 0)
            {
                string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                if (receivedMessage.StartsWith("OK:"))
                {
                    Console.WriteLine($"\n[SERVER CAVABI]: {receivedMessage}");
                    if (receivedMessage.Contains("Daxil olma uğurlu"))
                    {
                        isLoggedIn = true;
                        return;
                    }
                }
                else if (receivedMessage.StartsWith("ERROR:"))
                {
                    Console.WriteLine($"\n[SERVER XƏTASI]: {receivedMessage}");
                }
            }
        }
        catch (Exception)
        {
        }
    }
}