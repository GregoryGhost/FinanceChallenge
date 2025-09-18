namespace FinanceChallenge.API.Finance.Domain.Currency;

using System.ComponentModel.DataAnnotations;

public class Currency
{
    [Key]
    public long Id { get; set; }

    [Required] 
    public Ulid ExternalId { get; set; } = Ulid.NewUlid();

    [Required] 
    public string ProviderId { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    [Required]
    public decimal Rate { get; set; }
}