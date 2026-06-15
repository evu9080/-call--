using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class Escalations
    {
        public int EscalationId { get; set; }
        public int CallId { get; set; }
        public int InitiatorId { get; set; }
        public int? AssignedTo { get; set; }
        public int EscStatusId { get; set; }
        public string Reason { get; set; }
        public string Resolution { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }

        public virtual Operators AssignedToNavigation { get; set; }
        public virtual Calls Call { get; set; }
        public virtual EscalationStatuses EscStatus { get; set; }
        public virtual Operators Initiator { get; set; }
    }
}
