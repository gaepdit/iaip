using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Iaip.CxApi.Utilities;

[DebuggerStepThrough]
public static class Guard
{
    public static T NotNull<T>(T value, [CallerArgumentExpression("value")] string? parameterName = null) =>
        value ?? throw new ArgumentNullException(parameterName);

    public static void NotNullOrWhiteSpace(
        string? value, [CallerArgumentExpression("value")] string? parameterName = null)
    {
        // The original parameter name should be passed through so that the correct name is returned to the original caller.
        NotNull(value, parameterName);

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null, empty, or white space.", parameterName);
    }

    public static void Positive(int value, [CallerArgumentExpression("value")] string? parameterName = null)
    {
        if (value <= 0) throw new ArgumentException("Value must be positive (greater than zero).", parameterName);
    }
}
