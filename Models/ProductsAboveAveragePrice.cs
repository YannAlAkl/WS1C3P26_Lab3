using System;
using System.Collections.Generic;

namespace WS1C3P26_Lab3.Models;

public partial class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}
