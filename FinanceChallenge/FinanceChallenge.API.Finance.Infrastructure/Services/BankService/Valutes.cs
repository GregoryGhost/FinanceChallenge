namespace FinanceChallenge.API.Finance.Infrastructure.Services.BankService;

using System.Xml.Serialization;

using FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;

[XmlInclude(typeof(Valute))]
[XmlRoot("ValCurs")]
public class ValCurs: IValCurs
{
    [XmlIgnore]
    public IValute[] Valutes { get; set; } = [];

    [XmlElement("Valute")]
    public Valute[] ValuteElements
    {
        get => Valutes?.OfType<Valute>().ToArray() ?? [];
        set => Valutes = value;
    }
}

public class Valute: IValute
{
    [XmlAttribute("ID")]
    public string? Id { get; set; }
    
    [XmlElement("NumCode")]
    public string? NumCode { get; set; }

    [XmlElement("CharCode")]
    public string? CharCode { get; set; }

    [XmlElement("Nominal")]
    public int Nominal { get; set; }

    [XmlElement("Name")]
    public string? Name { get; set; }

    [XmlElement("Value")]
    public string? Value { get; set; }

    [XmlElement("VunitRate")]
    public string? VunitRate { get; set; }
}
