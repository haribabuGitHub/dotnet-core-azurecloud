// <copyright file="ImportToolsPaymentTab.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using System.Collections.Generic;

namespace Utilities.Application.Models.TaskManager
{
    public class ImportToolsPaymentTab
    {
        public Codes BankAccount { get; set; }
        public bool BypassSupervisoryApproval { get; set; }
        public bool AllowDuplicatePayments { get; set; }
        public string MatchClaimantBy { get; set; }
        public bool NewReserve { get; set; }
        public List<IDictionary<string, object>> MatchClaimantByList { get; set; }
        public bool ImportReason { get; set; }
        public bool ImportMedicalData { get; set; }
        public bool ImportPrintedChecks { get; set; }
        public bool ImportProviderInvNumber { get; set; }
        public bool QueuedPayments { get; set; }
        public Codes DistributionTypeCode { get; set; }
        public bool UseImportPayeeInfoForPayment { get; set; }
        public bool UseFeePayments { get; set; }
        public List<Codes> JurisdictionalMedicalReserve { get; set; }
        public List<Codes> JurisdictionalOtherReserve { get; set; }
        public bool SetEnclosureFlagforFeePayments { get; set; }
        public string MedTransactionType { get; set; }
        public List<IDictionary<string, object>> MedicalReserveList { get; set; }
        public string MedPaymentDate { get; set; }
        public Codes MedPaymentDateList { get; set; }
        public string MedIdentifier { get; set; }
        public bool MedPrintedStatus { get; set; }
        public string OthTransactionType { get; set; }
        public List<IDictionary<string, object>> OtherReserveList { get; set; }
        public string OthPaymentDate { get; set; }
        public Codes OthPaymentDateList { get; set; }
        public string OthIdentifier { get; set; }
        public bool OthPrintedStatus { get; set; }

    }
}
