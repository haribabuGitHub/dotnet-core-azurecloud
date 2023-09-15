namespace Claims.Infrastructure
{
    using Claims.ExceptionTypes;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;

    /// <summary>
    /// Person involved converter.
    /// </summary>
    /// <seealso cref="Claims.Infrastructure.JsonCreationConverter&lt;Claims.Application.PersonInvolved&gt;" />
    public class PersonInvolvedConverter : JsonCreationConverter<Application.PersonInvolved>
    {
        /// <summary>
        /// Writes the JSON representation of the object.
        /// </summary>
        /// <param name="writer">The <see cref="T:Newtonsoft.Json.JsonWriter" /> to write to.</param>
        /// <param name="value">The value.</param>
        /// <param name="serializer">The calling serializer.</param>
        /// <exception cref="System.NotImplementedException"></exception>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Create an instance of objectType, based properties in the JSON object
        /// </summary>
        /// <param name="objectType">type of object expected</param>
        /// <param name="jObject">contents of JSON object that will be deserialized</param>
        /// <returns></returns>
        protected override Application.PersonInvolved Create(Type objectType, JObject jObject)
        {
            Application.PersonInvolved personInvolved = JsonConvert.DeserializeObject<Application.PersonInvolved>(jObject.ToString());
            return personInvolved.PiTypeCode.ShortCode switch
            {
                "E" => new Application.PiEmployee(),
                "MED" => new Application.PiMedicalStaff(),
                "O" => new Application.PiOther(),
                "D" => new Application.PiDriver(),// Driver changes
                "P" => new Application.PiPatient(),
                "PHYS" => new Application.PiPhysician(),
                "W" => new Application.PiWitness(),
                _ => throw new RMAppException("Invalid Person Involved Type."),
            };
        }
    }
}