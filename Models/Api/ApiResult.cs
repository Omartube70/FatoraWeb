using System.Text.Json.Serialization;

namespace SeeCash.Models.Api;

public class ApiResult<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    [JsonPropertyName("errors")]
    public List<string>? Errors { get; set; }
}

public class ApiResult
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("errors")]
    public List<string>? Errors { get; set; }
}

public class ApiException : Exception
{
    public int? StatusCode { get; }
    public List<string>? Errors { get; }

    public ApiException(string message, int? statusCode = null, List<string>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}

/// <summary>
/// Turns a failed call into an <see cref="ApiException"/> whose message says what really happened: the server's own message when
/// it sent one, otherwise a plain Arabic reason for the status (too many requests, session ended, server restarting ...), always
/// with the HTTP code. Pages show that message instead of a generic "could not load".
/// </summary>
public static class ApiFailure
{
    public static ApiException From(int status, string? serverMessage, string raw, List<string>? errors)
    {
        string? detail = serverMessage;
        string? correlationId = null;

        // the server's unhandled-error and model-binding answers are ProblemDetails (title / detail), not our ApiResponse
        if (!string.IsNullOrWhiteSpace(raw) && raw.TrimStart().StartsWith('{'))
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(raw);
                var root = doc.RootElement;
                string? Text(string name) => root.TryGetProperty(name, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.String ? v.GetString() : null;

                detail ??= Text("message") ?? Text("detail") ?? Text("title");
                correlationId = Text("correlationId");
            }
            catch (System.Text.Json.JsonException) { }
        }

        var reason = Describe(status);
        string message;

        if (status == 429)
            message = $"{reason} (HTTP 429)";
        else if (!string.IsNullOrWhiteSpace(detail) && status is 400 or 409 or 422)
            message = detail;       // written for the person at the screen (a validation message)
        else if (!string.IsNullOrWhiteSpace(detail) && status != 500)
            message = $"{reason}: {detail} (HTTP {status})";
        else
            message = $"{reason} (HTTP {status})";

        if (correlationId is not null)
            message += $" — رقم المتابعة: {correlationId}";

        return new ApiException(message, status, errors);
    }

    public static string Describe(int status) => status switch
    {
        400 => "طلب غير صحيح",
        401 => "انتهت جلسة الدخول — سجّل الدخول من جديد",
        403 => "ليس لديك صلاحية لعرض هذه البيانات",
        404 => "هذه الصفحة غير موجودة على السيرفر — غالباً لم يُحدَّث السيرفر بعد",
        408 or 504 => "السيرفر تأخر في الرد (قاعدة البيانات مشغولة) — ضيّق الفلتر وحاول مرة أخرى",
        429 => "طلبات كثيرة على السيرفر — الحد المسموح ٦٠ طلب في الدقيقة، انتظر دقيقة ثم حاول مرة أخرى",
        502 or 503 => "السيرفر لا يرد الآن (قد يكون يعيد التشغيل) — حاول بعد قليل",
        >= 500 => "السيرفر أعاد خطأً داخلياً",
        _ => "خطأ غير متوقع"
    };
}
