using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.Common
{
    public  record Error(string Code, string Message, ErrorType ErrorType)
    {
        public static Error Failure(string code="Failure",string message="Failure Occurred",ErrorType errorType = ErrorType.Failure)
        {
            return new Error(code, message, errorType);
        }
        public static Error NotFound(string code="NotFound.Failture", string message="Resource is not found",ErrorType errorType=ErrorType.NotFound)
        {
            return new Error(code, message,ErrorType.NotFound);
        }
        public static Error Validataion(string code="Validation.Failture", string message="Validation failed")
        {
            return new Error(code, message,ErrorType.ValidationError);
        }
        public static Error Unauthorized(string code="Unauthorized User",string message="Unauthorized access")
        {
            return new Error(code, message, ErrorType.Unauthorized);
        }
        public static Error Forbidden(string code = "Forbidden", string message = "Access forbidden")
        {
            return new Error(code, message, ErrorType.Forbidden);
        }
        public static Error Conflict(string code = "Conflict", string message = "Conflict occurred")
        {
            return new Error(code, message, ErrorType.Conflict);
        }
    }


    public enum ErrorType
    {
        Failure,
        NotFound,
        ValidationError,
        Unauthorized,
        Forbidden,
        Conflict,
        InternalServerError
    }
}
