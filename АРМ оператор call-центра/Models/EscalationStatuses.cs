using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class EscalationStatuses
    {
        public EscalationStatuses()
        {
            Escalations = new HashSet<Escalations>();
        }

        public int EscStatusId { get; set; }
        public string EscStatusName { get; set; }

        public virtual ICollection<Escalations> Escalations { get; set; }
    }
}
