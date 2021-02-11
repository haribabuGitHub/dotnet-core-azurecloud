namespace Claims.UtilitiesAPI.ExtensionMethods.Scripts
{
    using System;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using Claims.UtilitiesAPI.Models.Scripts;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Model Property Discover.
    /// </summary>
    public static class Discover
    {

        /// <summary>
        /// Get Properties.
        /// </summary>
        /// <param name="scriptDiscover">scriptDiscover.</param>
        /// <param name="path">path.</param>
        /// <param name="classname">classname.</param>
        /// <returns>Get Property.</returns>
        public static string GetProperties(this ScriptModelDiscover scriptDiscover, string path, string classname)
        {
            var me = Assembly.GetExecutingAssembly().Location;
            var theClasses = path;
            var assembly = Assembly.LoadFrom(theClasses);
            var props = assembly.GetTypes().First(c => c.Name == classname).GetProperties();
            JObject oprops = JObject.FromObject(new
            {
                properties = new
                {
                    property = props.Select(s => new
                    {
                        name = s.Name,
                        type = s.PropertyType.Name
                    }),
                },
            });
            return oprops.ToString();
        }

        /// <summary>
        /// GetMethodsinfo.
        /// </summary>
        /// <param name="path">path.</param>
        /// <param name="classname">classname.</param>
        /// <returns>Get Methods Infos.</returns>
        public static string GetMethodsinfo(string path, string classname)
        {
            var me = Assembly.GetExecutingAssembly().Location;
            var theClasses = path;
            var assembly = Assembly.LoadFrom(theClasses);
            var methods = assembly.GetTypes().First(c => c.Name == classname).GetMethods();
            JObject omethods = JObject.FromObject(new
            {

                items = new
                {
                    item = methods.Where(s => s.IsPublic && !s.Name.StartsWith("get_") && !s.Name.StartsWith("set_")).Select(s => (

                        name: s.Name,
                        info: s.GetMethodSignature(),
                        type: "Method")),
                },
            });
            var props = assembly.GetTypes().First(c => c.Name == classname).GetProperties();
            JObject oprops = JObject.FromObject(new
            {

                properties = new
                {
                    property = props.Where(s => s.PropertyType.IsPublic).Select(s => (
                        name: s.Name,
                        info: s.PropertyType.Name,
                        type: "Property")),
                },
            });
            oprops.Merge(omethods);
            return oprops.ToString();
        }

        /// <summary>
        /// GetMethodSignature.
        /// </summary>
        /// <param name="method">method.</param>
        /// <param name="withNamespace">withNamespace.</param>
        /// <returns>Get Method Signature.</returns>
        public static string GetMethodSignature(this MethodInfo method, bool withNamespace = false)
        {
            StringBuilder sb = new StringBuilder();

            // Access level
            if (method.IsPublic)
            {
                sb.Append("public ");
            }
            else if (method.IsPrivate)
            {
                sb.Append("private ");
            }
            else if (method.IsFamily)
            {
                sb.Append("protected ");
            }
            else if (method.IsAssembly)
            {
                sb.Append("internal ");
            }
            else if (method.IsFamilyOrAssembly)
            {
                sb.Append("protected internal ");
            }

            // Member or static
            if (method.IsStatic)
            {
                sb.Append("static ");
            }

            // Abstract or virtual
            if (method.IsAbstract)
            {
                sb.Append("abstract ");
            }
            else if (method.IsVirtual)
            {
                sb.Append("virtual ");
            }

            // Return type
            sb.Append(method.ReturnType.GetDisplayName(withNamespace) + " ");

            // Method name
            sb.Append(method.Name);

            // Generic method arguments
            if (method.IsGenericMethod)
            {
                sb.Append("<");
                sb.Append(string.Join(", ", method.GetGenericArguments()
                    .Select(item => item.GetDisplayName(withNamespace))));
                sb.Append(">");
            }

            // Parameters
            sb.Append("(");
            sb.Append(string.Join(", ", method.GetParameters()
                .Select(item => item.GetDisplayName(withNamespace))));
            sb.Append(")");

            return sb.ToString();
        }

        /// <summary>
        /// GetDisplayName.
        /// </summary>
        /// <param name="type">type.</param>
        /// <param name="withNamespace">withNamespace.</param>
        /// <returns>Get Display Name.</returns>
        public static string GetDisplayName(this Type type, bool withNamespace = false)
        {
            StringBuilder sb = new StringBuilder();
            string typeName;

            if (type.IsGenericParameter)
            {
                typeName = type.Name;
            }
            else if (withNamespace)
            {
                typeName = type.Name == "Void" ? "void" : type.FullName;

                if (type.IsNested)
                {
                    typeName = typeName.Replace('+', '.');
                }
            }
            else
            {
                typeName = type.Name;

                switch (typeName)
                {
                    case "String": return "string";
                    case "Int32": return "int";
                    case "Int64": return "long";
                    case "Double": return "double";
                    case "Decimal": return "decimal";
                    case "Object": return "object";
                    case "Void": return "void";
                    default: break;
                }

                if (type.IsNested)
                {
                    typeName = type.DeclaringType.GetDisplayName(withNamespace) + "." + typeName;
                }
            }


            if (type.IsGenericType)
            {
                typeName = typeName.Substring(0, typeName.IndexOf('`'));
                var genericParameters = string.Join(", ", type.GetGenericArguments()
                    .Select(item => item.GetDisplayName(withNamespace)));

                return typeName + "<" + genericParameters + ">";
            }
            else
            {
                return typeName;
            }
        }

        /// <summary>
        /// GetDisplayName.
        /// </summary>
        /// <param name="type">type.</param>
        /// <param name="withNamespace">withNamespace.</param>
        /// <returns>Get Display Name.</returns>
        public static string GetDisplayName(this Attribute type, bool withNamespace = false)
        {
            StringBuilder sb = new StringBuilder();
            string typeName;

            typeName = type.GetType().Name;

            switch (typeName)
            {
                case "String": return "string";
                case "Int32": return "int";
                case "Int64": return "long";
                case "Double": return "double";
                case "Decimal": return "decimal";
                case "Object": return "object";
                case "Void": return "void";
                default: break;
            }
            return typeName;
        }

        /// <summary>
        /// GetDisplayName.
        /// </summary>
        /// <param name="parameterInfo">parameterInfo.</param>
        /// <param name="withNamespace">withNamespace.</param>
        /// <returns>Get Display Name.</returns>
        public static string GetDisplayName(this ParameterInfo parameterInfo, bool withNamespace)
        {
            var sb = new StringBuilder();

            foreach (var attribute in parameterInfo.GetCustomAttributes(true).Cast<Attribute>())
            {
                sb.Append(attribute.GetDisplayName(withNamespace));
                sb.Append(" ");
            }

            sb.Append(parameterInfo.ParameterType.GetDisplayName(withNamespace) + " "
                + parameterInfo.Name);

            return sb.ToString();
        }

        /// <summary>
        /// GetMethods.
        /// </summary>
        /// <param name="scriptDiscover">scriptDiscover.</param>
        /// <param name="path">path.</param>
        /// <param name="classname">classname.</param>
        /// <returns>Get Methods.</returns>
        public static string GetMethods(this ScriptModelDiscover scriptDiscover, string path, string classname)
        {
            var me = Assembly.GetExecutingAssembly().Location;
            var theClasses = path;
            var assembly = Assembly.LoadFrom(theClasses);
            var methods = assembly.GetTypes().First(c => c.Name == classname).GetMethods();
            JObject oprops = JObject.FromObject(new
            {
                methods = new
                {
                    method = methods.Where(m => m.IsPublic).Select(s => new
                    {

                        name = s.Name,
                        type = s.ReturnParameter,
                    }),

                },
            });
            return oprops.ToString();
        }

        /// <summary>
        /// Get Classes.
        /// </summary>
        /// <param name="scriptDiscover">scriptDiscover.</param>
        /// <param name="path">path.</param>
        /// <returns>Get Classes Name.</returns>
        public static string GetClasses(this ScriptModelDiscover scriptDiscover, string path)
        {
            var me = Assembly.GetExecutingAssembly().Location;
            var theClasses = path;
            var assembly = Assembly.LoadFrom(theClasses);
            var types = assembly.GetTypes().ToList();
            JObject oclasses = JObject.FromObject(new
            {
                classes = new
                {
                    classname = types.Select(s => new { name = s.Name }),

                },
            });
            return oclasses.ToString();
        }
    }
}