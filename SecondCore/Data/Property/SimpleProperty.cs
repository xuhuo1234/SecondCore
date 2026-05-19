using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 默认简单属性
    /// </summary>
    public class Property:Property<PropertyDefinition>
    {
        public Property(string propertyId):base(propertyId)
        { }
    }

    /// <summary>
    /// 基准属性集合
    /// </summary>
    public class PropertySet : PropertySet<Property<PropertyDefinition>, PropertyDefinition>
    {

    }
}
