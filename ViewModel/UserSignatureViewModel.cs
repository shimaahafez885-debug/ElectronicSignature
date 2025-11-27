using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ElectronicSignature.ViewModels
{
    public class UserSignatureViewModel
    {
        public int SignatureId { get; set; }

        [Required]
        public int UserId { get; set; }
        public string UserName { get; set; }  // To display the user name in the form

        [Required]
        public string SignatureImage { get; set; }

        [Required]
        public DateTime SignedDate { get; set; }

        // Optionally, if you want to display the associated document details
        public int? DocumentId { get; set; }
        public string DocumentTitle { get; set; }  // To display the document title if associated

        // List of users for the dropdown
        public IEnumerable<SelectListItem> Users { get; set; }
    }
}
