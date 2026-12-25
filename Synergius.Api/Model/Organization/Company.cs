

using System.ComponentModel.DataAnnotations;
using Synergius.Api.Models;

namespace Synergius.Api.Model.Organization;


public class Company : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [MaxLength(200)]
    public string LegalName { get; set;}


    [Required]
    public string RegistrationNo {get; set;}

    [Required]
    public string BaseCurrency {get; set;}

    [Required]
    public string TimeZone {get; set;}

}