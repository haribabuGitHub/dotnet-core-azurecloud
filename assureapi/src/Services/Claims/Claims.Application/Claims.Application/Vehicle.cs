namespace Claims.Application
{

    using Claims.Models;

    public class Vehicle : ViewModel
    {
        /// <summary>
        /// Gets or sets the legacy unique identifier.
        /// </summary>
        /// <value>The legacy unique identifier.</value>
        public string LegacyUniqueIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the disposal date.
        /// </summary>
        /// <value>The disposal date.</value>
        [DataType(DataType.Date)]
        public string DisposalDate { get; set; }

        /// <summary>
        /// Gets or sets the lease amount.
        /// </summary>
        /// <value>The lease amount.</value>
        public double LeaseAmount { get; set; }

        /// <summary>
        /// Gets or sets the lease expire date.
        /// </summary>
        /// <value>The lease expire date.</value>
        [DataType(DataType.Date)]
        public string LeaseExpireDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [lease flag].
        /// </summary>
        /// <value><c>true</c> if [lease flag]; otherwise, <c>false</c>.</value>
        public bool LeaseFlag { get; set; }

        /// <summary>
        /// Gets or sets the lease number.
        /// </summary>
        /// <value>The lease number.</value>
        public string LeaseNumber { get; set; }

        /// <summary>
        /// Gets or sets the lease term.
        /// </summary>
        /// <value>The lease term.</value>
        public int? LeaseTerm { get; set; }

        /// <summary>
        /// Gets or sets the leasing co eid.
        /// </summary>
        /// <value>The leasing co eid.</value>
        public Lookups LeasingCoEid { get; set; }

        /// <summary>
        /// Gets or sets the license RNWL date.
        /// </summary>
        /// <value>The license RNWL date.</value>
        [DataType(DataType.Date)]
        public string LicenseRnwlDate { get; set; }

        /// <summary>
        /// Gets or sets the vehicle model.
        /// </summary>
        /// <value>The vehicle model.</value>
        public string VehicleModel { get; set; }

        /// <summary>
        /// Gets or sets the unit identifier.
        /// </summary>
        /// <value>The unit identifier.</value>
        public int UnitId { get; set; }

        /// <summary>
        /// Gets or sets the vehicle make.
        /// </summary>
        /// <value>The vehicle make.</value>
        public string VehicleMake { get; set; }
        /// <summary>
        /// Gets or sets the vehicle year.
        /// </summary>
        /// <value>The vehicle year.</value>
        public int? VehicleYear { get; set; }

        /// <summary>
        /// Gets or sets the unit type code.
        /// </summary>
        /// <value>The unit type code.</value>
        public Codes UnitTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the home department eid.
        /// </summary>
        /// <value>The home department eid.</value>
        public Codes HomeDeptEid { get; set; }

        /// <summary>
        /// Gets or sets the license number.
        /// </summary>
        /// <value>The license number.</value>
        public string LicenseNumber { get; set; }

        /// <summary>
        /// Gets or sets the state row identifier.
        /// </summary>
        /// <value>The state row identifier.</value>
        public Codes StateRowId { get; set; }

        /// <summary>
        /// Gets or sets the gross weight.
        /// </summary>
        /// <value>The gross weight.</value>
        public double GrossWeight { get; set; }

        /// <summary>
        /// Gets or sets the vin.
        /// </summary>
        /// <value>The vin.</value>
        public string Vin { get; set; }

        /// <summary>
        /// Gets or sets the purchase date.
        /// </summary>
        /// <value>The purchase date.</value>
        [DataType(DataType.Date)]
        public string PurchaseDate { get; set; }

        /// <summary>
        /// Gets or sets the deductible.
        /// </summary>
        /// <value>The deductible.</value>
        public double Deductible { get; set; }

        /// <summary>
        /// Gets or sets the last service date.
        /// </summary>
        /// <value>The last service date.</value>
        [DataType(DataType.Date)]
        public string LastServiceDate { get; set; }

        /// <summary>
        /// Gets or sets the type of service.
        /// </summary>
        /// <value>The type of service.</value>
        public string TypeOfService { get; set; }

        /// <summary>
        /// Gets or sets the insurance coverage.
        /// </summary>
        /// <value>The insurance coverage.</value>
        public string InsuranceCoverage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [deleted flag].
        /// </summary>
        /// <value><c>true</c> if [deleted flag]; otherwise, <c>false</c>.</value>
        public bool DeletedFlag { get; set; }

        /// <summary>
        /// Gets or sets the vehicle description.
        /// </summary>
        /// <value>The vehicle description.</value>
        public string VehDesc { get; set; }

        /// <summary>
        /// Gets or sets the risk clause.
        /// </summary>
        /// <value>The risk clause.</value>
        public string RiskClause { get; set; }

        /// <summary>
        /// Gets or sets the original cost.
        /// </summary>
        /// <value>
        /// The original cost.
        /// </value>
        public double OriginalCost { get; set; }

        /// <summary>
        /// Gets or sets the DriverEid.
        /// </summary>
        /// <value>
        /// The Driver Eid.
        /// </value>        
        public Lookups DriverEid { get; set; }

        /// <summary>
        /// Gets or sets the in  Driver entity.
        /// </summary>
        /// <value>
        /// The in  Driver entity.
        /// </value>
        [LookUpTypeAttribute(LookUpType.EntityLookup)]
        public Entity DriverEntity { get; set; }
    }
}