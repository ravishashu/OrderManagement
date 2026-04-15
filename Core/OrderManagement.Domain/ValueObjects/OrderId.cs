using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.ValueObjects
{
    public sealed record OrderId(string Value)
    {
        public override string ToString() => Value;
    }
}
