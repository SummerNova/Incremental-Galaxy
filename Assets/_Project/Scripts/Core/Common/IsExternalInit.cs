namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Lets C# 9 "init" setters compile on Unity's .NET profile, which lacks this type.
    /// </summary>
    internal static class IsExternalInit
    {
    }
}
