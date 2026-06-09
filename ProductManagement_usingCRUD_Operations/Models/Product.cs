using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement_usingCRUD_Operations.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Product Name is required")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(1,500000, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }
        [Required]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
        public int Quantity { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime MfgDate { get; set; }
    }
}
