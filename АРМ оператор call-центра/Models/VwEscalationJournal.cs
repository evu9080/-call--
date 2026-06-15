using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class VwEscalationJournal
    {
        public int EscalationID { get; set; }
        public int CallID { get; set; }
        public DateTime CallStart { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string InitiatorName { get; set; }
        public string AssignedToName { get; set; }
        public int InitiatorID { get; set; }    // теперь есть!
        public int? AssignedTo { get; set; }    // допускает NULL
        public int EscStatusID { get; set; }
        public string EscStatus { get; set; }
        public string Reason { get; set; }
        public string Resolution { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }
}
