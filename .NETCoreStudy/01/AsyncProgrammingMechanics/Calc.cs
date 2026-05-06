namespace AsyncProgrammingMechanics;

public static class Calc
{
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
}
