using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Models
{
    public class TaxRate
    {
        public int CountryId { get; set; }
        public string RateCode { get; set; }
        public decimal Rate { get; set; }
    }
}
