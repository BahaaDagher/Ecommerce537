using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce537.Models
{
    [PrimaryKey(nameof(ProductId) , nameof(Color))]
    public class ProductColor
    {
        public string Color { get; set; }  
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
    }
}
