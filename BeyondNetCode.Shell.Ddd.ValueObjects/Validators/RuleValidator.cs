using BeyondNetCode.Shell.Ddd.Rules;
using BeyondNetCode.Shell.Ddd.Rules.Impl;

namespace BeyondNetCode.Shell.Ddd.ValueObjects.Validators
{
    /// <summary>
    /// Applies one rule to a value object and records the error code it returns, if any.
    /// </summary>
    /// <typeparam name="TValue">The type wrapped by the value object.</typeparam>
    public sealed class RuleValidator<TValue> : AbstractRuleValidator<ValueObject<TValue>>
    {
        private readonly Func<TValue, string?> _rule;

        public RuleValidator(ValueObject<TValue> subject, Func<TValue, string?> rule) : base(subject)
        {
            ArgumentNullException.ThrowIfNull(rule);
            _rule = rule;
        }

        public override void AddRules(RuleContext? context)
        {
            if (_rule(Subject.GetValue()) is { } code)
            {
                AddBrokenRule(Subject.GetType().Name, code);
            }
        }
    }
}
