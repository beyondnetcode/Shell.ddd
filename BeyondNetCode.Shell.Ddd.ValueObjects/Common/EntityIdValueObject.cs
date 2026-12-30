using BeyondNetCode.Shell.Ddd.ValueObjects.Validators;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// Base for typed identifiers (<c>OrderId</c>, <c>TenantId</c>). It reads as <see cref="Guid"/> and an empty one is invalid.
    /// </summary>
    public abstract class EntityIdValueObject : IdValueObject, ICheckedValue
    {
        public const string DefaultRequiredCode = "validation.id-required";

        protected EntityIdValueObject(Guid value) : base(value)
        {
        }

        public IReadOnlyList<string> Problems => BrokenRules.GetBrokenRules().Select(r => r.Message).ToList();

        /// <summary>
        /// Gets the code recorded when the identifier is empty.
        /// </summary>
        protected virtual string RequiredCode => DefaultRequiredCode;

        public static implicit operator Guid(EntityIdValueObject value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return value.GetValue();
        }

        public static bool operator ==(EntityIdValueObject? left, EntityIdValueObject? right) => Equals(left, right);

        public static bool operator !=(EntityIdValueObject? left, EntityIdValueObject? right) => !Equals(left, right);

        public override void AddValidators()
        {
            base.AddValidators();

            ValidatorRules.Add(new RuleValidator<Guid>(this, value => value == Guid.Empty ? RequiredCode : null));
        }

        public override bool Equals(object? obj) => base.Equals(obj);

        public override int GetHashCode() => base.GetHashCode();

        public override string ToString() => GetValue().ToString();
    }
}
