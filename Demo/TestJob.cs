using Quartz;

namespace A.Demo
{
    public class TestJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("hello world:{0}", DateTime.Now.ToString());
        }
    }
}
