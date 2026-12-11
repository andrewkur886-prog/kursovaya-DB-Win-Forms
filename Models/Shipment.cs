using System;
using System.Collections.Generic;

namespace kursovaya2._0.Models;

public partial class Shipment
{
    public int StorehouseId { get; set; }

    public int ShipmentCode { get; set; }

    public int CustomerId { get; set; }

    public int ProductId { get; set; }

    public string Measure { get; set; } = null!;

    public int Quantity { get; set; }

    public DateOnly ShipmentDate { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Storehouse Storehouse { get; set; } = null!;
}
