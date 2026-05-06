// See https://aka.ms/new-console-template for more information

using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

Console.WriteLine("这里是消费者2");
//与发布者发布一条消息不同，消费者持续运行，监听消息并打印出来

//先打开一个连接和信道(channel),并声明要从中消费消息的队列(这里与发布消息的队列相匹配)
//在消费者也声明队列是因为：我们可能在发布者之前启动消费者，所以我们需要确保队列存在后再尝试从中消费消息。
var factory = new ConnectionFactory { HostName = "localhost", UserName = "admin", Password = "123456" };
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "hello", durable: false, exclusive: false, autoDelete: false,
    arguments: null);
//公平派遣
//如果所有员工都很忙，你的队列就会被填满。你需要密切关注这种情况，并可能需要增加员工或采取其他策略。
// prefetchCount`=`1，这会告诉 RabbitMQ 一次只向一个工作进程发送一条消息
await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);



Console.WriteLine(" [*] Waiting for messages.");

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($" [x] Received {message}");

    int dots = message.Split('.').Length - 1;
    await Task.Delay(dots * 1000);//模拟执行耗时任务的伪任务

    Console.WriteLine(" [x] Done");

    //这是实现的是RabbitMQ的消息确认机制，告诉RabbitMQ消息已经被消费者处理了，可以从队列中删除了
    // here channel could also be accessed as ((AsyncEventingBasicConsumer)sender).Channel
    await channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
};
//autoAck: false参数取消了自动确认，所以要手动消息确认
await channel.BasicConsumeAsync("hello", autoAck: false, consumer: consumer);

Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();
