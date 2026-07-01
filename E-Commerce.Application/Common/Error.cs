using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public sealed class Error(string code, string description, ErrorType type = ErrorType.Failure)
    {
        public string Code { get; } = code;
        public string Description { get; } = description;
        public ErrorType Type { get; } = type;

        public static Error Failure(
            string code = "General.Failure",
            string description = "A General Failure Has Occurred")
            => new(code, description, ErrorType.Failure);

        public static Error Validation(
            string code = "General.Validation",
            string description = "A Validation Error Has Occurred")
            => new(code, description, ErrorType.Validation);

        public static Error NotFound(
            string code = "General.NotFound",
            string description = "The Requested Resource Was Not Found")
            => new(code, description, ErrorType.NotFound);

        public static Error Conflict(
            string code = "General.Conflict",
            string description = "A Conflict Occurred With The Current State")
            => new(code, description, ErrorType.Conflict);

        public static Error Unauthorized(
            string code = "General.Unauthorized",
            string description = "Access Is Denied Due To Lack Of Authorization")
            => new(code, description, ErrorType.Unauthorized);

        public static Error Forbidden(
            string code = "General.Forbidden",
            string description = "The Operation Is Forbidden")
            => new(code, description, ErrorType.Forbidden);

        public static Error InvalidCredentials(
            string code = "General.InvalidCredentials",
            string description = "The Provided Credentials Are Not Valid")
            => new(code, description, ErrorType.InvalidCredentials);
    }
}