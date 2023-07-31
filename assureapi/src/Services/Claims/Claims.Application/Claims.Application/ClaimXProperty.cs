namespace Claims.Application
{
    using Claims.Models;
    public class ClaimXProperty : ViewModel
    {
        /// <summary>
        /// Gets or sets the addr1.
        /// </summary>
        /// <value>
        /// The addr1.
        /// </value>
        public string Addr1 { get; set; }

        /// <summary>
        /// Gets or sets the addr2.
        /// </summary>
        /// <value>
        /// The addr2.
        /// </value>
        public string Addr2 { get; set; }

        /// <summary>
        /// Gets or sets the addr3.
        /// </summary>
        /// <value>
        /// The addr3.
        /// </value>
        public string Addr3 { get; set; }

        /// <summary>
        /// Gets or sets the addr4.
        /// </summary>
        /// <value>
        /// The addr4.
        /// </value>
        public string Addr4 { get; set; }

        /// <summary>
        /// Gets or sets the appraisal source code.
        /// </summary>
        /// <value>
        /// The appraisal source code.
        /// </value>
        public Codes AppraisalSourceCode { get; set; }

        /// <summary>
        /// Gets or sets the appraised date.
        /// </summary>
        /// <value>
        /// The appraised date.
        /// </value>
        [DataType(DataType.Date)]
        public string AppraisedDate { get; set; }

        /// <summary>
        /// Gets or sets the appraised value.
        /// </summary>
        /// <value>
        /// The appraised value.
        /// </value>
        public double AppraisedValue { get; set; }

        /// <summary>
        /// Gets or sets the average height of the story.
        /// </summary>
        /// <value>
        /// The average height of the story.
        /// </value>
        public double AvgStoryHeight { get; set; }

        /// <summary>
        /// Gets or sets the category code.
        /// </summary>
        /// <value>
        /// The category code.
        /// </value>
        public Codes CategoryCode { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the class of construction.
        /// </summary>
        /// <value>
        /// The class of construction.
        /// </value>
        public Codes ClassOfConstruction { get; set; }

        /// <summary>
        /// Gets or sets the cooling system code.
        /// </summary>
        /// <value>
        /// The cooling system code.
        /// </value>
        public Codes CoolingSysCode { get; set; }

        /// <summary>
        /// Gets or sets the country code.
        /// </summary>
        /// <value>
        /// The country code.
        /// </value>
        public Codes CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the earthquake zone code.
        /// </summary>
        /// <value>
        /// The earthquake zone code.
        /// </value>
        public Codes EarthquakeZoneCode { get; set; }

        /// <summary>
        /// Gets or sets the entry alarm code.
        /// </summary>
        /// <value>
        /// The entry alarm code.
        /// </value>
        public Codes EntryAlarmCode { get; set; }

        /// <summary>
        /// Gets or sets the fire alarm code.
        /// </summary>
        /// <value>
        /// The fire alarm code.
        /// </value>
        public Codes FireAlarmCode { get; set; }

        /// <summary>
        /// Gets or sets the flood zone cert code.
        /// </summary>
        /// <value>
        /// The flood zone cert code.
        /// </value>
        public Codes FloodZoneCertCode { get; set; }

        /// <summary>
        /// Gets or sets the glass strength code.
        /// </summary>
        /// <value>
        /// The glass strength code.
        /// </value>
        public Codes GlassStrengthCode { get; set; }

        /// <summary>
        /// Gets or sets the GPS altitude.
        /// </summary>
        /// <value>
        /// The GPS altitude.
        /// </value>
        public double GPSAltitude { get; set; }

        /// <summary>
        /// Gets or sets the GPS latitude.
        /// </summary>
        /// <value>
        /// The GPS latitude.
        /// </value>
        public double GPSLatitude { get; set; }

        /// <summary>
        /// Gets or sets the GPS longitude.
        /// </summary>
        /// <value>
        /// The GPS longitude.
        /// </value>
        public double GPSLongitude { get; set; }

        /// <summary>
        /// Gets or sets the heating system code.
        /// </summary>
        /// <value>
        /// The heating system code.
        /// </value>
        public Codes HeatingSysCode { get; set; }

        /// <summary>
        /// Gets or sets the land value.
        /// </summary>
        /// <value>
        /// The land value.
        /// </value>
        public double LandValue { get; set; }

        /// <summary>
        /// Gets or sets the no of stories.
        /// </summary>
        /// <value>
        /// The no of stories.
        /// </value>
        public int NoOfStories { get; set; }

        /// <summary>
        /// Gets or sets the pin.
        /// </summary>
        /// <value>
        /// The pin.
        /// </value>
        public string Pin { get; set; }

        /// <summary>
        /// Gets or sets the plot plans code.
        /// </summary>
        /// <value>
        /// The plot plans code.
        /// </value>
        public Codes PlotPlansCode { get; set; }

        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public Lookups PropertyID { get; set; }

        /// <summary>
        /// Gets or sets the property row identifier.
        /// </summary>
        /// <value>
        /// The property row identifier.
        /// </value>
        public int PropRowID { get; set; }
        /// <summary>
        /// Gets or sets the replacement value.
        /// </summary>
        /// <value>
        /// The replacement value.
        /// </value>
        public double ReplacementValue { get; set; }

        /// <summary>
        /// Gets or sets the roof anchoring code.
        /// </summary>
        /// <value>
        /// The roof anchoring code.
        /// </value>
        public Codes RoofAnchoringCode { get; set; }

        /// <summary>
        /// Gets or sets the roof construction code.
        /// </summary>
        /// <value>
        /// The roof construction code.
        /// </value>
        public Codes RoofConstructionCode { get; set; }

        /// <summary>
        /// Gets or sets the sprinklers code.
        /// </summary>
        /// <value>
        /// The sprinklers code.
        /// </value>
        public Codes SprinklersCode { get; set; }

        /// <summary>
        /// Gets or sets the square footage.
        /// </summary>
        /// <value>
        /// The square footage.
        /// </value>
        public double SquareFootage { get; set; }

        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        public Codes StateId { get; set; }
        /// <summary>
        /// Gets or sets the territory code.
        /// </summary>
        /// <value>
        /// The territory code.
        /// </value>
        public Codes TerritoryCode { get; set; }

        /// <summary>
        /// Gets or sets the wall construction code.
        /// </summary>
        /// <value>
        /// The wall construction code.
        /// </value>
        public Codes WallConstructionCode { get; set; }

        /// <summary>
        /// Gets or sets the year of construction.
        /// </summary>
        /// <value>
        /// The year of construction.
        /// </value>
        public int YearOfConstruction { get; set; }

        /// <summary>
        /// Gets or sets the zip code.
        /// </summary>
        /// <value>
        /// The zip code.
        /// </value>
        public string ZipCode { get; set; }
    }
}