using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppForTesting.Models
{
    public class Today
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public List<TodayAction> Actions { get; set; }

    }
}
