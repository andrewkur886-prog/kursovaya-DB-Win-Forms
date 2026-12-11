using System;
using System.Collections.Generic;

namespace kursovaya2._0.Models;

public partial class AllInfo
{
    public int? StorehouseId { get; set; }

    public string? Manager { get; set; }

    public int? ShipmentCode { get; set; }

    public int? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public int? ProductId { get; set; }

    public string? Measure { get; set; }

    public int? Quantity { get; set; }

    public DateOnly? ShipmentDate { get; set; }
}
