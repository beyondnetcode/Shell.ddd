using BeyondNetCode.Shell.Ddd.Rules;
using BeyondNetCode.Shell.Ddd.Rules.Impl;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Validators
{
    public  class StringMaxLengthValidator : AbstractRuleValidator<ValueObject<string>>
    {
        private readonly int _maxLength;
        
        public StringMaxLengthValidator(ValueObject<string> subject, int maxLength) : base(subject)
        {
            _maxLength = maxLength;
        }

        public override void AddRules(RuleContext? context)
        {
            var value = Subject.GetValue();

            if (value != null && value.Length > _maxLength)
            {
                AddBrokenRule(this.GetType().Name, $"Value for property exceeds maximum length of {_maxLength} characters");
            }
        }
    }

    /// <summary>
    /// Misspelled alias of <see cref="StringMaxLengthValidator"/>, kept for backward compatibility.
    /// </summary>
    [Obsolete("Use StringMaxLengthValidator. This alias will be removed in 2.0.0.")]
    public class StringMaxLenghtValidator : StringMaxLengthValidator
    {
        public StringMaxLenghtValidator(ValueObject<string> subject, int maxLength) : base(subject, maxLength)
        {
        }
    }
}
