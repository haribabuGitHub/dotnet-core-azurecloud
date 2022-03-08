namespace Claims.Scheduler.DA1099
{
    using Claims.Schduler.DaLegacyCommon;
    using Microsoft.Extensions.Configuration;
    using System;

    public class Da1099Job : DIJobBase
    {
        public Da1099Job(string moduleName, Microsoft.Extensions.Logging.ILogger jobLogger) : base(moduleName, jobLogger)
        {

        }

        public override void ExecuteJob(IConfiguration configuration)
        {
            try
            {
                // Create the Soap Request
                string sSoapRequest = CreateSoapRequest();
                JobResponse = DIServiceWrapper.CallService(sSoapRequest, Jobname, JobTypes.Ten99, configuration);
            }
            catch (Exception)
            {
                //DIBase.ErrorMessage = "Failed to execute Job. (" + e.Message + ")" + " " + "at line" + " " + DIBase.GetLineNumber(e);
                //DIBase.ExitCode = JobStatus.JOB_FAILED;
            }
        }

        /// <summary>
        /// Create the Soap request for calling the job at run time.
        /// If the application is on cloud then we will add _ClientId_ in place of placeholder, whereas if it is non cloud then we will replace it with  blank
        /// </summary>
        /// <returns>The Soap Request which will act as parameter for the request to execute the job</returns>
        private string CreateSoapRequest()
        {
            string sSoapRequest = string.Format(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ser=""http://www.businessobjects.com/DataServices/ServerX.xsd"">
                                                    <soapenv:Header/>
                                                    <soapenv:Body>
                                                        <ser:{0}_GlobalVariables>
                                                            <gOrgLevel></gOrgLevel>
<gFromDate></gFromDate>
<gToDate></gToDate>
<gRollUp></gRollUp>
<gCheckBankAcc></gCheckBankAcc>
<gCheckPaidLimit></gCheckPaidLimit>
<gRM1099Flag></gRM1099Flag>
<gExcDelEntities></gExcDelEntities>
<gPaymentsOnly></gPaymentsOnly>
<gExcPaymentsToOrgHier></gExcPaymentsToOrgHier>
<gExcludeClaimants></gExcludeClaimants>
<gExportSpecificBankAcc></gExportSpecificBankAcc>
<gTransTypesBox13></gTransTypesBox13>
<gTransTypesBox14></gTransTypesBox14>
<gLineOfBusCode></gLineOfBusCode>
<gReserveTypes></gReserveTypes>
<gTransactionTypes></gTransactionTypes>
<gFileDirectory>{1}</gFileDirectory>
<gIncludeEntityID></gIncludeEntityID>
<gJobId>{2}</gJobId>
<gPayee_File_Name></gPayee_File_Name>
<gPayer_File_Name></gPayer_File_Name>
<gData_File_Name></gData_File_Name>
<gLog_File_Name></gLog_File_Name>
<gBankAccounts></gBankAccounts>
<gPayersToExport></gPayersToExport>
<gOptionSet_Id>{3}</gOptionSet_Id>
<gExportPaymentsWithoutClaim></gExportPaymentsWithoutClaim>
<gMedicalReserveTypeBox6></gMedicalReserveTypeBox6>
<gUse_Double_Quotes></gUse_Double_Quotes>
<gQuotes></gQuotes>
<x></x>
<gIgnoreTaxIdErrors></gIgnoreTaxIdErrors>
<gExportAllPymts></gExportAllPymts>
<gExportError></gExportError>
<gS3FileLocationFlag>{4}</gS3FileLocationFlag>

                                                        </ser:{0}_GlobalVariables>
                                                    </soapenv:Body>
                                                </soapenv:Envelope>",
                                             Jobname, GetPathForJobServer().Replace("\\", "\\\\"), JobId.ToString(), Optionset.ToString(), FileLocation);

            return sSoapRequest;

        }
    }
}