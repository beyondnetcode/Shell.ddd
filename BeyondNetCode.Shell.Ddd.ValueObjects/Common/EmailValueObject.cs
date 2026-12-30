using System.Text.RegularExpressions;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// An e-mail address, trimmed. It checks a reasonable shape (<c>local@domain.tld</c>), not the whole RFC 5322. Derive from it
    /// to use the error codes of the application.
    /// </summary>
    public partial class EmailValueObject : RuledStringValueObject
    {
        /// <summary>
        /// Practical maximum of an address (RFC 5321, 4.5.3.1.3).
        /// </summary>
        public const int MaxLength = 254;

        public const string DefaultInvalidCode = "validation.email-invalid";

        protected EmailValueObject(string value) : base(value)
        {
        }

        protected virtual string InvalidCode => DefaultInvalidCode;

        public static EmailValueObject Create(string? value) => new(Normalize(value));

        public static EmailValueObject Load(string value) => new(value);

        public static bool IsEmail(string? value) => value is { Length: <= MaxLength } && Pattern().IsMatch(value);

        protected static string Normalize(string? value) => value?.Trim() ?? string.Empty;

        protected override string? Check(string value) => IsEmail(value) ? null : InvalidCode;

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
        private static partial Regex Pattern();
    }
}
