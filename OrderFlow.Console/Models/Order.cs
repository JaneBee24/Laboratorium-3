using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace OrderFlow.Models;

public class Order
{
    [XmlAttribute("id")]
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [XmlElement("total")]
    [JsonPropertyName("totalAmount")]
    public decimal TotalAmount { get; set; }

    [XmlElement("status")]
    [JsonPropertyName("status")]
    public string Status { get; set; }

    [XmlAttribute("customerId")]
    [JsonPropertyName("customerId")]
    public int CustomerId { get; set; }
}