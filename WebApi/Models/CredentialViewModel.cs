using System;
using System.ComponentModel.DataAnnotations;

namespace DepartsCRUD.Model;

public class CredentialViewModel
{
    [Required]
    public string? ClientId { get; set; }

    [Required]
     public string? ClientSecret { get; set; }
}
