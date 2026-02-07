namespace Cracker.Scheduler;

internal class ExeApiJob : JobBase
{
    public async override Task Invoke(JobRunningContext context)
    {
        var type = (string?)context.Get(JobDataKeyConstants.JOB_TYPE);
        if (type != JobDataKeyConstants.JOB_TYPE_VALUE) return;

        var api = (string?)context.Get(JobDataKeyConstants.JOB_EXE_API);
        var method = (string?)context.Get(JobDataKeyConstants.JOB_EXE_API_METHOD);
        if (string.IsNullOrEmpty(api) || string.IsNullOrEmpty(method) || !IsSupportMethod(method)) return;

        var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
        if (method == "GET")
        {
            await httpClient.GetAsync(api);
        }
        if (method == "POST")
        {
            var content = new StringContent((string?)context.Get(JobDataKeyConstants.JOB_EXE_API_BODY) ?? "");
            await httpClient.PostAsync(api, content);
        }
    }

    private static bool IsSupportMethod(string method)
    {
        return method == "GET" || method == "POST";
    }
}
