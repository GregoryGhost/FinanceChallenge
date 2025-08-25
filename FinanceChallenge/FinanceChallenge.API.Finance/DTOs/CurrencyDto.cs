namespace FinanceChallenge.API.Finance.DTOs;

using System.Xml.Serialization;

[XmlRoot("ValCurs")]
public class ValCurs
{
    [XmlElement("Valute")]
    public Valute[] Valutes { get; set; } = [];
}

public class Valute
{
    [XmlAttribute("ID")]
    public string Id { get; set; } = null!;
    
    [XmlElement("NumCode")]
    public string NumCode { get; set; }

    [XmlElement("CharCode")]
    public string CharCode { get; set; }

    [XmlElement("Nominal")]
    public int Nominal { get; set; }

    [XmlElement("Name")]
    public string Name { get; set; }

    [XmlElement("Value")]
    public string Value { get; set; }

    [XmlElement("VunitRate")]
    public string VunitRate { get; set; }
}

public record CurrencyDto(string Id, string Name, decimal Rate);
