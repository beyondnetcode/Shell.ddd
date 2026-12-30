using System.Diagnostics.CodeAnalysis;
using BeyondNetCode.Shell.Ddd.ValueObjects.Validators;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// Base for text value objects with one shape rule. Derived types expose <c>Create</c> (business input: normalizes, never
    /// throws, a failure stays in the broken rules) and <c>Load</c> (rehydration). It reads as <see cref="string"/>; going from
    /// a string to a value object is always explicit.
    /// </summary>
    public abstract class RuledStringValueObject : StringValueObject, ICheckedValue
    {
        protected RuledStringValueObject(string value) : base(value)
        {
        }

        public IReadOnlyList<string> Problems => BrokenRules.GetBrokenRules().Select(r => r.Message).ToList();

        [return: NotNullIfNotNull(nameof(value))]
        public static implicit operator string?(RuledStringValueObject? value) => value?.GetValue();

        public static bool operator ==(RuledStringValueObject? left, RuledStringValueObject? right) => Equals(left, right);

        public static bool operator !=(RuledStringValueObject? left, RuledStringValueObject? right) => !Equals(left, right);

        public override void AddValidators()
        {
            base.AddValidators();

            ValidatorRules.Add(new RuleValidator<string>(this, Check));
        }

        public override bool Equals(object? obj) => base.Equals(obj);

        public override int GetHashCode() => base.GetHashCode();

        public override string ToString() => GetValue();

        /// <summary>
        /// Returns the code of the broken rule, or <c>null</c> when the value is valid. It runs during construction: it must not
        /// read instance fields of the derived type.
        /// </summary>
        protected abstract string? Check(string value);
    }
}
