using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.Services;

public interface IOrderClassificationRule
{
    bool IsMatch(Order order);
    OrderClassification Classification { get; }
}