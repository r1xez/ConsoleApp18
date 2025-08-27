using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose mode:");
        Console.WriteLine("1 - Run Server");
        Console.WriteLine("2 - Run Client");
        Console.Write("Enter choice: ");
        string choice = Console.ReadLine();

        if (choice == "1")
            RunServer();
        else if (choice == "2")
            RunClient();
        else
            Console.WriteLine("Invalid choice.");
    }

  
    static void RunServer()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Enter port for the server: ");
        int port = int.Parse(Console.ReadLine());

        TcpListener server = new TcpListener(IPAddress.Any, port);
        server.Start();
        Console.WriteLine("Server started. Waiting for client...");

        TcpClient client = server.AcceptTcpClient();
        Console.WriteLine("Client connected!");

        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        string[] responses = {
            "Hello!",
            "How are you?",
            "What are you doing?",
            "It’s a nice day!",
            "Interesting!",
            "I agree.",
            "I don’t know what to say :)"
        };

        Random rnd = new Random();

        while (true)
        {
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Client: " + message);

            if (message.Trim().ToLower() == "bye")
            {
                Console.WriteLine("Client disconnected.");
                break;
            }

            string response = responses[rnd.Next(responses.Length)];
            byte[] responseData = Encoding.UTF8.GetBytes(response);
            stream.Write(responseData, 0, responseData.Length);
            Console.WriteLine("Server: " + response);
        }

        client.Close();
        server.Stop();
    }

   
    static void RunClient()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Enter server IP: ");
        string ip = Console.ReadLine();

        Console.Write("Enter server port: ");
        int port = int.Parse(Console.ReadLine());

        TcpClient client = new TcpClient();
        try
        {
            client.Connect(ip, port);
            Console.WriteLine("Connected to server!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection error: " + ex.Message);
            return;
        }

        NetworkStream stream = client.GetStream();

        while (true)
        {
            Console.Write("You: ");
            string message = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(message);
            stream.Write(data, 0, data.Length);

            if (message.Trim().ToLower() == "bye")
            {
                Console.WriteLine("You ended the chat.");
                break;
            }

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Server: " + response);
        }

        client.Close();
    }
}
