using System;
using System.IO;
using System.IO.Pipes;

class Program
{
    static void Main()
    {
        Console.WriteLine("ReceiverApp: Waiting for message...");

        using (NamedPipeServerStream pipeServer =
            new NamedPipeServerStream("testpipe", PipeDirection.In))
        {
            pipeServer.WaitForConnection();

            using (StreamReader reader = new StreamReader(pipeServer))
            {
                string message = reader.ReadLine();
                Console.WriteLine("Message received: " + message);
            }
        }

        Console.ReadLine();
    }
}