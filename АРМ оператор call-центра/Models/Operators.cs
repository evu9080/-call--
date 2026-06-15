using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class Operators
    {
        public Operators()
        {
            CallNotes = new HashSet<CallNotes>();
            Calls = new HashSet<Calls>();
            EscalationsAssignedToNavigation = new HashSet<Escalations>();
            EscalationsInitiator = new HashSet<Escalations>();
        }

        public int OperatorId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool? IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Roles Role { get; set; }
        public virtual ICollection<CallNotes> CallNotes { get; set; }
        public virtual ICollection<Calls> Calls { get; set; }
        public virtual ICollection<Escalations> EscalationsAssignedToNavigation { get; set; }
        public virtual ICollection<Escalations> EscalationsInitiator { get; set; }
    }
}
