// See https://aka.ms/new-console-template for more information
// 
using System.Linq;
namespace LinqExample;

class Program
{
    static void Main(string[] args)
    {
        List<Employee> list = new List<Employee>();
        list.Add(new Employee() { Id = 1, Name = "Alice", Age = 30, Gender = false, Salary = 70000 });
        list.Add(new Employee() { Id = 2, Name = "Bob", Age = 25, Gender = true, Salary = 50000 });
        list.Add(new Employee() { Id = 3, Name = "Charlie", Age = 35, Gender = true, Salary = 80000 });
        list.Add(new Employee() { Id = 4, Name = "Diana", Age = 28, Gender = false, Salary = 60000 });
        list.Add(new Employee() { Id = 5, Name = "Ethan", Age = 40, Gender = true, Salary = 90000 });
        list.Add(new Employee() { Id = 6, Name = "Fiona", Age = 32, Gender = false, Salary = 75000 });
        list.Add(new Employee() { Id = 7, Name = "George", Age = 29, Gender = true, Salary = 52000 });
        list.Add(new Employee() { Id = 8, Name = "Hannah", Age = 27, Gender = false, Salary = 58000 });
        list.Add(new Employee() { Id = 9, Name = "Ian", Age = 38, Gender = true, Salary = 85000 });
        list.Add(new Employee() { Id = 10, Name = "Jane", Age = 30, Gender = false, Salary = 72000 });

        // IEnumerable<Employee> items1 = list.Where(e => e.Age > 30);
        // foreach (Employee emp in items1)
        // {
        //     Console.WriteLine(emp);
        // }

        // Console.WriteLine(list.Count(e => e.Age > 30 && e.Salary > 80000));


        //Employee e1 = list.Where(e => e.Name == "Jane").Single();
        // Employee e1 = list.Single(e => e.Name == "Jane");
        // Console.WriteLine(e1);

        //分组
        // IEnumerable<IGrouping<int, Employee>> items = list.GroupBy(e => e.Age);
        // foreach (IGrouping<int, Employee> group in items)
        // {
        //     Console.WriteLine(group.Key);
        //     foreach (Employee emp in group)
        //     {
        //         Console.WriteLine("   " + emp);
        //     }
        //     Console.WriteLine("-------------------");
        // }

        // //投影
        // IEnumerable<string> items1 = list.Where(e => e.Age > 30).Select(e => e.Name + "," + e.Age);
        // foreach (string i in items1)
        // {
        //     Console.WriteLine(i);
        // }

        // var items2 = list.Select(e => new
        // {
        //     Name = e.Name, age = e.Age, gender = e.Gender ? "男" : "女"
        // });

        // foreach (var item in items2)
        // {
        //     Console.WriteLine(item);
        // }


        //计算这些成绩的平均值
        // string question = "30,70,100,99,21,34,45,28,56,37,19,78";
        // IEnumerable<int> score = question.Split(",").Select(e => Convert.ToInt32(e));
        // double ans = score.Average();
        // Console.WriteLine(ans);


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

    }
}