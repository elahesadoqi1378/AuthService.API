using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Miko.Domain.Core._common.Entities
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static Result<T> Success(string message, T? data = default) =>
            new() { IsSuccess = true, Message = message, Data = data };

        public static Result<T> Failure(string error, T? data = default) =>
            new() { IsSuccess = false,Message = error, Data = data};
    }
}
