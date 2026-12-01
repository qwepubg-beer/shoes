using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shoes
{
    internal interface ITrackChanges
    {
        bool HasUnsavedChanges();
    }
}
