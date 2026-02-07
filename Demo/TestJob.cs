using Cracker.Scheduler;

namespace A.Demo
{
    public class TestJob : JobBase
    {
        public async override Task Invoke(JobRunningContext context)
        {
            Console.WriteLine("hello world:{0}", DateTime.Now.ToString());
        }
    }
}
