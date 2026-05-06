// See https://aka.ms/new-console-template for more information


using EFCoreStuty;

class Program
{
    static async Task Main(string[] args)
    {
        using (MyDbContext ctx = new MyDbContext())
        {
            //ctx相当于逻辑上的数据库
            Book book = new Book { Title = "C# in Depth", Price = 99 };
            //插入
            ctx.Books.Add(book);//把book对象加入到Books这个逻辑上的表里面
            //ctx.SaveChanges();//把逻辑上的数据库的修改保存到物理数据库中==Update-Database
            await ctx.SaveChangesAsync();

        }
    }
}
