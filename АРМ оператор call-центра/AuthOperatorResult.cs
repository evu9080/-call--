using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace АРМ_оператор_call_центра
{
    public class AuthOperatorResult
    {
        public int OperatorID { get; set; }      // имена полей должны совпадать с алиасами в процедуре
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Login { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }
}
