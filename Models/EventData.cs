using System;
using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models;

public class EventData
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Event name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(typeof(DateTime), "1/1/2020", "1/1/2100", ErrorMessage = "Enter a valid date.")]
    public DateTime Date { get; set; }


    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;
}
