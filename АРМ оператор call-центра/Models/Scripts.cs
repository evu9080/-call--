using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class Scripts
    {
        public Scripts()
        {
            CallScripts = new HashSet<CallScripts>();
            InverseParent = new HashSet<Scripts>();
        }

        public int ScriptId { get; set; }
        public int? CategoryId { get; set; }
        public int? ParentId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int SortOrder { get; set; }
        public bool? IsActive { get; set; }

        public virtual ScriptCategories Category { get; set; }
        public virtual Scripts Parent { get; set; }
        public virtual ICollection<CallScripts> CallScripts { get; set; }
        public virtual ICollection<Scripts> InverseParent { get; set; }
    }
}
