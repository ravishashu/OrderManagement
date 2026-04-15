using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message)
        {
        }
    }
    public sealed class InvalidOrderException : DomainException
    {
        public InvalidOrderException(string message) : base(message)
        {
        }
    }

    public sealed class InvalidOrderItemException : DomainException
    {
        public InvalidOrderItemException(string message) : base(message)
        {
        }
    }
    public sealed class OrderNotFoundException : DomainException
    {
        public OrderNotFoundException(string orderId)
            : base($"Order with id '{orderId}' was not found.")
        {
        }
    }
}
