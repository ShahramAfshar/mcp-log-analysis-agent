namespace LogAgent.AgentClient.Agent;

public static class LogAnalyzer
{
    public static string Analyze(string rawLog, int minutesAgo)
    {
        // اینجا می‌توانی Regex و Parsing حرفه‌ای‌تر اضافه کنی
        var isTimeout = rawLog.Contains("Database connection timeout", StringComparison.OrdinalIgnoreCase);
        var server = "SQL-Server-01";
        var timeoutMs = 30000;
        var timeoutSeconds = timeoutMs / 1000;

        if (isTimeout)
        {
            return
                $"بررسی لاگ‌های {minutesAgo} دقیقه گذشته نشان می‌دهد سرویس پرداخت به دلیل Timeout در اتصال به دیتابیس {server} دچار خطای ۵۰۰ شده است. " +
                $"سرور دیتابیس پس از {timeoutSeconds} ثانیه به درخواست پاسخ نداده است.";
        }

        return "لاگ‌ها بررسی شد، اما الگوی مشخصی برای خطای Timeout دیتابیس یافت نشد.";
    }
}
