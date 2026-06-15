using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class CallScripts
    {
        public int CallScriptId { get; set; }
        public int CallId { get; set; }
        public int ScriptId { get; set; }
        public DateTime UsedAt { get; set; }

        public virtual Calls Call { get; set; }
        public virtual Scripts Script { get; set; }
    }
}
