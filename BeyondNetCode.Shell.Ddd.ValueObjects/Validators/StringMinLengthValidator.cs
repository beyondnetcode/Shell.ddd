using BeyondNetCode.Shell.Ddd.Rules;
using BeyondNetCode.Shell.Ddd.Rules.Impl;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Validators
{
    /// <summary>
    /// Validates that a string value object meets the minimum length requirement.
    /// </summary>
    public class StringMinLengthValidator : AbstractRuleValidator<ValueObject<string>>
    {
        private readonly int _minLength;

        public StringMinLengthValidator(ValueObject<string> subject, int minLength) : base(subject)
        {
            _minLength = minLength;
        }

        public override void AddRules(RuleContext? context)
        {
            var value = Subject.GetValue();

            if (value != null && value.Length < _minLength)
            {
                AddBrokenRule(this.GetType().Name, $"Value for property must be at least {_minLength} characters long");
            }
        }
    }

    /// <summary>
    /// Misspelled alias of <see cref="StringMinLengthValidator"/>, kept for backward compatibility.
    /// </summary>
    [Obsolete("Use StringMinLengthValidator. This alias will be removed in 2.0.0.")]
    public class StringMinLenghtValidator : StringMinLengthValidator
    {
        public StringMinLenghtValidator(ValueObject<string> subject, int minLength) : base(subject, minLength)
        {
        }
    }
}
