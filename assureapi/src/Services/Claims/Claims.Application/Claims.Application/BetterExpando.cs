using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace Claims.Application
{
    public class BetterExpando : DynamicObject
    {
        /// <summary>
        /// The dictionary
        /// </summary>
        private readonly Dictionary<string, object> _dict;

        /// <summary>
        /// Creates a Better Expando object/
        /// </summary>
        /// <param name="ignoreCase">Don't be strict about property name casing.</param>
        /// <param name="returnEmptyStringForMissingProperties">If true, returns String.Empty for missing properties.</param>
        /// <param name="root">An Expando Object to consume and expose.</param>
        public BetterExpando(ExpandoObject root = null)
        {
            _dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (root != null)
            {
                Augment(root);
            }
        }

        public BetterExpando(IDictionary<string, object> root)
        {
            _dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (root != null)
            {
                Augment(root);
            }
        }

        /// <summary>
        /// Combine two instances together to get a union.
        /// </summary>
        /// <returns>This instance but with additional properties</returns>
        /// <remarks>Existing properties are not overwritten.</remarks>
        public dynamic Augment(BetterExpando obj)
        {
            obj._dict
              .Where(pair => !_dict.ContainsKey(pair.Key))
              .ToList()
              .ForEach(pair => UpdateDictionary(pair.Key, pair.Value));
            return this;
        }

        /// <summary>
        /// Augments the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public dynamic Augment(ExpandoObject obj)
        {
            ((IDictionary<string, object>)obj)
              .Where(pair => !_dict.ContainsKey(pair.Key))
              .ToList()
              .ForEach(pair => UpdateDictionary(pair.Key, pair.Value));
            return this;
        }

        /// <summary>
        /// Augments the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public dynamic Augment(IDictionary<string, object> obj)
        {
            obj.Where(pair => !_dict.ContainsKey(pair.Key))
              .ToList()
              .ForEach(pair => UpdateDictionary(pair.Key, pair.Value));
            return this;
        }

        /// <summary>
        /// Counts this instance.
        /// </summary>
        /// <returns>Total number of items present in he dictionary</returns>
        public bool Count()
        {
            return _dict.Count.Equals(0);
        }

        public object GetMember<T>(string path)
        {
            object result = default(object);
            foreach (string name in path.Split('.'))
            {
                TryGetMember(name, out result);
                List<string> innerPath = path.Split('.').ToList();
                innerPath.Remove(name);

                JObject jObject = result as JObject;

                if (jObject != null)
                {
                    foreach (string propName in innerPath)
                    {
                        jObject = ((jObject as JToken)[propName]) as JObject;
                    }

                    return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jObject.ToString());
                }

                ExpandoObject val = result as ExpandoObject;

                if (val == null)
                {
                    return result;
                }

                if (innerPath.Count.Equals(default(int)))
                {
                    return result;
                }

#pragma warning disable S1751 // Loops with at most one iteration should be refactored
                return new BetterExpando(val).GetMember<T>(string.Join(".", innerPath));
#pragma warning restore S1751 // Loops with at most one iteration should be refactored
            }

            return result;
        }

        public IDictionary<string, object> GetSysExData()
        {
            return _dict;
        }

        /// <summary>
        /// Check if object contains a property.
        /// </summary>
        /// <remarks>Respects the case sensitivity setting</remarks>
        public bool HasProperty(string name)
        {
            return _dict.ContainsKey(name);
        }

        /// <summary>
        /// Returns this object as comma-separated name-value pairs.
        /// </summary>
        public override string ToString()
        {
            return string.Join(", ", _dict.Select(pair => pair.Key + " = " + pair.Value ?? "(null)").ToArray());
        }

        /// <summary>
        /// Provides the implementation for operations that get member values. Classes derived from the <see cref="T:System.Dynamic.DynamicObject" /> class can override this method to specify dynamic behavior for operations such as getting a value for a property.
        /// </summary>
        /// <param name="binder">Provides information about the object that called the dynamic operation. The binder.Name property provides the name of the member on which the dynamic operation is performed. For example, for the Console.WriteLine(sampleObject.SampleProperty) statement, where sampleObject is an instance of the class derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, binder.Name returns "SampleProperty". The binder.IgnoreCase property specifies whether the member name is case-sensitive.</param>
        /// <param name="result">The result of the get operation. For example, if the method is called for a property, you can assign the property value to <paramref name="result" />.</param>
        /// <returns>
        /// true if the operation is successful; otherwise, false. If this method returns false, the run-time binder of the language determines the behavior. (In most cases, a run-time exception is thrown.)
        /// </returns>
        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            string key = binder.Name;
            if (_dict.ContainsKey(key))
            {
                result = _dict[key];
                return true;
            }

            return base.TryGetMember(binder, out result);
        }

        public bool TryGetMember(string name, out object result)
        {
            string key = name;
            if (_dict.ContainsKey(key))
            {
                result = _dict[key];
                return true;
            }

            result = string.Empty;
            return false;
        }

        /// <summary>
        /// Provides the implementation for operations that set a value by index. Classes derived from the <see cref="T:System.Dynamic.DynamicObject" /> class can override this method to specify dynamic behavior for operations that access objects by a specified index.
        /// </summary>
        /// <param name="binder">Provides information about the operation.</param>
        /// <param name="indexes">The indexes that are used in the operation. For example, for the sampleObject[3] = 10 operation in C# (sampleObject(3) = 10 in Visual Basic), where sampleObject is derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, <paramref name="indexes[0]" /> is equal to 3.</param>
        /// <param name="value">The value to set to the object that has the specified index. For example, for the sampleObject[3] = 10 operation in C# (sampleObject(3) = 10 in Visual Basic), where sampleObject is derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, <paramref name="value" /> is equal to 10.</param>
        /// <returns>
        /// true if the operation is successful; otherwise, false. If this method returns false, the run-time binder of the language determines the behavior. (In most cases, a language-specific run-time exception is thrown.
        /// </returns>
        public override bool TrySetIndex(SetIndexBinder binder, object[] indexes, object value)
        {
            if (indexes[0] is string)
            {
                string key = indexes[0] as string;
                UpdateDictionary(key, value);
                return true;
            }
            else
            {
                return base.TrySetIndex(binder, indexes, value);
            }
        }

        /// <summary>
        /// Provides the implementation for operations that set member values. Classes derived from the <see cref="T:System.Dynamic.DynamicObject" /> class can override this method to specify dynamic behavior for operations such as setting a value for a property.
        /// </summary>
        /// <param name="binder">Provides information about the object that called the dynamic operation. The binder.Name property provides the name of the member to which the value is being assigned. For example, for the statement sampleObject.SampleProperty = "Test", where sampleObject is an instance of the class derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, binder.Name returns "SampleProperty". The binder.IgnoreCase property specifies whether the member name is case-sensitive.</param>
        /// <param name="value">The value to set to the member. For example, for sampleObject.SampleProperty = "Test", where sampleObject is an instance of the class derived from the <see cref="T:System.Dynamic.DynamicObject" /> class, the <paramref name="value" /> is "Test".</param>
        /// <returns>
        /// true if the operation is successful; otherwise, false. If this method returns false, the run-time binder of the language determines the behavior. (In most cases, a language-specific run-time exception is thrown.)
        /// </returns>
        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            UpdateDictionary(binder.Name, value);
            return true;
        }

        public bool TrySetMember(string name, object value)
        {
            UpdateDictionary(name, value);
            return true;
        }
        /// <summary>
        /// Values the or default.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns></returns>
        public T ValueOrDefault<T>(string propertyName, T defaultValue)
        {
#pragma warning disable CA1854 // Prefer the 'IDictionary.TryGetValue(TKey, out TValue)' method
            return _dict.ContainsKey(propertyName)
              ? (T)_dict[propertyName]
              : defaultValue;
#pragma warning restore CA1854 // Prefer the 'IDictionary.TryGetValue(TKey, out TValue)' method
        }
        /// <summary>
        /// Updates the dictionary.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value.</param>
        private void UpdateDictionary(string name, object value)
        {
            if (_dict.ContainsKey(name))
            {
                _dict[name] = value;
            }
            else
            {
                _dict.Add(name, value);
            }
        }
    }
}