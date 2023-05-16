using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.Scheduler.Ivans
{
    internal class IvansJson
    {
        public class NodeDetails
        {
            public AdjusterParty? AdjusterParty { get; set; }
            public ClaimAddress? ClaimAddress { get; set; }
            public ClaimNumberClass? Claimnumber { get; set; }
            public ClaimPaymentsList? ClaimPaymentsList { get; set; }
            public ClaimReportedDate? ClaimReportedDate { get; set; }
            public ClaimStatusCode? ClaimStatusCode { get; set; }
            public ClaimantPartiesList? ClaimantPartiesList { get; set; }
            public EventDescription? EventDescription { get; set; }
            public Insured? Insured { get; set; }
            public LitigationStatus? LitigationStatus { get; set; }
            public DateOfClaim? DateOfClaim { get; set; }
            public Note? Note { get; set; }
            public PolicyDetail? PolicyDetail { get; set; }
            public string? TransactionDt { get; set; }
            public ReserveAdj? ReserveAdj { get; set; }
            public TransactionDate? TransactionDate { get; set; }

        }
        public class ClaimNumberClass
        {
            public string? ClaimNumber { get; set; }
        }
        public class AdjusterParty
        {
            public List<AdjusterParties>? AdjusterParties { get; set; }
        }
        public class AdjusterParties
        {
            public AdjusterPartyInfo? AdjusterPartyInfo { get; set; }
            public GeneralPartyInfo? GeneralPartyInfo { get; set; }
            public Communication? Communication { get; set; }
            public Name? Name { get; set; }

        }
        public class AdjusterPartyInfo
        {
            public int AdjusterId { get; set; }
            public string? AssignedDt { get; set; }
        }

        public class ClaimPaymentsList
        {
            public List<ClaimPayments>? ClaimPayments { get; set; }
        }
        public class ClaimPayments
        {
            public Int64? CheckNumber { get; set; }
            public Payee? Payee { get; set; }

            public string? PaymentDesc { get; set; }
            public string? PaymentDt { get; set; }
            public string? PaymentTypeCd { get; set; }
            public double? TotalPaymentAmount { get; set; }

        }
        public class ClaimReportedDate
        {
            public string? ClaimReportedDt { get; set; }
        }

        public class ClaimStatusCode
        {
            public string? ClaimStatusCd { get; set; }
        }

        public class ClaimAddres
        {
            public ClaimAddress? ClaimAddress { get; set; }
        }
        public class ClaimAddress
        {
            public string? City { get; set; }
            public string? PostalCd { get; set; }
            public string? State { get; set; }
            public Street? Street { get; set; }

        }
        public class Payee
        {
            public Address? Address { get; set; }
            public Communication? Communication { get; set; }
            public Name? Name { get; set; }
        }
        public class ClaimantPartiesList
        {
            public List<ClaimantParties>? ClaimantParties { get; set; }
        }
        public class ClaimantParties
        {
            public ClaimsPartyInfo? ClaimsPartyInfo { get; set; }
            public GeneralPartyInfo? GeneralPartyInfo { get; set; }
            public Communication? Communication { get; set; }
            public Name? Name { get; set; }
        }

        public class ClaimsPartyInfo
        {
            public int? ClaimsPartyReferenceNumber { get; set; }
            public string? ClaimsPartyRoleCd { get; set; }
            public string? ReportedBy { get; set; }
            public string? ReportedDate { get; set; }

        }
        public class GeneralPartyInfo
        {
            public Address? Address { get; set; }
        }

        public class PhoneInfo
        {
            public string? CommunicationUseCd { get; set; }
            public string? PhoneNumber { get; set; }
            public string? PhoneTypeCd { get; set; }
        }
        public class EventDescription
        {
            public string? IncidentDescription { get; set; }
        }

        public class Insured
        {
            public Address? Address { get; set; }
            public Communication? Communication { get; set; }
            public Name? Name { get; set; }

        }
        public class Address
        {
            public string? City { get; set; }
            public string? PostalCd { get; set; }
            public string? State { get; set; }
            public Street? Street { get; set; }
        }
        public class Street
        {
            public string? Addr1 { get; set; }
            public string? Addr2 { get; set; }
            public string? Addr3 { get; set; }
            public string? Addr4 { get; set; }

        }
        public class Communication
        {
            public string? EmailAddress { get; set; }
            public List<PhoneInfo>? PhoneInfo { get; set; }
        }
        public class Name
        {
            public string? CommercialName { get; set; }
            public string? PersonalFirst { get; set; }
            public string? PersonalLast { get; set; }
            public string? PersonalOther { get; set; }
        }
        public class LitigationStatus
        {
            public string? LitigationStatusCd { get; set; }
        }
        public class DateOfClaim
        {
            public string? LossDt { get; set; }
        }
        public class Note
        {
            public string? Notes { get; set; }
        }

        public class PolicyDetail
        {
            public Policy? Policy { get; set; }
        }
        public class Policy
        {
            public string? BroadLOBCd { get; set; }
            public string? EffectiveDt { get; set; }
            public string? ExpirationDt { get; set; }
            public string? LobCd { get; set; }
            public string? NaicCd { get; set; }
            public string? PolicyNumber { get; set; }
        }
        public class ReserveAdj
        {
            public List<ReserveAdjustment>? ReserveAdjustment { get; set; }
        }
        public class ReserveAdjustment
        {
            public double ReserveAdjustmentAmount { get; set; }
            public string? ReserveAdjustmentDt { get; set; }
        }

        public class TransactionDate
        {
            public List<string>? TransactionDt { get; set; }

        }

    }
}
