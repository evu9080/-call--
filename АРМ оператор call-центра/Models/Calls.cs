using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class Calls
    {
        public Calls()
        {
            CallNotes = new HashSet<CallNotes>();
            CallScripts = new HashSet<CallScripts>();
            Escalations = new HashSet<Escalations>();
        }

        public int CallId { get; set; }
        public int ClientId { get; set; }
        public int OperatorId { get; set; }
        public int? TypeId { get; set; }
        public int StatusId { get; set; }
        public DateTime CallStart { get; set; }
        public DateTime? CallEnd { get; set; }
        public int? Duration { get; set; }
        public string Subject { get; set; }
        public string Result { get; set; }

        public virtual Clients Client { get; set; }
        public virtual Operators Operator { get; set; }
        public virtual CallStatuses Status { get; set; }
        public virtual CallTypes Type { get; set; }
        public virtual ICollection<CallNotes> CallNotes { get; set; }
        public virtual ICollection<CallScripts> CallScripts { get; set; }
        public virtual ICollection<Escalations> Escalations { get; set; }
    }
}
