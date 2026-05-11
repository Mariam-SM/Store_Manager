using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.Common.Results
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        public T? Value { get; }
        public int StatusCode { get; }

        private Result(bool isSuccess, T? value, string message, int statusCode)
        {
            IsSuccess = isSuccess;
            Value = value;
            Message = message;
            StatusCode = statusCode;
        }

        public static Result<T> Success(T value, string message = "")
            => new(true, value, message, 200);

        public static Result<T> Failure(string message , int statusCode)
            => new(false, default, message, statusCode);
    }
}
