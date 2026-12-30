namespace BeyondNetCode.Shell.Ddd.Rules.PropertyChange
{
    public sealed class NotifyPropertyChangedContextArgs
    {
        /// <summary>
        /// Gets or sets a value that marks the callback as handled.
        /// </summary>
        public bool Handled { get; set; }
        /// <summary>
        /// Gets the previous value of the changed property.
        /// </summary>
        public object PreviousValue { get; }

        /// <summary>
        /// Misspelled alias of <see cref="PreviousValue"/>, kept for backward compatibility.
        /// </summary>
        [Obsolete("Use PreviousValue. This alias will be removed in 2.0.0.")]
        public object PreviusValue => PreviousValue;
        /// <summary>
        /// Gets the current value of the changed property.
        /// </summary>
        public object NewValue { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="NotifyPropertyChangedContextArgs"/> class.
        /// </summary>
        /// <param name="previousValue">Previous value of the changed property.</param>
        /// <param name="newValue">Current value of the changed property.</param>
        public NotifyPropertyChangedContextArgs(object previousValue, object newValue)
        {
            Handled = false;
            PreviousValue = previousValue;
            NewValue = newValue;
        }
    }
}
