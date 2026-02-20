using System;

namespace GoodOrderSystem.Exceptions
{
    public class OrderProcessingException : Exception
    {
        public OrderProcessingException(string message) : base(message) { }
        public OrderProcessingException(string message, Exception inner) : base(message, inner) { }
    }
}