namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// A currency by its ISO 4217 code: three upper-case letters. It checks the shape, not that the code is assigned. Input is trimmed but not
    /// upper-cased. Derive from it to use the error codes of the application.
    /// </summary>
    public class CurrencyCodeValueObject : RuledStringValueObject
    {
        public const int Length = 3;
        public const string DefaultInvalidCode = "validation.currency-code-invalid";

        protected CurrencyCodeValueObject(string value) : base(value)
        {
        }

        protected virtual string InvalidCode => DefaultInvalidCode;

        public static CurrencyCodeValueObject Create(string? value) => new(Normalize(value));

        public static CurrencyCodeValueObject Load(string value) => new(value);

        public static bool IsWellFormed(string? value) => value is { Length: Length } && value.All(char.IsAsciiLetterUpper);

        protected static string Normalize(string? value) => value?.Trim() ?? string.Empty;

        protected override string? Check(string value) => IsWellFormed(value) ? null : InvalidCode;
    }
}
