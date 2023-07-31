namespace Claims.Application
{
    using Claims.Models;

    public class UnitXClaim : ViewModel
    {
        /// <summary>
        /// Gets or sets the unit row identifier.
        /// </summary>
        /// <value>
        /// The unit row identifier.
        /// </value>
        public int UnitRowId { get; set; }
        /// <summary>
        /// Gets or sets the unit identifier.
        /// </summary>
        /// <value>
        /// The unit identifier.
        /// </value>
        public int UnitId { get; set; }
        /// <summary>
        /// Gets or sets the claim identifier.
        /// </summary>
        /// <value>
        /// The claim identifier.
        /// </value>
        public int ClaimId { get; set; }
        /// <summary>
        /// Gets or sets the vehicle make.
        /// </summary>
        /// <value>
        /// The vehicle make.
        /// </value>
        public string VehicleMake { get; set; }
        /// <summary>
        /// Gets or sets the vehicle year.
        /// </summary>
        /// <value>
        /// The vehicle year.
        /// </value>
        public int VehicleYear { get; set; }
        /// <summary>
        /// Gets or sets the home dept eid.
        /// </summary>
        /// <value>
        /// The home dept eid.
        /// </value>
        public Codes HomeDeptEid { get; set; }
        /// <summary>
        /// Gets or sets the license number.
        /// </summary>
        /// <value>
        /// The license number.
        /// </value>
        public string LicenseNumber { get; set; }
        /// <summary>
        /// Gets or sets the state row identifier.
        /// </summary>
        /// <value>
        /// The state row identifier.
        /// </value>
        public Codes StateRowId { get; set; }
        /// <summary>
        /// Gets or sets the damage.
        /// </summary>
        /// <value>
        /// The damage.
        /// </value>
        public string Damage { get; set; }
        /// <summary>
        /// Gets or sets the unit type code.
        /// </summary>
        /// <value>
        /// The unit type code.
        /// </value>
        public Codes UnitTypeCode { get; set; }
        /// <summary>
        /// Gets or sets the vin.
        /// </summary>
        /// <value>
        /// The vin.
        /// </value>
        public string Vin { get; set; }
        /// <summary>
        /// Gets or sets the est damage.
        /// </summary>
        /// <value>
        /// The est damage.
        /// </value>
        public double EstDamage { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="UnitXClaim"/> is insured.
        /// </summary>
        /// <value>
        ///   <c>true</c> if insured; otherwise, <c>false</c>.
        /// </value>
        public bool Insured { get; set; }
        /// <summary>
        /// Gets or sets the seen at.
        /// </summary>
        /// <value>
        /// The seen at.
        /// </value>
        public string SeenAt { get; set; }
        /// <summary>
        /// Gets or sets the date reported.
        /// </summary>
        /// <value>
        /// The date reported.
        /// </value>
        [DataType(DataType.Date)]
        public string DateReported { get; set; }
        /// <summary>
        /// Gets or sets the time reported.
        /// </summary>
        /// <value>
        /// The time reported.
        /// </value>
        [DataType(DataType.Time)]
        public string TimeReported { get; set; }
        /// <summary>
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public Lookups Owner { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [non vehicle damage].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [non vehicle damage]; otherwise, <c>false</c>.
        /// </value>
        public bool NonVehicleDamage { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="UnitXClaim"/> is drivable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if drivable; otherwise, <c>false</c>.
        /// </value>
        public bool Drivable { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [other insurance].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [other insurance]; otherwise, <c>false</c>.
        /// </value>
        public bool OtherInsurance { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [polholder is property owner].
        /// </summary>
        /// <value>
        /// <c>true</c> if [polholder is property owner]; otherwise, <c>false</c>.
        /// </value>
        public bool PolholderIsPropertyOwner { get; set; }
        /// <summary>
        /// Gets or sets the policy holder.
        /// </summary>
        /// <value>
        /// The policy holder.
        /// </value>
        public Lookups PolicyHolder { get; set; }
        /// <summary>
        /// Gets or sets the contact.
        /// </summary>
        /// <value>
        /// The contact.
        /// </value>
        public Lookups Contact { get; set; }
        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public Lookups Company { get; set; }
        /// <summary>
        /// Gets or sets the policy number.
        /// </summary>
        /// <value>
        /// The policy number.
        /// </value>
        public string PolicyNumber { get; set; }
        /// <summary>
        /// Gets or sets the coverages.
        /// </summary>
        /// <value>
        /// The coverages.
        /// </value>
        public string Coverages { get; set; }
        /// <summary>
        /// Gets or sets the limits.
        /// </summary>
        /// <value>
        /// The limits.
        /// </value>
        public string Limits { get; set; }
        /// <summary>
        /// Gets or sets the adjuster e identifier.
        /// </summary>
        /// <value>
        /// The adjuster e identifier.
        /// </value>
        public Lookups AdjusterEId { get; set; }
        /// <summary>
        /// Gets or sets the clue veh disposition.
        /// </summary>
        /// <value>
        /// The clue veh disposition.
        /// </value>
        public Codes ClueVehDisposition { get; set; }
        /// <summary>
        /// Gets or sets the clue veh removal ind.
        /// </summary>
        /// <value>
        /// The clue veh removal ind.
        /// </value>
        public Codes ClueVehRemovalInd { get; set; }

        /// <summary>
        /// Gets or sets the vehicle.
        /// </summary>
        /// <value>
        /// The vehicle.
        /// </value>
        public Vehicle Vehicle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Insured at fault].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Insured at fault]; otherwise, <c>false</c>.
        /// </value>
        public bool InsuredAtFault { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Theft Involved].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Theft Involved]; otherwise, <c>false</c>.
        /// </value>
        public bool TheftInvolved { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Police Report Filed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Police Report Filed]; otherwise, <c>false</c>.
        /// </value>
        public bool PoliceReportFiled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Airbag Deployed].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Airbag Deployed]; otherwise, <c>false</c>.
        /// </value>
        public bool AirbagDeployed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Car Rental].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Car Rental]; otherwise, <c>false</c>.
        /// </value>
        public bool CarRental { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Child Seat In Car].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Child Seat In Car]; otherwise, <c>false</c>.
        /// </value>
        public bool ChildSeatInCar { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Child In Car].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Child In Car]; otherwise, <c>false</c>.
        /// </value>
        public bool ChildInCar { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Child Seat Damaged].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Child Seat Damaged]; otherwise, <c>false</c>.
        /// </value>
        public bool ChildSeatDamaged { get; set; }

        /// <summary>
        /// Gets or sets the Drivers Purpose Of Use code.
        /// </summary>
        /// <value>
        /// The Drivers Purpose Of Use code.
        /// </value>
        public Codes DriversPurposeOfUseCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [Drivers Permission To Use.
        /// </summary>
        /// <value>
        ///   <c>true</c> if [Drivers Permission To Use]; otherwise, <c>false</c>.
        /// </value>
        public bool DriversPermissionToUse { get; set; }
    }

}