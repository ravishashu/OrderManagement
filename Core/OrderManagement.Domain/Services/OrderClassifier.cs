using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Services;

public sealed class OrderClassifier
{
    private readonly IReadOnlyCollection<IOrderClassificationRule> _rules;

    public OrderClassifier(IEnumerable<IOrderClassificationRule> rules)
    {
        _rules = rules.ToList();
    }

    public OrderClassification Classify(Order order)
    {
        var matchedRule = _rules.FirstOrDefault(r => r.IsMatch(order));

        if (matchedRule == null)
            throw new InvalidOrderException("No classification rule matched the order.");

        return matchedRule.Classification;
    }
}