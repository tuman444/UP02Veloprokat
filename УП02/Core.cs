using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace УП02
{
    public class Core
    {
        private static VeloprokatEntities _db;

        public static VeloprokatEntities  DB => GetContext();

        public static VeloprokatEntities GetContext()
        {
            if (_db == null)
            {
                _db = new VeloprokatEntities();
            }
            return _db;
        }
    }
}
