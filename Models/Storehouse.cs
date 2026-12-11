using System;
using System.Collections.Generic;

namespace kursovaya2._0.Models;

public partial class Storehouse
{
    public int StorehouseId { get; set; }

    public string Manager { get; set; } = null!;

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
