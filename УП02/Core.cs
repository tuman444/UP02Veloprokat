using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace УП02
{
    public class Core
    {
        private static VeloprokatEntities1 _db;

        public static VeloprokatEntities1 DB => GetContext();

        public static VeloprokatEntities1 GetContext()
        {
            if (_db == null)
            {
                _db = new VeloprokatEntities1();
            }
            return _db;
        }
    }
}
