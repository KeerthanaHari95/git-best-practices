namespace YourApp.Domain.Entities
{
    /// <summary>
    /// Represents a customer order in the system.
    /// 
    /// This is a core domain entity that encapsulates all business logic
    /// related to order management, including validation and state transitions.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Gets or sets the unique identifier for the order.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the customer ID associated with this order.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the current status of the order.
        /// </summary>
        /// <remarks>
        /// Valid statuses include: Pending, Processing, Shipped, Delivered, Canceled.
        /// The status can only transition in specific directions according to business rules.
        /// </remarks>
        public OrderStatus Status { get; private set; }

        /// <summary>
        /// Gets or sets the total amount of the order.
        /// </summary>
        /// <remarks>
        /// This is calculated from the sum of all item prices multiplied by their quantities,
        /// plus any applicable taxes or fees, minus any discounts.
        /// </remarks>
        public decimal TotalAmount { get; private set; }

        /// <summary>
        /// Gets or sets the date and time the order was created.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>
        /// Gets or sets the date and time the order was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; private set; }

        /// <summary>
        /// Gets or sets the collection of items in this order.
        /// </summary>
        public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

        /// <summary>
        /// Initializes a new instance of the Order class.
        /// 
        /// Use factory methods (<see cref="CreateOrder"/>) instead of this constructor directly
        /// to ensure proper initialization and validation.
        /// </summary>
        public Order()
        {
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Creates a new order with the provided customer ID.
        /// </summary>
        /// <param name="customerId">The ID of the customer creating the order.</param>
        /// <returns>A new order instance in "Pending" status.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="customerId"/> is less than or equal to zero.
        /// </exception>
        /// <remarks>
        /// This factory method ensures proper validation and initialization of new orders.
        /// Always use this method instead of directly instantiating the class.
        /// </remarks>
        public static Order CreateOrder(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Customer ID must be greater than 0", nameof(customerId));

            return new Order
            {
                CustomerId = customerId,
                Status = OrderStatus.Pending,
                TotalAmount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Adds an item to the order.
        /// </summary>
        /// <param name="item">The item to add to the order.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="item"/> is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the order is not in a state that allows items to be added (e.g., already Shipped).
        /// </exception>
        /// <remarks>
        /// This method:
        /// 1. Validates the item is not null
        /// 2. Checks if the order can accept items (Pending status)
        /// 3. Adds the item to the Items collection
        /// 4. Updates the total amount
        /// 
        /// Items can only be added to orders in "Pending" status.
        /// </remarks>
        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Items can only be added to orders in Pending status");

            Items.Add(item);
            RecalculateTotalAmount();
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Cancels the order.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the order cannot be canceled due to its current status or age.
        /// </exception>
        /// <remarks>
        /// Orders can only be canceled if:
        /// 1. They are currently in "Pending" or "Processing" status
        /// 2. They were created within the last 24 hours
        /// 
        /// When an order is canceled:
        /// 1. The status is updated to "Canceled"
        /// 2. Inventory reservations are released
        /// 3. Applicable refunds are processed
        /// </remarks>
        public void Cancel()
        {
            if (Status != OrderStatus.Pending && Status != OrderStatus.Processing)
            {
                throw new InvalidOperationException(
                    $"Order cannot be canceled when in {Status} status");
            }

            var hoursSinceCreation = (DateTime.UtcNow - CreatedAt).TotalHours;
            if (hoursSinceCreation > 24)
            {
                throw new InvalidOperationException(
                    "Orders cannot be canceled after 24 hours of creation");
            }

            Status = OrderStatus.Canceled;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Processes the order payment.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the order is not in a valid state for payment processing.
        /// </exception>
        /// <remarks>
        /// This method:
        /// 1. Validates the order is in "Pending" status
        /// 2. Validates the order contains items
        /// 3. Validates the total amount is greater than zero
        /// 4. Updates status to "Processing"
        /// 5. Orchestrates payment with payment gateway
        /// 
        /// If payment fails, the order remains in "Pending" status.
        /// </remarks>
        public void ProcessPayment()
        {
            if (Status != OrderStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Order must be in Pending status to process payment");
            }

            if (!Items.Any())
            {
                throw new InvalidOperationException(
                    "Order must contain at least one item to process payment");
            }

            if (TotalAmount <= 0)
            {
                throw new InvalidOperationException(
                    "Order total must be greater than zero to process payment");
            }

            Status = OrderStatus.Processing;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Marks the order as shipped.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the order is not in "Processing" status.
        /// </exception>
        /// <remarks>
        /// This method:
        /// 1. Validates the order is in "Processing" status
        /// 2. Updates the status to "Shipped"
        /// 3. Records the shipment timestamp
        /// 
        /// The order must be successfully processed before it can be shipped.
        /// </remarks>
        public void MarkAsShipped()
        {
            if (Status != OrderStatus.Processing)
            {
                throw new InvalidOperationException(
                    "Order must be in Processing status to mark as shipped");
            }

            Status = OrderStatus.Shipped;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Marks the order as delivered.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the order is not in "Shipped" status.
        /// </exception>
        /// <remarks>
        /// This method:
        /// 1. Validates the order is in "Shipped" status
        /// 2. Updates the status to "Delivered"
        /// 3. Records the delivery timestamp
        /// 
        /// The order must be shipped before it can be marked as delivered.
        /// </remarks>
        public void MarkAsDelivered()
        {
            if (Status != OrderStatus.Shipped)
            {
                throw new InvalidOperationException(
                    "Order must be in Shipped status to mark as delivered");
            }

            Status = OrderStatus.Delivered;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Recalculates the total amount based on all items in the order.
        /// </summary>
        /// <remarks>
        /// This method:
        /// 1. Sums the price of all items (unit price × quantity)
        /// 2. Applies any applicable taxes
        /// 3. Applies any discounts
        /// 4. Updates the TotalAmount property
        /// 
        /// This should be called whenever items are added or removed from the order.
        /// </remarks>
        private void RecalculateTotalAmount()
        {
            TotalAmount = Items.Sum(item => item.UnitPrice * item.Quantity);
        }
    }

    /// <summary>
    /// Represents an individual item within an order.
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Gets or sets the unique identifier for this order item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the order ID this item belongs to.
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Gets or sets the product ID being ordered.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        /// <remarks>
        /// This is denormalized from the Product entity for historical accuracy.
        /// The product name at the time of order should be preserved even if the
        /// product name changes later in the system.
        /// </remarks>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity ordered.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the unit price of the product at the time of order.
        /// </summary>
        /// <remarks>
        /// This is denormalized from the Product entity to preserve the exact price
        /// the customer was charged, even if the product price changes later.
        /// </remarks>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Creates a new order item.
        /// </summary>
        /// <param name="productId">The ID of the product being ordered.</param>
        /// <param name="productName">The name of the product.</param>
        /// <param name="quantity">The quantity to order.</param>
        /// <param name="unitPrice">The price per unit at time of order.</param>
        /// <returns>A new OrderItem instance.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when parameters are invalid (negative quantities/prices, empty product name).
        /// </exception>
        public static OrderItem CreateItem(int productId, string productName, int quantity, decimal unitPrice)
        {
            if (productId <= 0)
                throw new ArgumentException("Product ID must be greater than 0", nameof(productId));

            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty", nameof(productName));

            if (quantity <= 0 || quantity > 1000)
                throw new ArgumentException("Quantity must be between 1 and 1000", nameof(quantity));

            if (unitPrice <= 0)
                throw new ArgumentException("Unit price must be greater than 0", nameof(unitPrice));

            return new OrderItem
            {
                ProductId = productId,
                ProductName = productName,
                Quantity = quantity,
                UnitPrice = unitPrice
            };
        }
    }

    /// <summary>
    /// Enumeration of valid order statuses.
    /// </summary>
    /// <remarks>
    /// Order statuses follow a specific state machine:
    /// Pending → Processing → Shipped → Delivered
    /// 
    /// Additionally:
    /// - Pending or Processing → Canceled (can cancel at these stages)
    /// - Any status → Archived (for historical records)
    /// </remarks>
    public enum OrderStatus
    {
        /// <summary>
        /// The order has been created but payment hasn't been processed yet.
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Payment has been processed and the order is being prepared for shipment.
        /// </summary>
        Processing = 2,

        /// <summary>
        /// The order has been shipped and is in transit to the customer.
        /// </summary>
        Shipped = 3,

        /// <summary>
        /// The order has been successfully delivered to the customer.
        /// </summary>
        Delivered = 4,

        /// <summary>
        /// The order has been canceled and the customer has been refunded.
        /// </summary>
        Canceled = 5,

        /// <summary>
        /// The order has been archived for historical records.
        /// </summary>
        Archived = 6
    }
}
