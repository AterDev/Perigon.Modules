using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Share.Exceptions;

/// <summary>
/// throw new BusinessException when business error occurs
/// </summary>
/// <param name="LanguageKey">the key of language const</param>
/// <param name="statusCodes"></param>
/// <param name="arguments">Values used to format the localized message.</param>
[DebuggerNonUserCode]
public class BusinessException(
    string LanguageKey,
    int statusCodes = StatusCodes.Status500InternalServerError,
    params object[] arguments
) : Exception()
{
    public string LanguageKey { get; } = LanguageKey;
    public int StatusCodes { get; } = statusCodes;
    public object[] Arguments { get; } = arguments;
}
