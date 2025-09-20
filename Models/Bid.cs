using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace main_freel.Models
{
    public class Bid
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int FreelancerId { get; set; }
        public decimal Amount { get; set; }
        public string Proposal { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
