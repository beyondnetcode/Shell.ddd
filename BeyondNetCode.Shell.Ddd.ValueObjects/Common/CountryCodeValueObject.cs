namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// A country by its ISO 3166-1 alpha-2 code: two upper-case letters. It checks the shape, not that the code is assigned. Input is trimmed but not
    /// upper-cased. Derive from it to use the error codes of the application.
    /// </summary>
    public class CountryCodeValueObject : RuledStringValueObject
    {
        public const int Length = 2;
        public const string DefaultInvalidCode = "validation.country-code-invalid";

        protected CountryCodeValueObject(string value) : base(value)
        {
        }

        protected virtual string InvalidCode => DefaultInvalidCode;

        public static CountryCodeValueObject Create(string? value) => new(Normalize(value));

        public static CountryCodeValueObject Load(string value) => new(value);

        public static bool IsWellFormed(string? value) => value is { Length: Length } && value.All(char.IsAsciiLetterUpper);

        protected static string Normalize(string? value) => value?.Trim() ?? string.Empty;

        protected override string? Check(string value) => IsWellFormed(value) ? null : InvalidCode;
    }
}
