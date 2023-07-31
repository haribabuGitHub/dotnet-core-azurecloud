using System;

namespace Claims.Application
{
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class LookUpTypeAttribute : Attribute
    {
#pragma warning disable S1104 // Fields should not have public accessibility
        public LookUpType LookupType = default(LookUpType);
#pragma warning restore S1104 // Fields should not have public accessibility

        public LookUpTypeAttribute(LookUpType lookupType)
        {
            LookupType = lookupType;
        }
    }
}