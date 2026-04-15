using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Orders.Commands.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(string OrderId) : IRequest<OrderDto>;