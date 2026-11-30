using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public IReadOnlyList<Error> Errors { get; set; }
        public Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }
        public static Result Ok() => new Result(true, Array.Empty<Error>());
        public static Result fail(Error error) => new Result(false, new[] { error });
    }
    public class Result<T> : Result
    {
        public T value { get; set; }
        public T data =>IsSuccess ? value : throw new InvalidOperationException("Cannot access data when the result is a failure.");
        public Result(T value) : base(true, Array.Empty<Error>())
        {
            this.value = value;
        }
        public Result(Error error) : base(false, new[] { error })
        {
            this.value = default!;
        }
        public Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            this.value = default!;
        }
        public static Result<T> Ok(T value) => new(value);
        public static Result<T> Fail(Error error) => new(error);
        public static Result<T> Fail(IReadOnlyList<Error> error) => new(error);
    }
        
}
