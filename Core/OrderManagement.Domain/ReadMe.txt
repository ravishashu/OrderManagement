Order is the aggregate root.

OrderItem is an entity inside the order aggregate.

Money, CustomerId, OrderId, Sku are value objects because they represent validated concepts without identity.

OrderClassification is an enum because the domain only needs a fixed set of named outcomes.

Exceptions keep domain validation errors explicit.

Rule interface + separate classes makes it easy to add new classification rules later without changing Order itself.