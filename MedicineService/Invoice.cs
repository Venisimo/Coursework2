using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CourseWork
{
    public class Invoice
    {
        private string number;
        private DateOnly dateReceipt;
        private List<Medicine> listMedicines;
        private List<Contractor> listContractors;
        private decimal sumPayment;
    }
}
