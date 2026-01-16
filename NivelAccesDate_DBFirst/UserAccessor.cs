using Repository_DBFirst;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NivelAccesDate_DBFirst
{
    public class UserAccessor
    {
        public List<users> GetAllUsers()
        {
            using (var context = new Lab3_DBEntities())
            {
                return context.users.ToList();
            }
        }

        public users GetUserById(int userId)
        {
            using (var context = new Lab3_DBEntities())
            {
                return context.users.FirstOrDefault(u => u.id == userId);
            }
        }
    }
}
