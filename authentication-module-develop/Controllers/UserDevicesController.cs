// using System;
// using System.Linq;
// using System.Security.Claims;
// using System.Threading.Tasks;
// using AuthenticationModule.Models;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
//
// namespace AuthenticationModule.Controllers
// {
//     [Authorize]
//     [ApiController]
//     [Route("api/[controller]")]
//     public class UserDevicesController : Controller
//     {
//         private readonly AppDbContext _context;
//
//         public UserDevicesController(AppDbContext context)
//         {
//             _context = context;
//         }
//
//         /// <summary>
//         /// Register a device for push notifications
//         /// </summary>
//         /// <param name="deviceRegistration"></param>
//         /// <returns></returns>
//         [HttpPost("register")]
//         public async Task<IActionResult> RegisterDevice([FromBody] DeviceRegistrationRequest deviceRegistration)
//         {
//             try
//             {
//                 // Get user ID from token
//                 var claimsIdentity = User.Identity as ClaimsIdentity;
//                 var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
//
//                 // Check if device already exists
//                 var existingDevice = await _context.UserDevices
//                     .FirstOrDefaultAsync(ud => ud.FcmToken == deviceRegistration.FcmToken);
//
//                 if (existingDevice != null)
//                 {
//                     // Update existing device
//                     existingDevice.UserId = userId;
//                     existingDevice.Platform = deviceRegistration.Platform;
//                     existingDevice.LastSeenAt = DateTime.UtcNow;
//                     _context.UserDevices.Update(existingDevice);
//                 }
//                 else
//                 {
//                     // Create new device
//                     var newDevice = new UserDevice
//                     {
//                         UserId = userId,
//                         FcmToken = deviceRegistration.FcmToken,
//                         Platform = deviceRegistration.Platform,
//                         LastSeenAt = DateTime.UtcNow
//                     };
//                     _context.UserDevices.Add(newDevice);
//                 }
//
//                 await _context.SaveChangesAsync();
//                 return Ok(new { message = "Device registered successfully" });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// Unregister a device
//         /// </summary>
//         /// <param name="fcmToken"></param>
//         /// <returns></returns>
//         [HttpDelete("unregister")]
//         public async Task<IActionResult> UnregisterDevice([FromBody] string fcmToken)
//         {
//             try
//             {
//                 var device = await _context.UserDevices
//                     .FirstOrDefaultAsync(ud => ud.FcmToken == fcmToken);
//
//                 if (device != null)
//                 {
//                     _context.UserDevices.Remove(device);
//                     await _context.SaveChangesAsync();
//                 }
//
//                 return Ok(new { message = "Device unregistered successfully" });
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }
//
//         /// <summary>
//         /// Get user's devices
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet("my-devices")]
//         public async Task<IActionResult> GetMyDevices()
//         {
//             try
//             {
//                 var claimsIdentity = User.Identity as ClaimsIdentity;
//                 var userId = int.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
//
//                 var devices = await _context.UserDevices
//                     .Where(ud => ud.UserId == userId)
//                     .Select(ud => new
//                     {
//                         ud.Id,
//                         ud.Platform,
//                         ud.LastSeenAt,
//                         ud.CreatedAt
//                     })
//                     .ToListAsync();
//
//                 return Ok(devices);
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(new { error = ex.Message });
//             }
//         }
//     }
//
//     public class DeviceRegistrationRequest
//     {
//         public string FcmToken { get; set; }
//         public string Platform { get; set; } // 'android', 'ios', 'web'
//     }
// }
