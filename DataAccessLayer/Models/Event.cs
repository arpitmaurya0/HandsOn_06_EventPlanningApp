using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Event
    {
        [Key]
        [Required]
        public int EventId { get; set; }
        [Required]
        [StringLength(25)]
        public string EventName { get; set; }
        [Required]
        public DateTime Date {  get; set; }
        [Required]
        [StringLength(100)]
        public string Location { get; set; }
        [Required]
        [StringLength(50)]
        public string Type { get; set; }
        [Required]
        public decimal Budget { get; set; }
       
    }
}
