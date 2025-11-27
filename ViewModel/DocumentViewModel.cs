using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ElectronicSignature.ViewModel
{
    public class DocumentViewModel
    {
        public int DocumentId { get; set; }

        [Required]
        public string Title { get; set; }

        public DateTime UploadDate { get; set; }

        [Required]
        public IFormFile DocumentFile { get; set; }

        [Required]
        public int Uploader { get; set; }

        [Required]
        public int AssignedToUserId { get; set; }
        public string signerName { get; set; }
        public List<SelectListItem> Users { get; set; }

        public string UploaderName { get; set; }

        public bool IsSigned { get; set; }
    }
}
