using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ACS
{
    internal class WhereClauseBuilder
    {
        public static string BuildWhereClause()
        {
			// Note: Properly quote strings and handle potential nulls
			// Note: This is still vulnerable to SQL injection if the input isn't sanitized!
			// 1. All variables initialised to empty strings - GridVarClass Class
			// 2. These are used to store values, set from the TextBoxes in FormPerson
			// LastNameFrom = string.Empty;
			// LastNameTo = string.Empty;
			// PrefNameFrom = string.Empty;
			// PrefNameTo = string.Empty;
			// MobileStr = string.Empty;
			// EmailStr = string.Empty;
			// TownFrom = string.Empty;
			// TownTo = string.Empty;
			// WhereClause = string.Empty;


			string WhereFilter = string.Empty;
			GridVarClass.AndNeeded = "No";

            if (string.IsNullOrEmpty(GridVarClass.LastNameFrom))
            {
                return string.Empty;
            }

			
			return WhereFilter;
        }
    }
}
