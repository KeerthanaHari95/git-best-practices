using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using YourApp.Application.Services;

namespace YourApp.Api.Controllers
{
    /// <summary>
    /// API endpoints for managing customer orders.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        /// <summary>
        /// Initializes a new instance of the OrdersController class.
        /// </summary>
        /// <param name="orderService">The order service dependency.</param>
        /// <param name="logger">The logger dependency.</param>
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Retrieves an order by its unique identifier.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order to retrieve.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the order details if found.
        /// Returns 200 OK if successful, 404 Not Found if order doesn't exist,
        /// or 400 Bad Request if the order ID is invalid.
        /// </returns>
        /// <remarks>
        /// Example request:
        /// 
        ///     GET /api/orders/123
        /// 
        /// Example response:
        /// 
        ///     {
        ///       "id": 123,
        ///       "customerId": 456,
        ///       "totalAmount": 99.99,
        ///       "status": "Pending"
        ///     }
        /// </remarks>
        [HttpGet("{orderId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderAsync(
            [Range(1, int.MaxValue)] int orderId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Attempting to retrieve order with ID: {OrderId}", orderId);

                var result = await _orderService.GetOrderAsync(orderId, cancellationToken);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Order not found. OrderId: {OrderId}", orderId);
                    return NotFound(new { message = result.ErrorMessage });
                }

                _logger.LogInformation("Successfully retrieved order with ID: {OrderId}", orderId);
                return Ok(result.Data);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Request canceled for order ID: {OrderId}", orderId);
                return BadRequest(new { message = "Request was canceled" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while retrieving order with ID: {OrderId}", orderId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while processing your request" });
            }
        }

        /// <summary>
        /// Creates a new order with the provided details.
        /// </summary>
        /// <param name="createOrderRequest">The order creation request containing customer and item information.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the newly created order if successful.
        /// Returns 201 Created with the order details, or 400 Bad Request if validation fails.
        /// </returns>
        /// <remarks>
        /// This endpoint validates:
        /// - Customer exists and is active
        /// - Items are in stock
        /// - Order total is positive
        /// - Required fields are provided
        /// 
        /// Example request:
        /// 
        ///     POST /api/orders
        ///     {
        ///       "customerId": 456,
        ///       "items": [
        ///         {
        ///           "productId": 789,
        ///           "quantity": 2
        ///         }
        ///       ]
        ///     }
        /// 
        /// Example response (201 Created):
        /// 
        ///     {
        ///       "id": 123,
        ///       "customerId": 456,
        ///       "totalAmount": 99.99,
        ///       "status": "Pending"
        ///     }
        /// </remarks>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateOrderAsync(
            [FromBody] CreateOrderRequest createOrderRequest,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Creating new order for customer ID: {CustomerId}", createOrderRequest.CustomerId);

                var result = await _orderService.CreateOrderAsync(createOrderRequest, cancellationToken);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to create order. Error: {Error}", result.ErrorMessage);
                    return BadRequest(new { message = result.ErrorMessage });
                }

                _logger.LogInformation("Successfully created order with ID: {OrderId}", result.Data.Id);
                return CreatedAtAction(nameof(GetOrderAsync), new { orderId = result.Data.Id }, result.Data);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument provided for order creation");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while creating an order");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while processing your request" });
            }
        }

        /// <summary>
        /// Cancels an existing order.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order to cancel.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the cancellation.
        /// Returns 200 OK if successful, 400 Bad Request if the order cannot be canceled,
        /// or 404 Not Found if the order doesn't exist.
        /// </returns>
        /// <remarks>
        /// Orders can only be canceled within 24 hours of creation and if their status is "Pending".
        /// 
        /// Example request:
        /// 
        ///     DELETE /api/orders/123
        /// 
        /// Example response (200 OK):
        /// 
        ///     {
        ///       "message": "Order canceled successfully"
        ///     }
        /// </remarks>
        [HttpDelete("{orderId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CancelOrderAsync(
            [Range(1, int.MaxValue)] int orderId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Attempting to cancel order with ID: {OrderId}", orderId);

                var result = await _orderService.CancelOrderAsync(orderId, cancellationToken);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to cancel order. OrderId: {OrderId}, Error: {Error}", orderId, result.ErrorMessage);
                    return BadRequest(new { message = result.ErrorMessage });
                }

                _logger.LogInformation("Successfully canceled order with ID: {OrderId}", orderId);
                return Ok(new { message = "Order canceled successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while canceling order with ID: {OrderId}", orderId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while processing your request" });
            }
        }
    }

    /// <summary>
    /// Request model for creating a new order.
    /// </summary>
    public class CreateOrderRequest
    {
        /// <summary>
        /// Gets or sets the customer ID for the order.
        /// </summary>
        [Required(ErrorMessage = "Customer ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Customer ID must be greater than 0")]
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the list of items to be ordered.
        /// </summary>
        [Required(ErrorMessage = "At least one item is required")]
        [MinLength(1, ErrorMessage = "Order must contain at least one item")]
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    /// <summary>
    /// Request model for an individual order item.
    /// </summary>
    public class OrderItemRequest
    {
        /// <summary>
        /// Gets or sets the product ID for this item.
        /// </summary>
        [Required(ErrorMessage = "Product ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Product ID must be greater than 0")]
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the quantity of this item to order.
        /// </summary>
        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
        public int Quantity { get; set; }
    }
}
