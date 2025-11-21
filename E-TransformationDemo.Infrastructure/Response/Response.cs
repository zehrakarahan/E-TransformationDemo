using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Infrastructure.Response
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T Data { get; }
        public string Message { get; }
        public string StatusCode { get; }
        public string Status { get; }
        public Result(bool isSuccess, T data, string message, string statusCode, string status)
        {
            IsSuccess = isSuccess;
            Data = data;
            Message = message;
            StatusCode = statusCode;
            Status = status;
        }
    }
    public class Result
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        public int StatusCode { get; }

        protected Result(bool isSuccess, string message, int statusCode)
        {
            IsSuccess = isSuccess;
            Message = message;
            StatusCode = statusCode;
        }

        public static Result Success(string message = "Success") => new Result(true, message, 200);
        public static Result Failure(string message, int statusCode = 400) => new Result(false, message, statusCode);
    }

}
