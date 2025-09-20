using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace main_freel.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Budget { get; set; }
        public string Currency { get; set; }
        public DateTime Deadline { get; set; }
        public int ClientId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
