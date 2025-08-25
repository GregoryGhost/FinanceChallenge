namespace FinanceChallenge.API.Finance.Shared.Models;

using System.ComponentModel.DataAnnotations;

public class Currency
{
    [Key]
    public long Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    [Required]
    public decimal Rate { get; set; }
}