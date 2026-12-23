using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class SearchReservationCriteria
    {
        public long? IdUser { get; set; }
        public int? IdEmployee { get; set; }
        public int? IdService { get; set; }
        public string? Status { get; set; }
    }
}
