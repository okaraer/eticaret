using ECommerce.Application.Abstractions.CurrentUser;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Features.Orders.Commands.Create;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace ECommerce.UnitTests.Features.Orders;

public sealed class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldThrow_WhenStockIsInsufficient()
    {
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var products = new List<Product>
        {
            new()
            {
                Id = productId,
                Name = "Laptop",
                Price = 1000,
                StockQuantity = 1,
                CategoryId = categoryId
            }
        };

        var productRepository = new Mock<IRepository<Product>>();
        productRepository.Setup(x => x.Query()).Returns(products.AsQueryable());

        var orderRepository = new Mock<IRepository<Order>>();

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(x => x.Repository<Product>()).Returns(productRepository.Object);
        unitOfWork.Setup(x => x.Repository<Order>()).Returns(orderRepository.Object);

        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.SetupGet(x => x.UserId).Returns(customerId.ToString());

        var handler = new CreateOrderCommandHandler(unitOfWork.Object, currentUserService.Object);
        var command = new CreateOrderCommand(new List<CreateOrderItemDto>
        {
            new(productId, 2)
        });

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldSetOrderCustomerId_FromCurrentUser()
    {
        var productId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var products = new List<Product>
        {
            new()
            {
                Id = productId,
                Name = "Keyboard",
                Price = 500,
                StockQuantity = 10,
                CategoryId = categoryId
            }
        };

        var productRepository = new Mock<IRepository<Product>>();
        productRepository.Setup(x => x.Query()).Returns(products.AsQueryable());

        Order? savedOrder = null;
        var orderRepository = new Mock<IRepository<Order>>();
        orderRepository
            .Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => savedOrder = order)
            .Returns(Task.CompletedTask);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(x => x.Repository<Product>()).Returns(productRepository.Object);
        unitOfWork.Setup(x => x.Repository<Order>()).Returns(orderRepository.Object);
        unitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.SetupGet(x => x.UserId).Returns(customerId.ToString());

        var handler = new CreateOrderCommandHandler(unitOfWork.Object, currentUserService.Object);
        var command = new CreateOrderCommand(new List<CreateOrderItemDto>
        {
            new(productId, 2)
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.CustomerId.Should().Be(customerId);
        savedOrder.Should().NotBeNull();
        savedOrder!.CustomerId.Should().Be(customerId);
    }
}
