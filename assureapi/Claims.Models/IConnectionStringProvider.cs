using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Models
{
    public interface IConnectionStringProvider
    {
        ConnectionStrings GetConnectionStrings();
    }
}