using System;

namespace Claims.Application
{
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class LookUpTypeAttribute : Attribute
    {
        public LookUpType LookupType = default(LookUpType);

        public LookUpTypeAttribute(LookUpType lookupType)
        {
            LookupType = lookupType;
        }
    }
}