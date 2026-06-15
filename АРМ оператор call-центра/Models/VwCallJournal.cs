using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class VwCallJournal
    {
        public int CallId { get; set; }
        public DateTime CallStart { get; set; }
        public DateTime? CallEnd { get; set; }
        public int? DurationSec { get; set; }
        public string ClientFullName { get; set; }
        public string ClientPhone { get; set; }
        public string OperatorName { get; set; }
        public string CallType { get; set; }
        public string CallStatus { get; set; }
        public string Subject { get; set; }
        public string Result { get; set; }
    }
}
