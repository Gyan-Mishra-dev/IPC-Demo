using System;
using System.IO;
using System.IO.Pipes;

class Program
{
    static void Main()
    {
        Console.WriteLine("SenderApp: Connecting to Receiver...");

        using (NamedPipeClientStream pipeClient =
            new NamedPipeClientStream(".", "testpipe", PipeDirection.Out))
        {
            pipeClient.Connect();

            using (StreamWriter writer = new StreamWriter(pipeClient))
            {
                writer.AutoFlush = true;
                writer.WriteLine("Hello from SenderApp");
            }
        }

        Console.WriteLine("Message sent successfully.");
        Console.ReadLine();
    }
}