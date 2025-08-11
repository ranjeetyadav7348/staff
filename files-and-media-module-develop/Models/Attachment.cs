using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace FilesAndMediaModule.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        [NotMapped]
        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; }
        public string Path { get; set; }
        public DateTime CreatedOn { get; set; }
        public int FileType { get; set; }
        public string FileExtension { get; set; }
        public float FileSize { get; set; }
        public int Status { get; set; }
        public int Owner { get; set; }
        public Attachment()
        {
        }
    }

    public class AttachmentFile {
        [NotMapped]
        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; }
        public int FileType { get; set; }
    }
}
