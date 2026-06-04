using System.Collections.Generic;
using System.Linq;

namespace TodoStreak.Core;

public sealed class TodoOperationResult
{
    public TodoOperationResult(bool success, IEnumerable<string> messages)
    {
        Success = success;
        Messages = messages.ToList();
    }

    public bool Success { get; }
    public IReadOnlyList<string> Messages { get; }
    public string Message => Messages.Count == 0 ? string.Empty : string.Join(System.Environment.NewLine, Messages);

    public static TodoOperationResult Ok(params string[] messages)
    {
        return new TodoOperationResult(true, messages);
    }

    public static TodoOperationResult Ok(IEnumerable<string> messages)
    {
        return new TodoOperationResult(true, messages);
    }

    public static TodoOperationResult Fail(params string[] messages)
    {
        return new TodoOperationResult(false, messages);
    }
}
