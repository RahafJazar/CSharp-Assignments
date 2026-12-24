using System;
using System.Collections.Generic;
using System.Text;

namespace session7Task_DiscountSystem
{
    internal class BaseCard
    {
        public string OwnerName { get; init; } = default;
       const decimal discountRate = 0.08m;
        public decimal DiscountRate
        {
            get
            {
                return discountRate;
            }
            
        }

    }
}
