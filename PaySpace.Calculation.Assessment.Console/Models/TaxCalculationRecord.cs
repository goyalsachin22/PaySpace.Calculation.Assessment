using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Models
{
    public class TaxCalculationRecord
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public decimal Income { get; set; }
    }
}
