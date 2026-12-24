using System;

namespace MilenialPark.Models
{
    public class ClsCardReplacement
    {
        public string OldCardID { get; set; }
        public string NewCardID { get; set; }

        public string CustomerName { get; set; }
        public string NoIdentitas { get; set; }

        public decimal TransferredBalance { get; set; }

        public string ReplacementReason { get; set; }

        public string ReplacedByUserID { get; set; }
        public string ApprovedByUserID { get; set; }

        public DateTime ReplacementDate { get; set; }
    }
}