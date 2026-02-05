using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProtocolCompareApp;

public class ProtocolDemo
{
    public static void Main()
    {
        Console.WriteLine("Telecommunication Protocol Comparison");
        Console.WriteLine("=====================================");
        Console.WriteLine();
        
        bool exit = false;
        
        while (!exit)
        {
            Console.WriteLine("Select Protocol Demo:");
            Console.WriteLine("1. RPC (Remote Procedure Call)");
            Console.WriteLine("2. Message Queue Pattern");
            Console.WriteLine("3. Request-Response Comparison");
            Console.WriteLine("4. Protocol Characteristics");
            Console.WriteLine("5. Exit");
            Console.WriteLine();
            Console.Write("Enter choice (1-5): ");
            
            string choice = Console.ReadLine();
            Console.WriteLine();
            
            switch (choice)
            {
                case "1":
                    ShowRpcDemo();
                    break;
                case "2":
                    ShowMessageQueueDemo();
                    break;
                case "3":
                    ShowRequestResponseComparison();
                    break;
                case "4":
                    ShowProtocolCharacteristics();
                    break;
                case "5":
                    exit = true;
                    Console.WriteLine("Exiting application.");
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
            
            if (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
    
    private static void ShowRpcDemo()
    {
        Console.WriteLine("RPC - Remote Procedure Call");
        Console.WriteLine("============================");
        Console.WriteLine();
        Console.WriteLine("Synchronous communication pattern.");
        Console.WriteLine("Client calls remote function as if local.");
        Console.WriteLine();
        
        Console.WriteLine("Flow:");
        Console.WriteLine("1. Client sends request");
        Console.WriteLine("2. Client waits for response");
        Console.WriteLine("3. Server processes request");
        Console.WriteLine("4. Server sends response");
        Console.WriteLine("5. Client receives response");
        Console.WriteLine();
        
        Console.WriteLine("Characteristics:");
        Console.WriteLine("- Synchronous (blocking)");
        Console.WriteLine("- Tight coupling");
        Console.WriteLine("- Direct method invocation");
        Console.WriteLine("- Low latency for single calls");
        Console.WriteLine();
        
        Console.WriteLine("Use Cases:");
        Console.WriteLine("- Database queries");
        Console.WriteLine("- Financial transactions");
        Console.WriteLine("- Service method calls");
        Console.WriteLine("- Immediate computations");
    }
    
    private static void ShowMessageQueueDemo()
    {
        Console.WriteLine("Message Queue Pattern");
        Console.WriteLine("======================");
        Console.WriteLine();
        Console.WriteLine("Asynchronous communication pattern.");
        Console.WriteLine("Decouples producers and consumers.");
        Console.WriteLine();
        
        Console.WriteLine("Flow:");
        Console.WriteLine("1. Producer sends message to queue");
        Console.WriteLine("2. Message persists in queue");
        Console.WriteLine("3. Consumer retrieves message when ready");
        Console.WriteLine("4. Consumer processes message");
        Console.WriteLine("5. Optionally sends acknowledgment");
        Console.WriteLine();
        
        Console.WriteLine("Characteristics:");
        Console.WriteLine("- Asynchronous (non-blocking)");
        Console.WriteLine("- Loose coupling");
        Console.WriteLine("- Message persistence");
        Console.WriteLine("- Load leveling");
        Console.WriteLine("- Fault tolerance");
        Console.WriteLine();
        
        Console.WriteLine("Use Cases:");
        Console.WriteLine("- Background processing");
        Console.WriteLine("- Event-driven systems");
        Console.WriteLine("- Work distribution");
        Console.WriteLine("- System integration");
    }
    
    private static void ShowRequestResponseComparison()
    {
        Console.WriteLine("Request-Response Patterns Comparison");
        Console.WriteLine("=====================================");
        Console.WriteLine();
        
        Console.WriteLine("RPC vs Message Queue vs REST vs gRPC");
        Console.WriteLine();
        
        Console.WriteLine("Synchronous Patterns:");
        Console.WriteLine("RPC      : Direct method calls, fast, coupled");
        Console.WriteLine("REST     : HTTP methods, standard, stateless");
        Console.WriteLine("gRPC     : HTTP/2, binary, streaming");
        Console.WriteLine();
        
        Console.WriteLine("Asynchronous Patterns:");
        Console.WriteLine("Message Queue: Decoupled, persistent, scalable");
        Console.WriteLine("Event Bus    : Pub-sub, reactive, event-driven");
        Console.WriteLine();
        
        Console.WriteLine("Real-time Patterns:");
        Console.WriteLine("WebSocket : Bidirectional, low latency");
        Console.WriteLine("SignalR   : .NET real-time, auto fallback");
        Console.WriteLine();
        
        Console.WriteLine("Performance Comparison:");
        Console.WriteLine("1. gRPC - Fastest (binary + HTTP/2)");
        Console.WriteLine("2. RPC - Fast (direct calls)");
        Console.WriteLine("3. WebSocket - Good (persistent)");
        Console.WriteLine("4. REST - Standard (HTTP overhead)");
        Console.WriteLine("5. Message Queue - Variable (broker overhead)");
    }
    
    private static void ShowProtocolCharacteristics()
    {
        Console.WriteLine("Protocol Technical Characteristics");
        Console.WriteLine("===================================");
        Console.WriteLine();
        
        Console.WriteLine("Transport Layer:");
        Console.WriteLine("- RPC: TCP, sometimes HTTP");
        Console.WriteLine("- REST: HTTP/HTTPS");
        Console.WriteLine("- gRPC: HTTP/2");
        Console.WriteLine("- WebSocket: TCP with HTTP upgrade");
        Console.WriteLine("- Message Queue: AMQP, MQTT, STOMP");
        Console.WriteLine();
        
        Console.WriteLine("Data Format:");
        Console.WriteLine("- RPC: Binary or custom");
        Console.WriteLine("- REST: JSON, XML");
        Console.WriteLine("- gRPC: Protocol Buffers");
        Console.WriteLine("- WebSocket: Text or binary");
        Console.WriteLine("- Message Queue: Various formats");
        Console.WriteLine();
        
        Console.WriteLine("Connection Model:");
        Console.WriteLine("- RPC: Connection per call");
        Console.WriteLine("- REST: Stateless, connectionless");
        Console.WriteLine("- gRPC: Persistent (HTTP/2)");
        Console.WriteLine("- WebSocket: Persistent");
        Console.WriteLine("- Message Queue: Persistent");
        Console.WriteLine();
        
        Console.WriteLine("Error Handling:");
        Console.WriteLine("- RPC: Exceptions");
        Console.WriteLine("- REST: HTTP status codes");
        Console.WriteLine("- gRPC: Status codes");
        Console.WriteLine("- WebSocket: Close codes");
        Console.WriteLine("- Message Queue: Delivery guarantees");
    }
    
    public static void RunRabbitMQExample()
    {
        Console.WriteLine("RabbitMQ Practical Example");
        Console.WriteLine("==========================");
        
        try
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
            
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            
            string queueName = "demo_queue";
            channel.QueueDeclare(queueName, false, false, false, null);
            
            Console.WriteLine("Connected to RabbitMQ");
            Console.WriteLine("Queue declared: " + queueName);
            Console.WriteLine();
            
            Console.WriteLine("1. Sending message...");
            string message = "Test message from .NET";
            byte[] body = Encoding.UTF8.GetBytes(message);
            channel.BasicPublish("", queueName, null, body);
            Console.WriteLine("Sent: " + message);
            Console.WriteLine();
            
            Console.WriteLine("2. Receiving message...");
            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (model, ea) =>
            {
                byte[] receivedBody = ea.Body.ToArray();
                string receivedMessage = Encoding.UTF8.GetString(receivedBody);
                Console.WriteLine("Received: " + receivedMessage);
            };
            
            channel.BasicConsume(queueName, true, consumer);
            Console.WriteLine("Consumer registered");
            Console.WriteLine("Press Enter to stop receiving...");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine("Make sure RabbitMQ is running on localhost:5672");
        }
    }
}

public class SimpleRpcExample
{
    private System.Threading.Tasks.TaskCompletionSource<string> responseTask;
    
    public string CallRemoteMethod(string request)
    {
        Console.WriteLine("RPC Call Example:");
        Console.WriteLine("Client calling: " + request);
        
        responseTask = new System.Threading.Tasks.TaskCompletionSource<string>();
        
        System.Threading.Thread.Sleep(1000);
        
        string response = "Response to: " + request;
        responseTask.SetResult(response);
        
        return responseTask.Task.Result;
    }
    
    public void ProcessRequest(string request)
    {
        Console.WriteLine("Server processing: " + request);
        System.Threading.Thread.Sleep(500);
        Console.WriteLine("Server response generated");
    }
}
