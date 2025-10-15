namespace FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;

public interface IValute
{
    public string? Id { get; set; }
    
    public string? NumCode { get; set; }

    public string? CharCode { get; set; }

    public int Nominal { get; set; }

    public string? Name { get; set; }

    public string? Value { get; set; }

    public string? VunitRate { get; set; }
}