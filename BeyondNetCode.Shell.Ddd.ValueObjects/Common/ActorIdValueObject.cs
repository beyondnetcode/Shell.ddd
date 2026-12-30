namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// Who did something: the <c>sub</c> of the caller, or the name of the process that acted on its own. Derive from it to use
    /// the error codes of the application.
    /// </summary>
    public class ActorIdValueObject : RuledStringValueObject
    {
        public const int MaxLength = 100;
        public const string DefaultRequiredCode = "validation.actor-required";
        public const string DefaultTooLongCode = "validation.actor-too-long";

        protected ActorIdValueObject(string value) : base(value)
        {
        }

        protected virtual string RequiredCode => DefaultRequiredCode;

        protected virtual string TooLongCode => DefaultTooLongCode;

        public static ActorIdValueObject Create(string? value) => new(value ?? string.Empty);

        public static ActorIdValueObject Load(string value) => new(value);

        protected override string? Check(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return RequiredCode;
            }

            return value.Length > MaxLength ? TooLongCode : null;
        }
    }
}
