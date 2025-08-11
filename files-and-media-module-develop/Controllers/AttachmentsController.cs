using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using FilesAndMediaModule.Helpers;
using FilesAndMediaModule.Models;
using FilesAndMediaModule.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System.Drawing.Drawing2D;

namespace FilesAndMediaModule.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : Controller
    {
        private IAttachmentRepository _attachmentRepository;
        private IConfiguration _config;
        private readonly IStringLocalizer<AttachmentsController> _localizer;

        public AttachmentsController(IStringLocalizer<AttachmentsController> localizer, IAttachmentRepository attachmentRepository, IConfiguration config)
        {
            _attachmentRepository = attachmentRepository;
            _config = config;
            _localizer = localizer;
        }

        /// <summary>
        /// Add method is used to upload a file and to create a record in database
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [Authorize(Roles = "FILEADD, SUPER")]
        [HttpPost("add"), DisableRequestSizeLimit]
        public IActionResult Add([FromForm] AttachmentFile files)
        {
            try
            {
                // Getting file from form submition
                var file = Request.Form.Files[0];

                // Providing path to save
                var folderName = Path.Combine("Resources", "Images");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                // Getting user id from token
                var claimsIdentity = User.Identity as ClaimsIdentity;
                var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                // Checking if file was submitted
                if (file.Length > 0)
                {
                    // Getting acutal file name
                    var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');

                    // Getting file size
                    var fileSize = file.Length;

                    // Getting file extension
                    var pathForExtension = Path.Combine(pathToSave, fileName);
                    var fileExt = Path.GetExtension(pathForExtension);

                    // Creating new name for file
                    var assignedName = $"{userId}_{DateTime.Now.Ticks}{fileExt}";
                    var assignedThumbName = $"t_{assignedName}";

                    // Generating full path for file to save
                    var fullPath = Path.Combine(pathToSave, assignedName);
                    var fullThumbPath = Path.Combine(pathToSave, assignedThumbName);
                    // Generating path to be saved in db
                    var dbPath = Path.Combine(folderName, assignedName);

                    // Creating file in Directory with given path and data
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    // Preparing record for database
                    var attachment = new Attachment();
                    attachment.FileName = fileName;
                    attachment.FileSize = (float)fileSize;
                    attachment.Status = (int) AppStatus.ACTIVE;
                    attachment.CreatedOn = DateTime.Now;
                    attachment.FileExtension = fileExt;
                    attachment.FileType = files.FileType;
                    attachment.Path = dbPath;
                    attachment.Owner = userId;

                    // Adding record in database
                    attachment = _attachmentRepository.Add(attachment);

                    // Returning record
                    return Ok(attachment);
                }
                else
                {
                    // If no file was given
                    return BadRequest(ErrorBuilder.Build(_localizer["No files were given"]));
                }
            }
            catch (Exception ex)
            {
                // If exception occurs
                return BadRequest(ErrorBuilder.Build(_localizer[$"Could not write files to the directory {ex.Message}"]));
            }
        }


        /// <summary>
        /// Splash method is used to add a file for the splash screen for app
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [Authorize(Roles = "SPLASHADD, SUPER")]
        [HttpPost("splash"), DisableRequestSizeLimit]
        public IActionResult Splash([FromForm] AttachmentFile files)
        {
            try
            {
                // Getting file from submitted form
                var file = Request.Form.Files[0];

                // Creating path to save
                var folderName = Path.Combine("Resources", "Images");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                // Getting user id from token
                var claimsIdentity = User.Identity as ClaimsIdentity;
                var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                if (file.Length > 0)
                {
                    // Getting actual file name
                    var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');

                    // Getting file size
                    var fileSize = file.Length;

                    // Getting file extension
                    var pathForExtension = Path.Combine(pathToSave, fileName);
                    var fileExt = Path.GetExtension(pathForExtension);

                    // Checking if it is a right type of file
                    if(!(fileExt == ".PNG" || fileExt == ".png" || fileExt == ".JPG" || fileExt == ".jpg" || fileExt == ".JPEG" || fileExt == ".jpeg")){
                        return BadRequest(ErrorBuilder.Build(_localizer["Only PNG or JPG image is allowed"])); 
                    }

                    // Fixed name assigned to file
                    var assignedName = $"splash{fileExt}";

                    // Generating path for file to save
                    var fullPath = Path.Combine(pathToSave, assignedName);
                    var dbPath = Path.Combine(folderName, assignedName);

                    // Saving the actual file
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    // Returning the path of file
                    return Ok(dbPath);
                }
                else
                {
                    // If no file is given
                    return BadRequest(ErrorBuilder.Build(_localizer["No files were given"]));
                }
            }
            catch (Exception ex)
            {
                // If exception occures
                return BadRequest(ErrorBuilder.Build(_localizer[$"Could not write files to the directory {ex.Message}"]));
            }
        }

        /// <summary>
        /// List method is used to filter results based on given parameters
        /// </summary>
        /// <param name="_query"></param>
        /// <returns></returns>
        [Authorize(Roles = "FILESLIST, SUPER")]
        [HttpGet("list")]
        public IActionResult List([FromQuery] QueryForList _query)
        {
            // Getting filtered results
            var attachments = _attachmentRepository.List(_query.Page, _query.PageSize, _query.SearchString, _query.SearchBy, _query.OrderBy, _query.SortOrder, _query.Status);

            // If attachments exists
            if (attachments == null){     
                return NotFound(ErrorBuilder.Build(_localizer["No results found"]));
            }
            if(attachments.Count() <= 0){
                return NotFound(ErrorBuilder.Build(_localizer["No results found"]));
            }

            // Returning records
            return Ok(attachments);
        }

        /// <summary>
        /// View method is used to return record based on given id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "FILEVIEW, SUPER")]
        [HttpGet("view/{id}")]
        public IActionResult View(int id)
        {
            // Getting a record with its id
            var attachment = _attachmentRepository.View(id);

            // Checking if record exists
            if(attachment == null){
                return NotFound(ErrorBuilder.Build(_localizer["File does not exist"]));
            }

            // Returning the record
            return Ok(attachment);
        }

        /// <summary>
        /// ViewByPath method is used to get a record with its path
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        [Authorize(Roles = "FILEPATHVIEW, SUPER")]
        [HttpGet("view_by_path/{path}")]
        public IActionResult ViewByPath(string path)
        {
            // Getting record with its path
            var attachment = _attachmentRepository.ViewByPath(path);

            // Checking if record exists
            if (attachment == null)
            {
                return NotFound(ErrorBuilder.Build(_localizer["File does not exist"]));
            }

            // Returning record
            return Ok(attachment);
        }

        /// <summary>
        /// Delete method is used to remove a record from database
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "FILEDELETE, SUPER")]
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            // Getting the removed record
            var attachment = _attachmentRepository.Delete(id);

            // Checking if it existed
            if(attachment == null){
                return NotFound(ErrorBuilder.Build(_localizer["File does not exist"]));
            }

            // Deleting frim from record
            try
            {
                // Delete a file here
            }
            catch (Exception e) {
                System.Console.WriteLine(e.Message);
            }
            // Returning the removed record
            return Ok(attachment);
        }


        [Authorize(Roles = "FILEACCOUNTING, SUPER")]
        [HttpGet("accounting")]
        public IActionResult Accounting()
        {
            var accounting = new {
                Images = _attachmentRepository.CountAttachmentWithType(".png") + _attachmentRepository.CountAttachmentWithType(".jpg") + _attachmentRepository.CountAttachmentWithType(".gif"),
                Audio = _attachmentRepository.CountAttachmentWithType(".mp3"),
                Video = _attachmentRepository.CountAttachmentWithType(".mp4") + _attachmentRepository.CountAttachmentWithType(".avi"),
                PDF = _attachmentRepository.CountAttachmentWithType(".pdf"),
                File = _attachmentRepository.CountAttachmentWithType(".txt") + _attachmentRepository.CountAttachmentWithType(".json") + _attachmentRepository.CountAttachmentWithType(".docs"),
            };

            return Ok(accounting);
        }

    }
}
