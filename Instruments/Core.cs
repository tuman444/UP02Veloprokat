using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instruments
{
    public class Core
    {
        private static InstrumentsEntities _db;

        public static InstrumentsEntities DB => GetContext();

        public static InstrumentsEntities GetContext()
        {
            if (_db == null)
            {
                _db = new InstrumentsEntities();
            }
            return _db;
        }
    }
}
