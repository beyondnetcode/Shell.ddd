using BeyondNetCode.Shell.Ddd.Rules;
using BeyondNetCode.Shell.Ddd.Rules.Impl;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Validators
{
    public class StringRangeLengthValidator : AbstractRuleValidator<ValueObject<string>>
    {
        private readonly int _minLength;
        private readonly int _maxLength;

        public StringRangeLengthValidator(ValueObject<string> subject, int minLength, int maxLength) : base(subject)
        {
            _minLength = minLength;
            _maxLength = maxLength;
        }
        public override void AddRules(RuleContext? context)
        {
            var value = Subject.GetValue();

            if (value != null)
            {
                if (value.Length < _minLength)
                {
                    AddBrokenRule(this.GetType().Name, $"Value for property must be at least {_minLength} characters long");
                }
                if (value.Length > _maxLength)
                {
                    AddBrokenRule(this.GetType().Name, $"Value for property exceeds maximum length of {_maxLength} characters");
                }
            }
        }
    }

    /// <summary>
    /// Misspelled alias of <see cref="StringRangeLengthValidator"/>, kept for backward compatibility.
    /// </summary>
    [Obsolete("Use StringRangeLengthValidator. This alias will be removed in 2.0.0.")]
    public class StringRangeLenghtValidator : StringRangeLengthValidator
    {
        public StringRangeLenghtValidator(ValueObject<string> subject, int minLength, int maxLength) : base(subject, minLength, maxLength)
        {
        }
    }
}
