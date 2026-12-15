using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shoes
{
    internal class Core
    {
        public static FootwearDbEntities FootwearEntities = new FootwearDbEntities();
        public static User AuthUsers = null;
    }
}
