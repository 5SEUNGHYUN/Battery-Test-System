using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Monitor.userclass
{
    public class CommunicationDefineClass
    {

        public enum NetworkMode
        {
            MAIN_NETWORK,
            BACKUP_NETWORK
        }

        public enum ResultSelect
        {
            FAIL,
            SUCCESS,
            EMPTY,
            DELETED,
            EXPIRED,
            UNAUTHORIZED,
            DATABASE_ERROR,
            DUPLICATION_USER,
            NOT_FOUND_DATETIME,
            DUPLICATION_CUSTOMER,
        }

    }
}
