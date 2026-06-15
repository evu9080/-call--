using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class CallTypes
    {
        public CallTypes()
        {
            Calls = new HashSet<Calls>();
        }

        public int TypeId { get; set; }
        public string TypeName { get; set; }

        public virtual ICollection<Calls> Calls { get; set; }
    }
}
