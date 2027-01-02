using System;

namespace Alternet.UI
{
    /// <summary>
    /// Represents the result of an operation,
    /// indicating whether it was successful or failed, along with an optional error message.
    /// </summary>
    public readonly struct OperationResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OperationResult"/> struct
        /// with the specified success status and optional error message.
        /// </summary>
        /// <param name="success">Indicates whether the operation was successful.</param>
        /// <param name="error">The error message if the operation failed.</param>
        public OperationResult(bool success, string? error = null)
        {
            IsSuccess = success;
            ErrorMessage = error;
        }

        /// <summary>
        /// Gets a value indicating whether the operation was successful.
        /// </summary>
        public readonly bool IsSuccess { get; }

        /// <summary>
        /// Gets the error message associated with the operation result, if any.
        /// </summary>
        public readonly string? ErrorMessage { get; }

        /// <summary>
        /// Gets a value indicating whether the operation failed.
        /// </summary>
        public readonly bool IsFailure
        {
            get { return !IsSuccess; }
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="OperationResult"/> to <see cref="bool"/>.
        /// </summary>
        /// <param name="result">The <see cref="OperationResult"/> to convert.</param>
        public static implicit operator bool(OperationResult result) => result.IsSuccess;

        /// <summary>
        /// Defines an implicit conversion from <see cref="bool"/> to <see cref="OperationResult"/>.
        /// </summary>
        /// <param name="success">The boolean value to convert.</param>
        public static implicit operator OperationResult(bool success) => new (success);

        /// <summary>
        /// Creates a new <see cref="OperationResult"/> representing a failure with the specified error message.
        /// </summary>
        /// <param name="message">The error message for the failure.</param>
        /// <returns>A new <see cref="OperationResult"/> representing a failure.</returns>
        public static OperationResult Fail(string? message = null)
        {
            return new OperationResult(false, message);
        }

        /// <summary>
        /// Creates a new <see cref="OperationResult"/> representing a successful operation.
        /// </summary>
        /// <returns>A new <see cref="OperationResult"/> representing a successful operation.</returns>
        public static OperationResult Ok()
        {
            return new OperationResult(true);
        }

        /// <summary>
        /// Combines multiple <see cref="OperationResult"/> instances into a single result.
        /// </summary>
        /// <param name="results">The operation results to combine.</param>
        /// <returns>A single <see cref="OperationResult"/> representing the combined result.</returns>
        public static OperationResult Combine(params OperationResult[] results)
        {
            foreach (var result in results)
            {
                if (result.IsFailure)
                    return result;
            }

            return Ok();
        }

        /// <summary>
        /// Executes the specified function if the current operation result is successful,
        /// returning a new <see cref="OperationResult"/>.
        /// </summary>
        /// <param name="func">The function to execute if the current operation result is successful.</param>
        /// <returns>A new <see cref="OperationResult"/> representing
        /// the result of the function execution.</returns>
        public OperationResult OnSuccess(Func<OperationResult> func)
        {
            if (this.IsFailure)
                return this;

            return func();
        }

        /// <summary>
        /// Executes the specified action if the current operation result is successful,
        /// returning a new <see cref="OperationResult"/>.
        /// </summary>
        /// <param name="action">The action to execute if the current operation result is successful.</param>
        /// <returns>A new <see cref="OperationResult"/> representing the result of the action execution.</returns>
        public OperationResult OnSuccess(Action action)
        {
            if (this.IsFailure)
                return this;

            action();

            return OperationResult.Ok();
        }

        /// <summary>
        /// Executes the specified action if the current operation result is a failure,
        /// returning a new <see cref="OperationResult"/>.
        /// </summary>
        /// <param name="action">The action to execute if the current operation result is a failure.</param>
        /// <returns>A new <see cref="OperationResult"/> representing the result of the action execution.</returns>
        public OperationResult OnFailure(Action action)
        {
            if (IsFailure)
            {
                action();
            }

            return this;
        }

        /// <summary>
        /// Executes the specified action if the current operation result is a failure,
        /// returning a new <see cref="OperationResult"/>.
        /// </summary>
        /// <param name="action">The action to execute if the current operation result is a failure.</param>
        /// <returns>A new <see cref="OperationResult"/> representing the result of the action execution.</returns>
        public OperationResult OnFailure(Action<OperationResult> action)
        {
            if (IsFailure)
            {
                action(this);
            }

            return this;
        }

        /// <summary>
        /// Executes the specified action regardless of the current operation result's success or failure,
        /// returning a new <see cref="OperationResult"/>.
        /// </summary>
        /// <param name="action">The action to execute regardless
        /// of the current operation result's success or failure.</param>
        /// <returns>A new <see cref="OperationResult"/> representing the result of the action execution.</returns>
        public OperationResult OnBoth(Action<OperationResult> action)
        {
            action(this);

            return this;
        }

        /// <inheritdoc/>
        public override readonly string ToString()
        {
            if (IsSuccess)
                return $"Success";
            return $"Failure. Error: {ErrorMessage}";
        }
    } 
}