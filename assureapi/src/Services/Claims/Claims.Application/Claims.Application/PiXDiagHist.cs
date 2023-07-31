namespace Claims.Application
{
    using Claims.Models;

    public class PiXDiagHist
    {
        /// <summary>
        /// Gets or sets the pi x diagrow identifier.
        /// </summary>
        /// <value>The pi x diagrow identifier.</value>
        public int PixDiagrowId { get; set; }
        /// <summary>
        /// Gets or sets the pi row identifier.
        /// </summary>
        /// <value>The pi row identifier.</value>
        public int PiRowId { get; set; }
        /// <summary>
        /// Gets or sets the diagnosis code.
        /// </summary>
        /// <value>The diagnosis code.</value>
        public Codes DiagnosisCode { get; set; }
        /// <summary>
        /// Gets or sets the date changed.
        /// </summary>
        /// <value>The date changed.</value>
        public string DateChanged { get; set; }
        /// <summary>
        /// Gets or sets the CHGD by user.
        /// </summary>
        /// <value>The CHGD by user.</value>
        public string ChgdByUser { get; set; }
        /// <summary>
        /// Gets or sets the approved by user.
        /// </summary>
        /// <value>The approved by user.</value>
        public string ApprovedByUser { get; set; }
        /// <summary>
        /// Gets or sets the reason.
        /// </summary>
        /// <value>The reason.</value>
        public string Reason { get; set; }
        /// <summary>
        /// Gets or sets the dis mda identifier.
        /// </summary>
        /// <value>The dis mda identifier.</value>
        public int DisMdaId { get; set; }
        /// <summary>
        /// Gets or sets the dis mda topic.
        /// </summary>
        /// <value>The dis mda topic.</value>
        public string DisMdaTopic { get; set; }
        /// <summary>
        /// Gets or sets the dis guideline identifier.
        /// </summary>
        /// <value>The dis guideline identifier.</value>
        public int DisGuidelineId { get; set; }
        /// <summary>
        /// Gets or sets the dis factor.
        /// </summary>
        /// <value>The dis factor.</value>
        public string DisFactor { get; set; }
        /// <summary>
        /// Gets or sets the dis map identifier.
        /// </summary>
        /// <value>The dis map identifier.</value>
        public int DisMapId { get; set; }
        /// <summary>
        /// Gets or sets the minimum duration of the dis.
        /// </summary>
        /// <value>The minimum duration of the dis.</value>
        public int DisMinDuration { get; set; }
        /// <summary>
        /// Gets or sets the duration of the dis opt.
        /// </summary>
        /// <value>The duration of the dis opt.</value>
        public int DisOptDuration { get; set; }
        /// <summary>
        /// Gets or sets the maximum duration of the dis.
        /// </summary>
        /// <value>The maximum duration of the dis.</value>
        public int DisMaxDuration { get; set; }
        /// <summary>
        /// Gets or sets the risk score of the dis.
        /// </summary>
        /// <value>The risk score of the dis.</value>
        public double DisRiskScore { get; set; }
        /// <summary>
        /// Gets or sets the is ic D10.
        /// </summary>
        /// <value>The is ic D10.</value>
        public int IsicD10 { get; set; }

        /// <summary>
        /// Gets or sets the is V Codes
        /// </summary>
        /// <value>The is V Codes</value>
        public int IsvCodes { get; set; }//nagarwal42 RMA-42769
    }
}