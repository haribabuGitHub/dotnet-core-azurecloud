using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Model
{
    public interface IConnectionStringProvider
    {
        ConnectionStrings GetConnectionStrings();
    }
}