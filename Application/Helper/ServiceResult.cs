using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper
{
    public class ServiceResult
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }

        private ServiceResult(bool isSuccess, string message)
        {
            IsSuccess = isSuccess;
            Message = message;
        }

        public static ServiceResult Success(string message) =>
            new ServiceResult(true, message);

        public static ServiceResult Failure(string message) =>
            new ServiceResult(false, message);
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
