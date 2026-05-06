# LINQ专题

为什么要学LINQ？

让数据处理变得简单

LINQ是从委托->Lambda->LINQ的过程

委托：

> 1.委托是可以指向方法的类型，调用委托变量时执行的就是变量指向的方法。
>
> 2..NET中定义了泛型委托Action(无返回值)和Func(有返回值)，所以一般不用自定义委托类型

  

LINQ中的扩展方法基本上都在System.Linq命令空间中



Lambda表达式：

委托变量不仅可以指向普通方法，还可以指向匿名方法。

```c#
Func<int, int, string> f1 = delegate(int i1, int i2){
    return $"{i1} + {i2} = {i1 + i2}";
};
string s = f1(1, 2);
```

匿名方法可以写成Lambda表达式

```c#
Func<int, int, string> f1 = (i1, i2) => {
    return $"{i1} + {i2} = {i1 + i2}";
};

string s = f1(1, 2);

//如果委托没有返回值，且方法体只有一行代码，可省略{}
Action f2 = () => Console.WriteLine("hello world");

//如果方法体只有一行代码，并且有返回值，可省略}{}以及return
Func<int, int, int> f3 = (i, j) => i + j;

//如果只有一个参数，那么参数的"()"也可以省略
Action<int> f3 = i => Console.WriteLine($"hello world{i}");
```

------



LINQ方法的背后

```c#
int[] nums = new int[] {9, 19, 29, 99, 999};
IEnumerable<int> result = nums.Where(a => a>10);
foreach(int i in result)
{
    Console.WriteLine(i);//19,29,99,999
}


//下面是自定义Where，算是Where的原理，要仔细理解下面的代码
static IEnumerable<int> MyWhere1(IEnumerable<int> items, Func<int, bool> f)
{
    List<int> result = new List<int>();
    foreach(int i in items)
    {
        if(f(i) == true)
        {
            result.Add(i);
        }
    }
    return result;
}

//利用迭代器机制，一遍获得数据一遍处理，而不是上面的函数一样要一次性全部处理完成再返回
static IEnumerable<int> MyWhere2(IEnumerable<int> items, Func<int, bool> f)
{
    foreach(int i in items)
    {
        if(f(i) == true)
        {
            yield return i;
        }
    }
}
```





## **常用扩展方法：**

Where、Count、Any(数据中是否有一条数据满足要求，返回Bool)



获取一条数据(是否带参数的两种写法)：

| Single          | 有且只有一条满足要求的数据 |
| --------------- | -------------------------- |
| SingleOrDefault | 最多只有一条满足要求的数据 |
| First           | 至少有一条，返回第一条     |
| FirstOrDefault  | 返回第一条或者默认值       |



OrderBy 排序、OrderByDescending(倒序排序)

```c#
var items = list.OrderBy(e => e.Age).ThenBy(e => e.Salary);
var items = list.OrderBy(e => e.Age).ThenByDescending(e => e.Salary);
```



限制结果集，获取部分数据：

Skip(n)跳过n条数据，Take(n)获取n条数据

```c#
//跳过两条数据，取三条数据
var items = list.Skip(2).Take(3);
```



**聚合函数：**

Max()、Min()、Average()、Sum()、Count()

```c#

int a = list.Where(e => e.Id > 6).Max(e => e.Salary);

```

分组：

GroupBy

```c#
 IEnumerable<IGrouping<int, Employee>> items = list.GroupBy(e => e.Age);
        foreach (IGrouping<int, Employee> group in items)
        {
            Console.WriteLine(group.Key);
            foreach (Employee emp in group)
            {
                Console.WriteLine("   " + emp);
            }
            Console.WriteLine("-------------------");
        }

//一般这样写,上面的代码是原始的，要理解
var items = list.GroupBy(e => e.Age);
```

**投影：**

投影指的是把集合中的每一项转换为另外一种类型

Select

```c#
 IEnumerable<string> items1 = list.Where(e => e.Age > 30).Select(e => e.Name + "," + e.Age);
        foreach (string i in items1)
        {
            Console.WriteLine(i);
        }

/*返回结果：Charlie,35
Ethan,40
Fiona,32
Ian,38*/

//匿名类型
//匿名类型没有名字，编译器在编译的时候转换成匿名类型，这里只能用var
var obj1 = new {Name = "dd", Salary = 1};

//投影和匿名类型的结合运用
 var items2 = list.Select(e => new
        {
            Name = e.Name, age = e.Age, gender = e.Gender ? "男" : "女"
        });

        foreach (var item in items2)
        {
            Console.WriteLine(item);
        }

/* 返回值
{ Name = Alice, age = 30, gender = 女 }
{ Name = Bob, age = 25, gender = 男 }
{ Name = Charlie, age = 35, gender = 男 }
{ Name = Diana, age = 28, gender = 女 }
{ Name = Ethan, age = 40, gender = 男 }
{ Name = Fiona, age = 32, gender = 女 }
{ Name = George, age = 29, gender = 男 }
{ Name = Hannah, age = 27, gender = 女 }
{ Name = Ian, age = 38, gender = 男 }
{ Name = Jane, age = 30, gender = 女 }
*/

var items3 = list.GroupBy(e => e.Age).Select(g => new {NianLing = g.Key, MaxS = g.Max(e => e.Salary),MinS = g.Min(e => e.Salary), Renshu = g.Count()});
   foreach (var e in items3)
        {
            Console.WriteLine(e);
        }
```





## 链式调用

集合转换：

有一些地方需要数组类型或者List类型的变量，我们可以用ToArray()方法和ToList()分别把IEnumerable<T>转换为数组类型和List<T>类型

```c#
IEnumerable<Employee> items1 = list.Where(e = e.Salary > 6000);
List<Employee> list2 = items1.ToList();
Employee[] array2 = items1.ToArray();
```



链式调用：

由于Where、Select、OrderBy、GroupBy、Take、Skip等返回值都是IEnumerable<T>类型，所以可以进行链式调用

注意GroupBy是返回的是IEnumerable<IGrouping<int, Employee>>这种类型





## **查询语法**

使用Where、OrderBy、Select等 扩展方法进行数据查询的写法叫做“LINQ方法语法”。还有一种“查询语法”的写法；

查询语法和方法语法在编译器层面中进行反编译进行分析发现其实是一样的，只不过写法不同

```c#
//示例(类似于SQL语法)：
var items = from e in list
    where e.Salary > 3000
    orderby e.Age
    select new {e.Name, e.Age, Gender = e.Gender?"男":"女"};
```





## LINQ面试问题

面试的时候的算法题一般尽量避免使用正则表达式、LINQ等这些高级的类库。



```c#
  //计算这些成绩的平均值
string question = "30,70,100,99,21,34,45,28,56,37,19,78";
IEnumerable<int> score = question.Split(",").Select(e => Convert.ToInt32(e));
double ans = score.Average();
Console.WriteLine(ans);

//统计一个字符串中每个字母出现的频率(忽略大小写)，然后按照从高到低的顺序输出出现的频率高于两次的单词和其出现的频次
string question = "asdfwefadfUHJHIGasdfasfedfasdfwzcvasdwefcvf";
string question = "hello World,asdfwefadfUHJHIGasdfasfedfasdfwzcvasdwefcvf";

        var ans = question
        .Where(c => char.IsLetter(c))
        .Select(c => char.ToLower(c))
        .GroupBy(c => c)
        .Select(g => new {g.Key, Count = g.Count() })   
        .OrderByDescending(e => e.Count);


        foreach (var item in ans)
        {
            Console.WriteLine($"{item.Key} : {item.Count}");
        }

```

