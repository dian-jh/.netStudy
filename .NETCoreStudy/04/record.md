# EFCore

什么是entity framework core

这个是ORM的一种实现

什么是ORM

Object Relational Mapping。让开发者用对象操作的形式操作关系型数据库，ORM就是负责传统的关系型数据库跟对象之间进行转换映射





对于后台系统、信息系统和数据库相关开发工作量大的系统，且团队比较稳定，用EF Core；对于互联网系统等数据库相关工作量不大的系统，或者团队不稳定，用Dapper



**用什么数据库**

1. EF Core是对于底层ADO .NET Core的封装，因此ADO .NET Core支持的数据库不一定被EF Core支持。
2. EF Core支持所有主流的数据库。可以自己实现Provider支持其他数据库。
3. 对于SQLServer支持最完美。MySQL、PostgreSQL也不错。这三者是.NET中用的最多的三个。



**开发环境搭建**

1、经典步骤：建实体类；建DbContext；生产数据库；编写调用EF Core的业务代码。

2、Book.cs

```c#
public class Book
{
    public long Id {get; set;}
    public string Title{get; set;}
    ....
}
```

3、Install-Package： Microsoft.EntityFrameworkCore.sqlServer

4、

```c#
public class BookConfig : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("T_Books");
    }
}
```

5、

```c#
//创建继承自DbContext的类
//OnConfigurating方法：数据库的连接
//OnModelCreating方法：BookConfig : IEntityTypeConfiguration<Book>在哪，一般都是写当前这个类所在的程序集，然后就会解析所有实现了IEntityTypeConfiguration接口的这个类：modelBuilder.ApplyConfigurationsFromAssembly(this.GetType.Assembly);

public class MyDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Person> Persons { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EFCoreStudy;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
    }
}
```







**Migration数据库迁移**

面向对象的ORM开发中，数据库不是程序员手动创建的，而是由Migration工具生成的。关系数据库只是盛放模型数据的一个媒介而已，理想状态下，程序员不用关系数据库的操作。

根据对象的定义变化，自动更新数据库中的表以及表结构的操作，叫做Migration(迁移)

迁移可以分为多步，也可以回滚

在**程序包管理控制台**中执行如下命令：Add-Migration InitialCreate会自动在项目的Migrations文件夹中生成操作数据库的c#代码。

使用Update-Database就可以把c#代码表示的表结构转换到数据库中



**修改表结构**

把修改后表结构后，再次执行Add-Migration 命令，再执行Update-Database即可

```c#
MyDbContext ctx = new MyDbContext()
 ctx.Books.Add(book);//把book对象加入到Books这个逻辑上的表里面
 //ctx.SaveChanges();//把逻辑上的数据库的修改保存到物理数据库中==Update-Database
 await ctx.SaveChangesAsync();
```

查询数据

DbSet实现了IEnumerable<T>接口，因此可以对DbSet实施Linq操作来进行数据查询。EFCore会把Linq操作转换为SQL语句。

```c#
var books = ctx.Books.Where(b => b.Price > 80);
```

修改

```c#
var b = ctx.Books.Single(b => b.Title == "安安");
b.AuthorName = "zd";
await ctx.SaveChangesAsync();
```

删除

```c#
var b = ctx.Books.Single(b => b.Title == "安安");
ctx.Books.Remove(b);
await ctx.SaveChangesAsync();
```





**FluentAPI**

两种配置方式

1、Data Annotation  把配置以特性的形式标注在实体类中

```c#
[Table("T_Cats")]
public class Cat
{
    public long Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
}
//优点简单，缺点耦合，这么写就明显定好了往关系型数据库存的事实
```

2、Fluent API  把配置写到单独的配置类中

优点：解耦、缺点：复杂

```c#
public class BookConfig : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("T_Books");
        builder.Property(b => b.Title).HasMaxLength(50).IsRequired();
        builder.Property(b => b.AuthorName).HasMaxLength(20).IsRequired();
    }
}
```

设置默认值、排除属性映射、配置主键、索引、符合索引、唯一索引、聚集索引等等



Fluent API中很多方法都有多个重载方法。比如HasIndex、Property()



**主键方案**

混合自增和Guid(非复合主键)。用自增列做物理上的主键，用Guid列做逻辑上的主键。把自增列设置为表的主键，而在业务上查询数据时把Guid当主键用。在和其他表关联以及和外部系统通讯的时候都是使用Guid列。不仅保证了性能，而且利用了Guid的优点，而且减轻了主键自增性导致主键值可被预测带来的安全性问题





**深入研究Migrations**

1. 使用迁移脚本，可以对当前连接的数据库执行编号更高的迁移，这个操作叫做“向上迁移”(Up),也可以执行把数据库回退到旧的迁移，这个操作叫“向下迁移”(Down)
2. 除非有必要，否则不要删除Migrations文件夹下的代码



Migrations其他命令

1、Update-Database xxx  把数据库**Up/Down**到xxx的状态，迁移脚本不动

2、Remove-migration        删除最后一次的迁移脚本

3、Script-Migration            生成迁移SQL代码。有了Update-Database为什么还要生成SQL脚本呢？对于生产环境下需要生成数据库脚本

可以生成版本D到版本F的SQL脚本：

Script-Migration D F

生成版本D到最新版本的SQL脚本：Script-Migration D





## EFCore 反向工程

1. 根据数据库表来反向生成实体类
2. Scaffold-DbContext 'Server.;Database=demol;Trusted_Connection=True;MultipleActiveResultSets=true' Microsoft.EntityFrameworkCore.SqlServer

反向工程只适合于已有的表来生成实体类的情况，不建议DBFirst



## EFCore底层原理

为什么需要了解EFCore底层原理？

> 框架是帮着程序员简化工作，而不是把程序员变成傻子------杨中科



应用程序->EFCore->ADO .NET Core->数据库

这里EFCore就是把c#代码翻译成SQL语句扔给ADO .NET Core再扔给数据库最后去执行

EFCore的底层是ADO .NET Core，EFCore不能直接与数据库进行对话



结论就是：EFCore就是把C#代码转换成SQL语句的框架





## EFCore做不到的事

c#千变万化；SQL功能简单。存在合法的c#语句无法被翻译为SQL语句的情况

例如：

```c#
var books = ctx.Books.Where(b => IsOK(b.Title));
private static bool IsOK(string s)
{
    return s.Contain("张");
}
```





## 查看EF生成的SQL

方法一：标准日志

```c#
public static readonly ILoggerFactory MyLoggerFactory = LoggerFactory.Create(builder => {
    builder.AddConsole();//输出到控制台
});
optionsBuilder.UseLoggerFactory(MyLoggerFactory);
```

方法二：简单日志

optionsBuilder.LogTo(Console.WriteLine);

可以自己写代码过滤一些不需要的消息

方法三：TOQUERYSTRING

1. 上面两种方法无法直接得到一个操作的SQL语句，而且在操作很多的情况下，容易混乱
2. EFCore的Where方法返回的是IQueryable类型， DbSet也实现了IQueryable接口。IQueryable有扩展方法ToQueryString()可以获得SQL。
3. 不需要真的执行查询才获取SQL语句；**只能获取查询操作**的。

```c#
IQueryable<Books> books = ctx.Books.Where(b => b.Price > 80);
string sql = books. ToQueryString();
Console.WriteLine(sql);
```



总结：

写测试代码，用简单日志；正式需要记录SQL给审核人员或者排查故障，用标准日志；开发阶段，从繁琐的查询操作中立即看到SQL，用ToQueryString()。





## 一对一、一对多、多对多配置

实体间关系配置三部曲：实体类中关系属性；Fluent API关系配置；使用关系操作

EFCore中实体间关系的配置的套路：

HasXXX(...).WithXXX(...);

有XXX、反之带有XXX

XXX可选值One、Many

一对多：HasOne(...).WithMany(...);

一对一：HasOne(...).WithOne(...);

多对多：HasMany(...).WithMany(...);



一对多

文章实体Article、评论实体类Comment

```c#
public class CommentkConfig : IEntityTypeConfiguration<Comment>0
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("T_Comments");
        builder.HasOne<Article>(c => c.TheArticle).WithMany(a => a.TheComments).IsRequired();
    }
}


//一对多关系数据的获取
//获取关系数据
Article a = ctx.Articles.Include(a => a.TheComments).Single(a => a.Id ==1);
Comment cmt = ctx.Comments.Include(c => c.TheArticle).Single(c => c.Id == 1); 
```

额外的外键属性

为什么需要外键属性

1. EFCore会在数据表中建外键列
2. 如果需要获取外键列的值，就需要做关联查询，效率低下
3. 需要一种不需要Join直接获取外键列的值的关系

设置外键属性

1. 在实体类中显式声明一个外键属性
2. 关系配置中通过HasForeignKey(c => c.ArticleId)指定这个属性为外键
3. 除非必要，否则不用声明，因为会引入重复



导航属性---------一个属性可以访问到另外一种类型的实体

**单向导航属性**

有时候双向导航属性会导致实体非常的冗杂

不设置反向的属性，然后配置的时候WithMany()不设置参数即可

```c#
public class CommentConfig : IEntityTypeConfiguration<Comment>0
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("T_Comments");
        builder.HasOne<Article>(c => c.TheArticle).WithMany().IsRequired();//单行导航的时候WithMany里面为null就行
    }
}
```

选择：

对于**主从结构**(如：文章和评论)的"一对多"表关系，一般是声明的双向导航属性

对于其他的“一对多”表关系：如果表属于被很多表引用的基础表，则用单项导航属性，否则可以自由决定是否用双向导航属性





**自引用的组织结构树**

```c#
//有点类似于树形结构?
class OrgUnit
{
    public long Id {get; set;}
    public string Name {get; set;}
    public OrgUnit Parent {get; set;}
    public List<OrgUnit> Children {get; set;} = new List<OrgUnit>();
}
//Config
public class OrgUnitConfig : IEntityTypeConfiguration<OrgUnit>0
{
    public void Configure(EntityTypeBuilder<OrgUnit> builder)
    {
        builder.ToTable("T_OrgUnits");
        builder.HasOne<OrgUnit>(o => o.Patent).WithMany(o => o.Children);//根节点没有parent，因此这个关系不能修饰成“不可为空”
    }
}
```



**一对一**

如：订单-----快递单、采购申请单-----采购订单

配置：builder.HasOne<Delivery>(o => o.Delivery).WithOne(d => d.Order).HasForeignKey<Delivery>(d => d.OrderId);

**多对多**

如：老师------学生

多对多需要**中间表**

对于开发者来说不需要关心这个中心表，只用配置一下中间表的名字是什么就好了

配置：

builder.HasMany<Teacher>(s => s.Teachers).WithMany(t => t.Students).UsingEntity(j => j.Totable("T_Students_Teachers"));







**为什么有了IEnumerable了，还要用IQueryable呢**

不同的Where方法

1. 对普通集合和DbSet调用的Where方法，虽然用起来一样，但是“转到定义”后看到的是不同的方法
2. 普通集合的版本(IEnumerable)是在内存中过滤(客户端评估),而IQueryable版本则是把查询操作翻译成SQL语句(服务器端评估)
3. 通常来讲客户端评估效率要低一些

经过使用IEnumerable后发现是先把所有数据都查出来再进行Where匹配，如果数据量过大，会非常影响效率。

可能偶尔有时候客户端评估效率会高一些。



**IQueryable的延迟执行**

IQueryable只有在遍历的时候才会执行，如果只查询不遍历的话，是不会执行SQL语句的

```c#
IQueryable<Article> arts = ctx.Articles.Where(a => a.Title.Contains("微软"));//没有SQL操作,只是构建了一个可以被执行的查询

foreach(var a in arts)//Select操作在遍历里面
{
    
}

//对于IQueryable接口调用非终结方法的时候不会执行查询，而调用终结方法的时候则会立即执行查询
//终结方法：遍历、ToArray()、ToList()、Min()、Max()、Count()等
//非终结方法：GroupBy()、OrderBy()、Include()、Skip()、Take()等
//简单判断：一个方法的返回值类型如果是IQueryable类型，那么这个方法一般就是非终结方法，否则就是终结方法
```

为什么用延迟执行？

```c#
static void QueryArticles(string searchWords, bool searchAll, bool orderByPrice, double upperPrice)
{
    using(MyDbContext ctx = new MyDbContext())
    {
        IQueryable<Article> arts = ctx.Articles.Where(a => a.Price <= upperPrice)
        if(searchAll)
        {
            arts = arts.Where(......)
        }
        else
        {
             arts = arts.Where(......)
        }
        if(orderByPrice)
        {
             arts = arts.Where(......)
        }
        foreach(....)
    }
}
```





## EFCore分页查询

分页的实现

1、Skip(3).Take(8)最好显式指定排序规则

2、需要知道满足条件的数据的总条数：用IQueryable的复用LongCount和Count

3、页数：long pageCount = (long) Math.Ceiling(count * 1.0 / pageSize) 

```c#
//打印某一页数据以及总页数
static void PrintPage(int pageIndex, int pageSize)
{
    using(MyContext ctx = new MyContext())
    {
        IQueryable<Article> arts = ctx.Articles.Where(a => !a.Title.Contains("zd"));
        var items = arts.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        foreach()....
        long count = arts.LongCount();
        long pageCount = (long)Math.Ceiling(count*1.0/pageSize);
        
    }
}
```





**IQueryable是一次性把数据加载到内存中吗？**

1、DataReader：分批从数据库服务器读取数据。内存占用小、DB连接占用时间长

2、DataTable：把所有数据都一次性从数据库服务器加载到客户端内存中。内存占用大，节省DB连接

IQueryable内部就是在调用DataReader 

**何时需要一次性加载**

1. 场景1：遍历IQueryable并且进行数据处理的过程很耗时
2. 场景2：如果方法需要返回查询结果，并且在方法里销毁DbContext的话，是不能返回IQueryable的。必须一次性加载返回
3. 场景3：多个IQueryable的遍历嵌套。很多数据库的ADO.NET Core Provider是不支持多个DataReader同时执行的。把连接字符串中的MultipleActiveResultSets = true删掉，其他数据库不支持这个。



## EF执行非查询原生SQL语句

写原生SQL语句的原因

尽管EFCore已经非常强大，但是仍然存在着无法被写成标准EFcore调用的SQL语句，少数情况下仍然需要写原生SQL

如可能无法跨数据库

三种情况：非查询语句、实体查询、任意SQL查询

非查询语句：

```c#
using(MyDbContext ctx = new MyDbContext())
{
    await ctx.Database.ExecuteSqlInterpolatedAsync("SQL语句");
}
```

实体查询：

```c#
using(MyDbContext ctx = new MyDbContext())
{
    var queryable = ctx.Articles.FrmSqlInterpolated("SQL语句");
}
//局限性：
//SQL查询必须返回实体类型对应数据库表的所有列；
//结果集中的列名必须与属性映射到的列名称匹配。
//只能单表查询，不能使用Join语句进行关联查询。但是可以在查询后面使用Include()来进行关联数据的获取。
```

**任意SQL查询**：

FrmSqlInterpolated只能单表查询，但是在实现报表查询等的时候，SQL语句通常是非常复杂的，不仅要多表joion,而且返回的查询结果一般也都不会和一个实体类完整对应。因此需要一种执行任意SQL查询语句的机制

EFCore中允许把视图或存储过程映射为实体，因此可以把复杂的查询语句写成视图或存储过程，然后再声明对应的实体类，并且再DbContext中配置对应的DbSet

不推荐写存储过程，项目复杂查询很多，导致：视图太多；非实体的DbSet；Dbset膨胀



dbCxt.Database.GetDbConnection()获得ADO.NET Core的数据库连接对象。

```c#
DbConnection conn = ctx.Database.GetDbConnection();
if(conn.State != System.Data.ConnectionState.Open)
{
    await conn.OpenAsync();
}

using(var cmd = conn.CreateCommand())
{
    cmd.CommandText = "select Price, Count(*) from T_Articles group by Price";
    using(var reader = await cmd.ExecuteReaderAsync())
    {
        while(await reader.ReadAsync())
        {
            double price = reader.GetDouble(0);
            //......
        }
    }
}
```





## 如何知道实体变了

快照更改跟踪

1. 实体类没有实体属性值更改的通知机制，EFCore是如何检测到变化的呢
2. 快照更改跟踪：首次跟踪一个实体的时候，EFCore会创建这个实体的快照。执行SaveChanges()等方法时，EFCore将会把存储的快照中的值与实体的当前值进行比较



只要一个实体对象和DbContext发生任何的关系(查出来，Add，和与DbContext有关系的其他对象产生关系)都默认会被DbContext跟踪





## 并发控制

并发控制：避免多个用户同时操作资源造成的并发冲突问题

数据库层面的两种策略：悲观、乐观

悲观并发控制

MySQL方案：select * from T_Housrs where Id = 1 for update

如果有其他的查询操作也使用for update来查询id=1的这条数据的话，那些查询就会被挂起，一直到针对这条数据的更新操作完成从而释放这个行锁，代码才会继续执行

对于并发控制，要用事务控制

```c#
using(var tx = ctx.Database.BeginTransaction())
{
    ....
        
        tx.Commit();
}
```

悲观锁在数据量很大的情况下非常影响性能，频繁锁定线程，系统并发量也会下降，甚至会导致死锁



乐观并发控制：并发令牌

update T_Houses set Owner=新值 where Id=1 and Owner=旧值

当update的时候，如果数据库中的Owner值已经被其他操作者更新为其他值了，那么where语句的值就会变成false，因此这个Update语句影响的行数就是0，EFCore就知道“发生并发冲突”了，因此SaveChanges()方法就会抛出DbUpdateConcurrencyException异常

乐观不会造成死锁的问题，尽可能使用乐观的方法来实现

乐观并发控制：RowVersion





## 表达式树

表达式树：树形数据结构表示代码，以表示逻辑运算，以便可以在运行时访问逻辑运算的结构

从Lambda表达式来生成表达式树：Expression<Func<Book, bool>> e1 = b =>b.Price>5;(=左边是表达式树的类型，右边是表达式树的表达式)

expression和委托的关系和区别

Expression对象存储了运算逻辑，它把运算逻辑保存成抽象语法树(AST),可以在运行时动态获取运算逻辑。而普通委托则没有

```c#
Expression<Func<Book, bool>> e1 = b =>b.Price>5;
using(MyDbContext ctx = new MyDbContext())
{
    ctx.Books.Where(e1).ToArray();
}
```





**通过代码动态构建表达式树**

1. 只有通过代码动态构建表达式树才能更好的发挥表达式树的能力
2. ParameterExpression、BinaryExpression、MethodCallExpression、ConstantExpression等类几乎都没有提供构造方法，而且所有属性也几乎都是只读的，因此我们一般不会直接创建这些类的实例，而是调用Expression类的Parameter、MakeBinary、Call、Constant等静态方法来生成， 这些静态方法我们一般称作创建表达式树的工厂方法，而属性则通过方法参数类设置。



```c#
//Expression<Func<Book, bool>> e1 = b =>b.Price>5;

ParameterExpression paramExprB = Expression.Parameter(typeof(Book), "b");
ConstantExpression constExpr5 = Expression.Constant(5.0, typeof(double));
MemberExpression memExprPrice = Expression.MemberAccess(paramExprB, typeof(Book).GetProperty("Price"));
BinaryExpression binExpGreaterThan = Expression.GreaterThan(memExprPrice, constExpr5);
Expression<Func<Book, bool>> exprRoot = Expression.Lambda<Func<Book, bool>>(binExpGreaterThan, paramExprB);

using(MyDbContext ctx = new MyDbContext())
{
    ctx.Books.Where(exprRoot).ToArray();
}

///////////////////////////////////////////////////////////////////

//动态生成表达式树

Console.WriteLine("请选择输出筛选方式，1：大于，2：小于");
string s = Console.ReadLine();

ParameterExpression paramExprB = Expression.Parameter(typeof(Book), "b");
ConstantExpression constExpr5 = Expression.Constant(5.0, typeof(double));
MemberExpression memExprPrice = Expression.MemberAccess(paramExprB, typeof(Book).GetProperty("Price"));
BinaryExpression binExpCompare;
if(s == "1") binExpCompare = Expression.GreaterThan(memExprPrice, constExpr5);
else		binExpCompare = Expression.LessThan(memExprPrice, constExpr5);
Expression<Func<Book, bool>> exprRoot = Expression.Lambda<Func<Book, bool>>(binExpGreaterThan, paramExprB);


////////////////////////////
//下面的代码亦可以跟上面一样动态生成， 使用if判断等等
var b = Parameter(
	typeof(Book),
    "b"
);
var expr = Lambda<func<Book,bool>>)(
	GreaterThan(
        MakeMemberAccess(b,
                         typeof(Book).GetProperty("Price")
                        ),
        Constant(5.0)
    ),
    b
);
```





**让动态构建表达式树"动态"起来**

动态构建表达式树最有价值的地方就是运行时根据条件的不同生成不同的表达式树

```c#
Main()
{
    var books = QueryBooks("Price", 18.0);
    
}

static IEnumerable<Book> QueryBooks(string propertyName, object value)
{
    using(TestDbContext ctx = new TextDbContext())
    {
        /*Expression<Func<Book, bool>> e1 = e=> e.AuthorName == "zd";
        return ctx.Books.Where(e1).ToList;*/
        Expression<Func<Book, bool>> e1;
        var e = Parameter(
            typeof(Book),
            "e"
        );
        Type valueType = value.GetType();
        if(valueType.IsPrimitive)//原始类型
        {
            e1 = Lambda<Func<Book, bool>>(
                Equal(
                    MakeMemberAccess(e,
                                     typeof(Book).GetProperty(propertyName)
                                    ),
                    Constant(value)
                ),
                e
            );
        }
        else
        {
            e1 = Lambda<Func<Book, bool>>(
                MakeBinary(ExpressionType.Equal, 
                           MakeMenberAccess(e,
                                            typeof(Book).GetProperty(propertyName)
                                           ),
                           Constant(value), false,
                           typeof(string).GetMethod("op_Equality")
                          ),
                e
            );
        }
        return ctx.Books.Where(e1).ToList;
    }
}
```





## 不用生成IL代码实现Select的动态化

1. Select参数中传递一个数组：Select(b => new object[]{b.Id, b.Title})
2. 把列对应的属性的访问表达式放到一个Expression数组中，然后使用Expression.NewArrayInit构建一个代表数组的NewArrayExpression表达式对象，然后就可以用这个NewArrayExpression对象来供Select调用来执行了

```c#
static IEnumerable<object[]> Query(params string[] propertyNames) where T : class
{
    var p = Parameter(typeof(T));
    List<Expression> propExprList = new List<Expression>();
    foreach(var propName in propertyNames)
    {
        Expression propExpr = Convert(MakeMenberAccess(p,
                                                       typeof(T).GetProperty(propName)),typeof(object));
        propExprList.Add(propExpr);
    }
    var newArrayExpr = NewArrayInit(typeof(object),propExprList.ToArray());
    var selectExpr = Lambda<Func<T, object[]>>(newArrayExpr, p);
    using(TestDbContext ctx = new TestDbContext())
    {
        return ctx.Set<T>().Select(selectExpr).toArray();
    }
}

//使用
var items = Query<Book>("Id", "Price", "Title");
foreach(......)
```





## 尽量避免使用动态构建表达式树

表达式树易读性差，维护起来很难

一般只有在编写不特定于某个实体类的通用框架的时候，由于无法在编译器确定要操作的类名、属性等，所以才需要编写动态构建表达式树的代码。否则为了提高代码的可读性和可维护性，要尽量避免动态构建表达式树。而是用IQueryable的延迟执行特性来动态构造。









## 补充

在EFcore中，有一个缓存ChangeTracker，EFcore在进行查询数据的时候，是先查的缓存再查数据库，也就是说，服务器在进行FindAsync的时候先查ChangeTracker->缓存命中直接返回，未命中查询数据库；

因此对于软删除对象，在把对象软删除的时候，在SaveChangesAsync之后要清空这些软删除对象缓存，不然会出现已经软删除了但是还能查得到的问题

例：

```c#
  public async override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
  {
      var softDeletedEntities = this.ChangeTracker.Entries<ISoftDelete>()
          .Where(e => e.State == EntityState.Modified && e.Entity.IsDeleted)
          .Select(e => e.Entity).ToList();//在提交到数据库之前，记录那些被“软删除”实体对象。一定要ToList()，否则会延迟到ForEach的时候才执行

      var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
      softDeletedEntities.ForEach(e => this.Entry(e).State = EntityState.Detached);//把被软删除的对象从Cache删除，否则FindAsync()还能根据Id获取到这条数据
      //因为FindAsync如果能从本地Cache找到，就不会去数据库上查询，而从本地Cache找的过程中不会管QueryFilter
      //就会造成已经软删除的数据仍然能够通过FindAsync查到的问题，因此这里把对应跟踪对象的state改为Detached，就会从缓存中删除了
      return result;
  }
```

