using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace АРМ_оператор_call_центра.Models
{
    public class OperatorDto
    {
        public int OperatorId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Login { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
    }
}
