// See https://aka.ms/new-console-template for more information


// using(HttpClient httpClient = new HttpClient())
// {
//     string html = await httpClient.GetStringAsync("https://www.baidu.com");
//     Console.WriteLine(html);
// }


using System.Text;

namespace AsyncProgrammingMechanics;
class Program
{
    static async Task Main(string[] args)
    {
        // Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
        // StringBuilder sb = new StringBuilder();
        // for(int i = 0; i < 10000; i++)
        //     sb.Append("zdzdzd");

        // await File.WriteAllTextAsync(@"E:\C#+\LearningRecord\.NETCoreStudy\Day01\AsyncProgrammingMechanics\1.txt",
        // sb.ToString());

        // Console.WriteLine(Thread.CurrentThread.ManagedThreadId);

        // Console.WriteLine("之前：" + Thread.CurrentThread.ManagedThreadId);
        // double r = await Calc.CalcAsync(10000);
        // Console.WriteLine($"r = {r}");
        // Console.WriteLine("之后：" + Thread.CurrentThread.ManagedThreadId);

        // //异步方法没有标async的情况：
        // string s = await ReadAsync(1);
        // Console.WriteLine(s);

        await foreach(var item in test())
        {
            Console.WriteLine(item);
        }
    }

    static Task<string> ReadAsync(int num)
    {
        if(num == 1)
        {
            return  File.ReadAllTextAsync("E:\\C#+\\LearningRecord\\.NETCoreStudy\\Day01\\AsyncProgrammingMechanics\\Calc.cs");
        }
        else if(num == 2)
        {
            return  File.ReadAllTextAsync("E:\\C#+\\LearningRecord\\.NETCoreStudy\\Day01\\AsyncProgrammingMechanics\\Program.cs");
        }
        else
        {
            throw new ArgumentException();
        }

    }

    static async IAsyncEnumerable<string> test()
    {
        yield return "hello";
        yield return "zd";
        yield return "zhoudian";
    }
}
