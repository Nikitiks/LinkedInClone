using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public class OperationResult<T>
    {
        public List<string> Errors { get; set; }
        public bool IsSuccess { get; set; }
        public T Data { get; set; }
    }
}
