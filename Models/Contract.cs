using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace main_freel.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int FreelancerId { get; set; }
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}
