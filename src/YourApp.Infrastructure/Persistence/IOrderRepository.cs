namespace YourApp.Infrastructure.Persistence
{
    /// <summary>
    /// Repository interface for order data access operations.
    /// 
    /// This interface follows the Repository Pattern, providing an abstraction
    /// between the application layer and data access layer. This enables:
    /// - Easy testing through mocking
    /// - Flexibility to change data store implementation
    /// - Clear separation of concerns
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Retrieves an order by its unique identifier.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The order if found; otherwise null.
        /// </returns>
        Task<OrderEntity?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a new order to the repository.
        /// </summary>
        /// <param name="order">The order entity to add.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The added order with its generated ID.
        /// </returns>
        Task<OrderEntity> AddAsync(OrderEntity order, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing order.
        /// </summary>
        /// <param name="order">The order entity with updated values.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// A task representing the asynchronous operation.
        /// </returns>
        Task UpdateAsync(OrderEntity order, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all orders for a specific customer.
        /// </summary>
        /// <param name="customerId">The customer ID.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// A collection of orders for the customer.
        /// </returns>
        Task<IEnumerable<OrderEntity>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Saves all pending changes to the data store.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// The number of entities affected.
        /// </returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Database entity for Order (used by Entity Framework).
    /// 
    /// This entity is mapped to the database and includes navigation properties
    /// for relationships. It differs from the domain entity to maintain separation
    /// between persistence concerns and business logic.
    /// </summary>
    public class OrderEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the customer ID.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the order status.
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Gets or sets the total amount.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the last update timestamp.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the navigation property for order items.
        /// </summary>
        public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();
    }

    /// <summary>
    /// Database entity for OrderItem.
    /// </summary>
    public class OrderItemEntity
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the order ID (foreign key).
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Gets or sets the product ID.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the product name.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the unit price.
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Gets or sets the navigation property to the parent order.
        /// </summary>
        public OrderEntity? Order { get; set; }
    }
}
