using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class AuthLog
    {
        [Key]
        public int LogId { get; set; }
        public int? OperatorId { get; set; }
        public string LoginTry { get; set; }
        public bool Success { get; set; }
        public DateTime LoggedAt { get; set; }
        public string Ipaddress { get; set; }
    }
}
