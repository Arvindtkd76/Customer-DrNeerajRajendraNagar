using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progeny.Model
{
    public class TherapyDetailAdd
    {
        public string TherapyName { get; set; }
        public int TherapyID { get; set; }
        public decimal TherapyRate{ get; set; }
        public int TherapyNoofDays { get; set; }
        public DateTime  CurDate { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public string  PayMode{ get; set; }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; }
        public string invNo { get; set; }
        public string invSecsion { get; set; }
        public string sexName { get; set; }
        public bool Void { get; set; }
        public int PbillIDNO { get; set; }
        public string UHID { get; set; }
        public string Age { get; set; }

    }
}
