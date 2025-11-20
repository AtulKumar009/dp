using HIT.BLL.Interfaces.SubscriptionService;
using HIT.Common.DTOs.Subscription.SubscriptionDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Subscription.SubscriptionService
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionServiceController : ControllerBase
    {
        private readonly IUserSubscriptionService _userSubscriptionService;
        private readonly IOwnerSubscriptionService _ownerSubscriptionService;
        private readonly ILogger<SubscriptionServiceController> _logger;

        public SubscriptionServiceController(
            IUserSubscriptionService userSubscriptionService,
            IOwnerSubscriptionService ownerSubscriptionService,
            ILogger<SubscriptionServiceController> logger)
        {
            _userSubscriptionService = userSubscriptionService;
            _ownerSubscriptionService = ownerSubscriptionService;
            _logger = logger;
        }

        // 🟢 Create a new subscription (User)
        [AllowAnonymous]
        [HttpPost("create")]
        public async Task<IActionResult> CreateSubscription([FromBody] SubscriptionRequest request)
        {
            if (request == null)
                return BadRequest(new { message = "Invalid request data." });

            try
            {
                var result = await _userSubscriptionService.CreateSubscriptionAsync(request);
                return StatusCode((int)HttpStatusCode.Created, new
                {
                    message = "Subscription created successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating subscription for plan ID {PlanId}.", request.PlanId);
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "Failed to create subscription.",
                    error = ex.Message
                });
            }
        }

        // 🟡 Get subscription by ID
        [HttpGet("{subscriptionId:int}")]
        public async Task<IActionResult> GetSubscriptionById(int subscriptionId)
        {
            try
            {
                var result = await _userSubscriptionService.GetSubscriptionByIdAsync(subscriptionId);
                if (result == null)
                    return NotFound(new { message = $"Subscription ID {subscriptionId} not found." });

                return Ok(new
                {
                    message = "Subscription fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subscription ID {SubscriptionId}.", subscriptionId);
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "Failed to fetch subscription.",
                    error = ex.Message
                });
            }
        }

        // 🔵 Update existing subscription
        [HttpPut("update/{subscriptionId:int}")]
        public async Task<IActionResult> UpdateSubscription(int subscriptionId, [FromBody] SubscriptionRequest request)
        {
            if (request == null)
                return BadRequest(new { message = "Invalid request data." });

            try
            {
                var updated = await _userSubscriptionService.UpdateSubscriptionAsync(subscriptionId, request);
                return Ok(new
                {
                    message = "Subscription updated successfully.",
                    data = updated
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating subscription ID {SubscriptionId}.", subscriptionId);
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "Failed to update subscription.",
                    error = ex.Message
                });
            }
        }

        // 🟣 Get all subscriptions for a specific user (Owner)
        [HttpGet("owner/{userId:int}")]
        public async Task<IActionResult> GetSubscriptionsByUserId(int userId)
        {
            try
            {
                var subscriptions = await _ownerSubscriptionService.GetSubscriptionsByUserIdAsync(userId);
                if (subscriptions == null || subscriptions.Count == 0)
                    return NotFound(new { message = $"No subscriptions found for User ID {userId}." });

                return Ok(new
                {
                    message = "Subscriptions fetched successfully.",
                    count = subscriptions.Count,
                    data = subscriptions
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subscriptions for User ID {UserId}.", userId);
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "Failed to fetch user subscriptions.",
                    error = ex.Message
                });
            }
        }

        // ⚫ Get all subscriptions in system (Owner)
        [HttpGet("owner/all")]
        public async Task<IActionResult> GetAllSubscriptions()
        {
            try
            {
                var subscriptions = await _ownerSubscriptionService.GetAllSubscriptionsAsync();
                if (subscriptions == null || subscriptions.Count == 0)
                    return NotFound(new { message = "No subscriptions found." });

                return Ok(new
                {
                    message = "All subscriptions fetched successfully.",
                    count = subscriptions.Count,
                    data = subscriptions
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all subscriptions.");
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "Failed to fetch all subscriptions.",
                    error = ex.Message
                });
            }
        }
    }
}
