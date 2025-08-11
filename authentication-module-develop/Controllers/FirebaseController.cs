// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Security.Claims;
// using System.Threading.Tasks;
// using AuthenticationModule.Models;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;

// namespace AuthenticationModule.Controllers
// {
//     [Authorize]
//     [ApiController]
//     [Route("api/[controller]")]
//     public class FirebaseController : Controller
//     {
//         private readonly IFirebaseService _firebaseService;
//         private readonly AppDbContext _context;

//         public FirebaseController(IFirebaseService firebaseService, AppDbContext context)
//         {
//             _firebaseService = firebaseService;
//             _context = context;
//         }

//         /// <summary>
//         /// Send notification to a specific user
//         /// </summary>
//         /// <param name="request"></param>
//         /// <returns></returns>
//         [HttpPost("send-to-user")]
//         [Authorize(Roles = "SUPER")]
//         public async Task<IActionResult> SendToUser([FromBody] SendNotificationRequest request)
//         {
//             try
//             {
//                 var success = await _firebaseService.SendNotificationAsync(
//                     request.UserId, 
//                     request.Title, 
//                     request.Body, 
//                     request.Data);

//                 if (success)
//                 {
//                     return Ok(new { message = "Notification sent successfully" });
//                 }
//                 else
//                 {
//                     return BadRequest(new { error = "Failed to send notification" });
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }

//         /// <summary>
//         /// Send notification to a topic
//         /// </summary>
//         /// <param name="request"></param>
//         /// <returns></returns>
//         [HttpPost("send-to-topic")]
//         [Authorize(Roles = "SUPER")]
//         public async Task<IActionResult> SendToTopic([FromBody] SendTopicNotificationRequest request)
//         {
//             try
//             {
//                 var success = await _firebaseService.SendNotificationToTopicAsync(
//                     request.Topic, 
//                     request.Title, 
//                     request.Body, 
//                     request.Data);

//                 if (success)
//                 {
//                     return Ok(new { message = "Topic notification sent successfully" });
//                 }
//                 else
//                 {
//                     return BadRequest(new { error = "Failed to send topic notification" });
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }

//         /// <summary>
//         /// Subscribe user's devices to a topic
//         /// </summary>
//         /// <param name="request"></param>
//         /// <returns></returns>
//         [HttpPost("subscribe-to-topic")]
//         public async Task<IActionResult> SubscribeToTopic([FromBody] TopicSubscriptionRequest request)
//         {
//             try
//             {
//                 var claimsIdentity = User.Identity as ClaimsIdentity;
//                 var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

//                 // Get user's devices
//                 var userDevices = await _context.UserDevices
//                     .Where(ud => ud.UserId == userId)
//                     .ToListAsync();

//                 if (!userDevices.Any())
//                 {
//                     return BadRequest(new { error = "No devices found for user" });
//                 }

//                 var tasks = userDevices.Select(device => 
//                     _firebaseService.SubscribeToTopicAsync(device.FcmToken, request.Topic));
                
//                 var results = await Task.WhenAll(tasks);
//                 var successCount = results.Count(r => r);

//                 return Ok(new { 
//                     message = $"Subscribed {successCount} out of {userDevices.Count} devices to topic '{request.Topic}'" 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }

//         /// <summary>
//         /// Unsubscribe user's devices from a topic
//         /// </summary>
//         /// <param name="request"></param>
//         /// <returns></returns>
//         [HttpPost("unsubscribe-from-topic")]
//         public async Task<IActionResult> UnsubscribeFromTopic([FromBody] TopicSubscriptionRequest request)
//         {
//             try
//             {
//                 var claimsIdentity = User.Identity as ClaimsIdentity;
//                 var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

//                 // Get user's devices
//                 var userDevices = await _context.UserDevices
//                     .Where(ud => ud.UserId == userId)
//                     .ToListAsync();

//                 if (!userDevices.Any())
//                 {
//                     return BadRequest(new { error = "No devices found for user" });
//                 }

//                 var tasks = userDevices.Select(device => 
//                     _firebaseService.UnsubscribeFromTopicAsync(device.FcmToken, request.Topic));
                
//                 var results = await Task.WhenAll(tasks);
//                 var successCount = results.Count(r => r);

//                 return Ok(new { 
//                     message = $"Unsubscribed {successCount} out of {userDevices.Count} devices from topic '{request.Topic}'" 
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }

//         /// <summary>
//         /// Get user's notification statistics
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet("stats")]
//         public async Task<IActionResult> GetNotificationStats()
//         {
//             try
//             {
//                 var claimsIdentity = User.Identity as ClaimsIdentity;
//                 var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

//                 var deviceCount = await _context.UserDevices
//                     .Where(ud => ud.UserId == userId)
//                     .CountAsync();

//                 var platformStats = await _context.UserDevices
//                     .Where(ud => ud.UserId == userId)
//                     .GroupBy(ud => ud.Platform)
//                     .Select(g => new { Platform = g.Key, Count = g.Count() })
//                     .ToListAsync();

//                 return Ok(new
//                 {
//                     totalDevices = deviceCount,
//                     platformStats = platformStats
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }
//     }

//     public class SendNotificationRequest
//     {
//         public int UserId { get; set; }
//         public string Title { get; set; }
//         public string Body { get; set; }
//         public Dictionary<string, string> Data { get; set; }
//     }

//     public class SendTopicNotificationRequest
//     {
//         public string Topic { get; set; }
//         public string Title { get; set; }
//         public string Body { get; set; }
//         public Dictionary<string, string> Data { get; set; }
//     }

//     public class TopicSubscriptionRequest
//     {
//         public string Topic { get; set; }
//     }
// }
