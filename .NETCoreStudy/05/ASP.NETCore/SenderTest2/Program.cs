// See https://aka.ms/new-console-template for more information



using RabbitMQ.Client;
using System.Text;
//WorkQueues
//建立与服务器的连接
var factory = new ConnectionFactory { HostName = "localhost", UserName = "admin", Password = "123456" };
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

//接下来创建一个信道(channel),其中存放了大部分用于完成任务的API
await channel.QueueDeclareAsync(queue: "hello", durable: false, exclusive: false, autoDelete: false,
    arguments: null);
var message = GetMessage(args);//我们要发送的消息
var body = Encoding.UTF8.GetBytes(message);//将消息转换为字节数组

await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "hello", body: body);//发送消息到队列
Console.WriteLine($" [x] Sent {message}");

Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();


static string GetMessage(string[] args)
{
    return ((args.Length > 0) ? string.Join(" ", args) : "Hello World!");
}