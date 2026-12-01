using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Toys
{
    public class Core
    {
        private static ToysEntities _db;

        public static ToysEntities DB => GetContext();

        public static ToysEntities GetContext()
        {
            if (_db == null)
            {   
                _db = new ToysEntities();
            }
            return _db;
        }
    }
}
