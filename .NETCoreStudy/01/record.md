# .NET名称介绍

.NET 			以下的统称，是一个包含关系

.NET Framework	只能开发window程序

.NET Core		跨平台

.NET Standard	标准，.Core 和 Framework进行实现，这个Standard制定了一个规范，不提供实现；简单来说只有函数定义没有实现



总结：

一个.NET Standard 类库可以被支持的版本的.NET Framework、.NET Core引用。而.NET Core类如果编写，.NET Framework无法引用。也就是说如果编写一个公用的类库，尽量选择.NET Standard，并且尽量使用低版本(因为.NET 版本是向下兼容的，如果用高版本，低版本的Core 和 Framework就有可能用不了)



在如今2026年，说.NET 默认就是 .NET Core,微软淡化了其他叫法 

我根据微软官方文档的描述发现了最后的版本是2.1

这个2.1支持.NET Core 3.0 - 10.0了，不支持.NET Framework的所有版本



对于这个.NET Standard暂时可以了解到这里，如果要完整的了解这个.NET Standard的话问ai或者说去微软文档看看



# 异步编程

> 异步不等于多线程，但是可以由多个线程完成

误解：1、异步编程会提高运行效率	2、异步编程就是多线程

以点餐为例：

异步点餐一定能提升单个点餐的速度吗

我认为不行，理由如下：在顾客量少的时候，甚至来说少于服务员的时候，使用异步点餐增加了呼唤服务员的时间消耗，总体上这个时间消耗大于了单个点餐顾客等的时间了。还有可能如果有服务员在旁边看着点着快，如果自己点餐可能会犹豫半天，并且你就算点餐快，但是后厨做菜的时间是固定的，不会因为你点的快后厨就做的快，也有这方面的考量



## 关键字async、await

异步方法：用asnyc修饰的方法。例如：

```c#
static async Task Main(string[] args)
{
    //异步方法的返回值一般是Task<T>
    //即使没有返回值也把返回值写成Task
    //异步方法具有传染性，一个方法中如果有await调用，则这个方法也必须修饰成async
    //异步方法方法名以Async结尾
    
    await TestAsync();
    Console.WriteLine("Test");
}
```

await用于接收异步方法的返回值，如上，如果异步方法前加上了await，那么会先等待这个方法执行完之后再执行下一行的代码，如果这个异步方法不加上await会直接执行下一行代码，不会进行等待

------



async、await原理揭秘：

async、await是属于‘’语法糖‘’，最终编译成‘’状态机调用‘’

async的方法会被c#编译器编译成一个类，会主要根据await调用进行切分成多个状态，对async方法的调用会被拆分成对MoveNext的调用

用await看似是”等待“，经过编译后，其实没有”wait“,await只不过是注册了一个完成后继续执行的回调



这个可以想出一个问题：

为什么要把async方法拆分成多个状态然后分为多次调用？

异步的可以避免线程等待耗时操作，但是await还是等待啊？



await调用的等待期间，.NET会把当前的**线程**返回给**线程池**，等异步方法调用执行完毕后，框架会从**线程池**再取出来一个**线程**执行后续的代码

以餐馆的例子来举例，服务员给顾客给了菜单之后，顾客再次叫服务员之后可能就给之前的服务员不同了

验证：在耗时异步(写入大字符串)操作前后分别打印线程Id

```c#
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
        StringBuilder sb = new StringBuilder();
        for(int i = 0; i < 10000; i++)
            sb.Append("zdzdzd");

        await 				           File.WriteAllTextAsync(@"E:\C#+\LearningRecord\.NETCoreStudy\Day01\AsyncProgrammingMechanics\1.txt",
        sb.ToString());

        Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
    }
    //如果说写入内容比较少，线程ID可能就不会变
    //餐馆举例：服务员刚给顾客菜单，顾客瞬间就点好菜了，服务员还没来得及走就点好了
    //这个是CLR的执行策略，一个优化逻辑
}
```

这里你可以了解到什么时候会进行**线程切换**，所以我们编写代码的时候，理解了这一点，我们可以尽量避免线程切换



结论：异步方法不会自动在新线程中执行，除非把代码放到新线程中执行（使用Task.Run）

```c#
 public static async Task<double> CalcAsync(int n)
    {
        /*Console.WriteLine("CalcAsync" + Thread.CurrentThread.ManagedThreadId);
        double result = 0;
        Random rand = new Random();
        for(var i = 0;i < n*n ; i++)
        {
            result += rand.NextDouble();
        }
        return result;*/

        //结论：异步方法不会自动在新线程中执行，除非把代码放到新线程中执行（使用Task.Run）
        //下面的代码给出的结果线程不一样，上面的代码的线程一致
        return await Task.Run(() =>
        {
            Console.WriteLine("CalcAsync" + Thread.CurrentThread.ManagedThreadId);
            double result = 0;
            Random rand = new Random();
            for (var i = 0; i < n * n; i++)
            {
                result += rand.NextDouble();
            }
            return result;
        });
    }

   static async Task Main(string[] args)
    {
        Console.WriteLine("之前：" + Thread.CurrentThread.ManagedThreadId);
        double r = await Calc.CalcAsync(10000);
        Console.WriteLine($"r = {r}");
        Console.WriteLine("之后：" + Thread.CurrentThread.ManagedThreadId);
    }
```



------

为什么有的异步方法没有标async呢?

以下为举例：

```c#
 //为什么可以呢，这个ReadAllTextAsync的返回值本来就算Task<string>，所以我直接写成这样子是没有什么问题的。
//如果写成await 转换成字符串了，那么才需要使用async关键字，不然返回的就不是Task<string>而是string了，出现了拆完了再装这种问题，导致无意义的效率变低
//只甩手Task，不”拆完了再装“反编译上面的代码，只是普通的方法调用
//优点：运行效率更高，不会造成线程浪费

//async方法缺点：
//1.异步方法会生成一个类，运行效率没有普通方法高
//2.可能会占用非常多的线程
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

//对上面的代码的dll进行反编译观察之后发现，这个方法就只是一个单纯的方法调用，不会像async那样的方法的情况
```

也就是这种异步方法，async只不过是为了使用await而已

**那么什么样的方法可以不写async呢**：

如果一个异步方法只是对别的异步方法调用的转发，并没有太多复杂的逻辑(比如等待A的结果，再调用B；把A调用的返回值拿到内部做一些处理再返回)，那么就可以去掉async关键字



------

如果想要在异步方法中暂停一段时间，不要用Thread.Sleep(),因为他会阻塞调用线程，而要用await Task.Delay()

如：下载一个网址，3秒后下载另一个(重试)

理由如下：

**Thread.Sleep()**是阻塞当前线程，是一种操作系统级别的”**强制挂起**“，并且还会占用内存，所以就有可能阻塞主线程(尤其在winform中，效果非常明显，如果阻塞了主线程也就是UI线程，那么你的整个winform界面会完全的卡住，非常的影响使用)

**await Task.Delay()**不是阻塞的当前线程，而是直接让当前线程”走“，到规定时间了再找一个线程来使用。在这一行代码会注册一个定时器，此时把当前线程释放了，CPU完全空闲

await Task.Delay()会把这行代码后面的代码段封装成一个**回调函数**，在计时结束后，让新来的线程调用这个**回调函数**。

注：在UI线程中调用的时候，由于同步上下文的存在，后续依然在UI线程上运行

​        但是在控制台或后端中调用，由于没有特殊的同步上下文的存在，运行时会从**线程池**中借用一个空闲线程(可能是之前的，也可能是新的线程)



## CancellationToken

> 有时需要提前终止任务，比如：请求超时、用户取消请求

cancellationToken用于获得提前终止执行的信号

CancellationToken是一个结构体

None：空

bool IsCancellationRequested是否取消

(*)Register(Action callback)注册取消监听

ThrowIfCancellationRequested()如果任务被取消，执行到这句话就抛出异常



在ASP .NET Core开发中，一般不需要自己处理Cancellation Token、CancellationSource这些，只要做到”能转发CancellationToken就转发“即可。ASP .NET Core会对用户请求中断进行处理。



## WhenAll

Task类中的重要方法：

1.Task<Task> WhenAny(IEnumerable<Task> tasks)等，任何一个Task完成，Task就完成

2.Task<TResult[]> WhenAll<TResult>(params Task<TResult>[]tasks)等，所有Task完成，Task才完成。用于等待多个任务执行结束，但是不在乎他们的执行顺序

3.FromResult()创建普通数值的Task对象

```c#
//这里没有await，所有这三个不会等待执行完成再执行下一行代码
Task<string> t1 = File.ReadAllTextAsync("FilePath1");
Task<string> t2 = File.ReadAllTextAsync("FilePath2");
Task<string> t3 = File.ReadAllTextAsync("FilePath3");

string[] strs = await Task.WhenAll(t1, t2, t3);
string s1 = str[0];
string s2 = str[1];
string s3 = str[2];

//读多个文件内字符的个数就可以使用WhenAll，把每一个文件都用Task来计算字符，用WhenAll来等待所有Task完成
```



## 异步其他问题

接口中的异步方法：

async是提示编译器为异步方法中的await代码进行分段处理的，而一个异步方法是否修饰了async对于方法的调用者来讲是没有区别的，因此对于接口中的方法或者抽象方法不能修饰成async

也就是说接口和抽象方法的Function无法实现，不存在什么方法的调用者



异步与yield：

yield return 不仅能简化数据的返回，而且可以让数据处理”流水线化“，提升性能。（这个可能不太了解，需要的时候问问AI查查资料）

在旧版的c#中，async方法中不能用yield。从c#8.0开始，把返回值声明为IAsyncEnumerable(不要带Task)，然后遍历的时候用await foreach()即可。

```c#
static async Task Main(string[] args)
 {
     await foreach(var item in test())
     {
         Console.WriteLine(item);
     }
 }

static async IAsyncEnumerable<string> test()
{
    yield return "hello";
    yield return "zd";
    yield return "zhoudian";
}
```















