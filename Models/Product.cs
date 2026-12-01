using System;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

namespace NortwindIntegralLab.Models;

public partial class Product
{


    [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo.")]
    public decimal? UnitPrice { get; set; }
    public short ProductId { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(40, ErrorMessage = "El nombre no puede superar los 40 caracteres.")]
    public string ProductName { get; set; } = null!;

    public short? SupplierId { get; set; }

    public short? CategoryId { get; set; }

    public string? QuantityPerUnit { get; set; }

    public short? UnitsInStock { get; set; }

    public short? UnitsOnOrder { get; set; }

    public short? ReorderLevel { get; set; }

    public bool Discontinued { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual Supplier? Supplier { get; set; }
}
