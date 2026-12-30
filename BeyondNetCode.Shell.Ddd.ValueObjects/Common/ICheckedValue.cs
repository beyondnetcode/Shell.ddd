namespace BeyondNetCode.Shell.Ddd.ValueObjects.Common
{
    /// <summary>
    /// A value object that reports which of its rules are broken, as stable error codes.
    /// </summary>
    public interface ICheckedValue
    {
        /// <summary>
        /// Gets the codes of the broken rules; empty when the value is valid.
        /// </summary>
        IReadOnlyList<string> Problems { get; }
    }

    /// <summary>
    /// Helpers to gather the broken rules of several value objects.
    /// </summary>
    public static class CheckedValueExtensions
    {
        /// <summary>
        /// Adds the codes of the broken rules to <paramref name="errors"/> and returns the same value object.
        /// </summary>
        public static T CollectInto<T>(this T value, ICollection<string> errors) where T : ICheckedValue
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentNullException.ThrowIfNull(errors);

            foreach (var problem in value.Problems)
            {
                errors.Add(problem);
            }

            return value;
        }
    }
}
