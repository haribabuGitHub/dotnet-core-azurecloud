<?xml version='1.0'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:template match="/">
         

          <TABLE cellspacing="0" width="100%">            
               <TR >                
                <h5 id="DivHeader" class="header">            
					Policy Information
				</h5>    
              </TR>            
			<tr class="policyFont">
              <TD >
                <B>
                  Archive Ind:
                </B>
                <xsl:value-of select="//archiveInd"/>

                <BR></BR>

              </TD>              
              <TD >
                <B>
                  Archive Ind Specified:
                </B>
                <xsl:value-of select="//archiveIndSpecified"/>

                <BR></BR>
                
              </TD>
			  <TD >
                <B>
                  Face Amount:
                </B>
                <xsl:value-of select="//faceAmount"/>

                <BR></BR>

              </TD>
            </tr>
			<tr class="policyFont">              
              <TD >
                <B>
                  Face Amount Specified:
                </B>
                <xsl:value-of select="//faceAmountSpecified"/>

                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Issue Date: 
                </B>
                <xsl:value-of select="//issueDate"/>

                <BR></BR>
              </TD>
			  <TD >
                <B>
                  Issue Date Specified: 
                </B>
                <xsl:value-of select="//issueDateSpecified"/>

                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
                <td>
                  <B>
                    PolicyNumber: 
                  </B>
                    <xsl:value-of select="//policyNumber"/>
                  <BR></BR>
                </td> 
                <td>
                  <B>
                    PolicyStatus :
                  </B>
                  <xsl:value-of select="//policyStatus/description"/>				  
                  <BR></BR>
                </td>
				<td>
                <B>
                  Policy Effective Date: 
                </B>
                <xsl:value-of select="//EffectiveDt"/>
                <BR></BR>
              </td>
              </tr>  
			<TR class="policySubChild">                
                <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Company</h5>                                 
                </td>    
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//company/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//company/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//company/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Exit Code</h5>                                 
                </td>  
              </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//exitCode/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//exitCode/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//exitCode/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Issue State</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//issueState/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//issueState/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//issueState/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Status</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//policyStatus/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//policyStatus/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//policyStatus/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Product Sub Type</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//productSubType/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//productSubType/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//productSubType/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Product Type</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//productType/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//productType/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//productType/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Region</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//region/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//region/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//region/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Tax Qualification Code</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//taxQualificationCode/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//taxQualificationCode/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//taxQualificationCode/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Billing</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Billed Thru Date:
                </B>
                <xsl:value-of select="//policyBilling/billedThruDate"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Billed Thru Date Specified:
                </B>
                <xsl:value-of select="//policyBilling/billedThruDateSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Gross Annual Premium: 
                </B>
                <xsl:value-of select="//policyBilling/grossAnnualPremium"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Gross Annual Premium Specified: 
                </B>
                <xsl:value-of select="//policyBilling/grossAnnualPremiumSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Group Billing Number: 
                </B>
                <xsl:value-of select="//policyBilling/groupBillingNumber"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Last Premium Paid Date: 
                </B>
                <xsl:value-of select="//policyBilling/lastPremiumPaidDate"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Last Premium Paid Date Specified:
                </B>
                <xsl:value-of select="//policyBilling/lastPremiumPaidDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Premium Balance Due: 
                </B>
                <xsl:value-of select="//policyBilling/premiumBalanceDue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Premium Balance Due Specified: 
                </B>
                <xsl:value-of select="//policyBilling/premiumBalanceDueSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Premium Paid To Date:
                </B>
                <xsl:value-of select="//policyBilling/premiumPaidToDate"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Premium Paid To Date Specified: 
                </B>
                <xsl:value-of select="//policyBilling/premiumPaidToDateSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  No Billing Flag:
                </B>
                <xsl:value-of select="//policyBilling/noBillingFlag"/>
                <BR></BR>                
              </TD>
            </tr>			
			<tr class="policyFont">			
              <TD >
                <B>
                  Last Premium APL Flag:
                </B>
                <xsl:value-of select="//policyBilling/lastPremiumAPLFlag"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Last Premium Paid Amount Specified: 
                </B>
                <xsl:value-of select="//policyBilling/lastPremiumPaidAmountSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Suspense Amount: 
                </B>
                <xsl:value-of select="//policyBilling/suspenseAmount"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Suspense Amount Specified:
                </B>
                <xsl:value-of select="//policyBilling/suspenseAmountSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Grace Period Expire Date Specified:
                </B>
                <xsl:value-of select="//policyBilling/gracePeriodExpireDateSpecified"/>
                <BR></BR>                
              </TD>	
			  <TD >                
                <BR></BR>                
              </TD>				  
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Billing Form</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//policyBilling/billingForm/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//policyBilling/billingForm/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//policyBilling/billingForm/description"/>
                <BR></BR>                
              </TD>
			</tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Billing Status</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//policyBilling/billingStatus/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//policyBilling/billingStatus/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//policyBilling/billingStatus/description"/>
                <BR></BR>                
              </TD>
			</tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Mode</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Modal Premium:
                </B>
                <xsl:value-of select="//policyBilling/mode/modalPremium"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Modal Premium Specified:
                </B>
                <xsl:value-of select="//policyBilling/mode/modalPremiumSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Special Frequency: 
                </B>
                <xsl:value-of select="//policyBilling/mode/specialFrequency"/>
                <BR></BR>                
              </TD>
			</tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Billing Mode</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//mode/billingMode/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//mode/billingMode/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//mode/billingMode/description"/>
                <BR></BR>                
              </TD>
			</tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Fee</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Policy Fee: 
                </B>
                <xsl:value-of select="//policyFees/policyFee"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Policy Fee Specified: 
                </B>
                <xsl:value-of select="//policyFees/policyFeeSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Surrender Fee: 
                </B>
                <xsl:value-of select="//policyFees/surrenderFee"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
			  <TD colspan="3">
                <B>
                  Surrender Fee Specified:
                </B>
                <xsl:value-of select="//policyFees/surrenderFeeSpecified"/>
                <BR></BR>
              </TD> 
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Loan</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">			
              <TD >
                <B>
                  Effective Quote Date Specified: 
                </B>
                <xsl:value-of select="//policyLoan/effectiveQuoteDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Max Loan Available: 
                </B>
                <xsl:value-of select="//policyLoan/maxLoanAvailable"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Max Loan Available Specified: 
                </B>
                <xsl:value-of select="//policyLoan/maxLoanAvailableSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Net Amount At Risk Specified: 
                </B>
                <xsl:value-of select="//policyLoan/netAmountAtRiskSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Interest Charge Type: 
                </B>
                <xsl:value-of select="//policyLoan/interestChargeType"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Interest Rate:
                </B>
                <xsl:value-of select="//policyLoan/interestRate"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Interest Rate Specified: 
                </B>
                <xsl:value-of select="//policyLoan/interestRateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Loan Pay off Amount: 
                </B>
                <xsl:value-of select="//policyLoan/loanPayoffAmount"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Loan Pay off Amount Specified: 
                </B>
                <xsl:value-of select="//policyLoan/loanPayoffAmountSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Loan Pay off Date Specified: 
                </B>
                <xsl:value-of select="//policyLoan/loanPayoffDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Type: 
                </B>
                <xsl:value-of select="//policyLoan/type"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Out Standing Loan Amount Specified: 
                </B>
                <xsl:value-of select="//policyLoan/outstandingLoanAmountSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Loan Date Specified: 
                </B>
                <xsl:value-of select="//policyLoan/loanDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Loan Payment Amount: 
                </B>
                <xsl:value-of select="//policyLoan/loanPaymentAmount"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Loan Payment Amount Specified: 
                </B>
                <xsl:value-of select="//policyLoan/loanPaymentAmountSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Preferred Loan Balance: 
                </B>
                <xsl:value-of select="//policyLoan/preferredLoanBalance"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Preferred Loan Balance Specified: 
                </B>
                <xsl:value-of select="//policyLoan/preferredLoanBalanceSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Max Preferred Loan Amount: 
                </B>
                <xsl:value-of select="//policyLoan/maxPreferredLoanAmount"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD colspan="3">
                <B>
                  Max Preferred Loan Amount Specified: 
                </B>
                <xsl:value-of select="//policyLoan/maxPreferredLoanAmountSpecified"/>
                <BR></BR>
              </TD>   
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Values</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">		
              <TD >
                <B>
                  Fund Guaranteed Interest Rate: 
                </B>
                <xsl:value-of select="//policyValues/fundGuaranteedInterestRate"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Fund Guaranteed Interest Rate Specified:
                </B>
                <xsl:value-of select="//policyValues/fundGuaranteedInterestRateSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Fund Interest Rate: 
                </B>
                <xsl:value-of select="//policyValues/fundInterestRate"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Fund Interest Rate Specified: 
                </B>
                <xsl:value-of select="//policyValues/fundInterestRateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Gross Cash Value: 
                </B>
                <xsl:value-of select="//policyValues/grossCashValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Gross Cash Value Specified:
                </B>
                <xsl:value-of select="//policyValues/grossCashValueSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">			
              <TD >
                <B>
                  Surrender Value: 
                </B>
                <xsl:value-of select="//policyValues/surrenderValue"/>
                <BR></BR>
              </TD>              
              <TD colspan="3">
                <B>
                  Surrender Value Specified: 
                </B>
                <xsl:value-of select="//policyValues/surrenderValueSpecified"/>
                <BR></BR>                
              </TD>			 
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Options</h5>                                 
                </td>  
            </TR>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Death Benefit Option</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value:
				</B>				  
                <xsl:value-of select="//deathBenefitOption/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//deathBenefitOption/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//deathBenefitOption/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Non Forfeiture Option</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//nonForfeitureOption/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//nonForfeitureOption/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//nonForfeitureOption/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Activity</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Contract Activity Date Specified: 
                </B>
                <xsl:value-of select="//policyActivity/contractActivityDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Last Accounting Activity Date: 
                </B>
                <xsl:value-of select="//policyActivity/lastAccountingActivityDate"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Last Accounting Activity Date Specified: 
                </B>
                <xsl:value-of select="//policyActivity/lastAccountingActivityDateSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Restricted Code</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">		
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//restrictedCode/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//restrictedCode/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//restrictedCode/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr><td colspan="3" align="left"><h5 id="DivHeader" class="header ng-scope" width="100%">            
					Policy Entities							
    </h5><br/></td></tr> 				
			<xsl:for-each select="root/policyEntity">
			<TR class="policySubChild policyFont">                
               <td  colspan="3" align="left">    
                   <h5 class="fundsHead"><xsl:number level="any"/>. Policy Entity - <xsl:value-of select="id"/> </h5>                                 
               </td>  
            </TR>	
			<tr class="policyFont">			  
              <TD >
                <B>
                  Id: 
                </B>
                <xsl:value-of select="id"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Organization Entity: 
                </B>
                <xsl:value-of select="organizationEntity"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Beneficiary Type: 
                </B>
                <xsl:value-of select="beneficiaryType"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD colspan="3">
                <B>
                  Phone Number: 
                </B>
                <xsl:value-of select="phoneNumber"/>
                <BR></BR>
              </TD> 
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Role</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">		
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="role/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="role/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="role/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Person Entity</h5>                                 
                </td>  
            </TR>		
			<tr class="policyFont">		
              <TD >
                <B>
                  Title Prefix: 
                </B>
                <xsl:value-of select="personEntity/titlePrefix"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  First Name: 
                </B>
                <xsl:value-of select="personEntity/firstName"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Middle Name: 
                </B>
                <xsl:value-of select="personEntity/middleName"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont"> 
              <TD >
                <B>
                  Last Name: 
                </B>
                <xsl:value-of select="personEntity/lastName"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Title Suffix: 
                </B>
                <xsl:value-of select="personEntity/titleSuffix"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Birth Date: 
                </B>
                <xsl:value-of select="personEntity/birthDate"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont"> 
              <TD >
                <B>
                  Birth Date Specified:
                </B>
                <xsl:value-of select="personEntity/birthDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD colspan="3">
                <B>
                  Tax Id: 
                </B>
                <xsl:value-of select="personEntity/taxId"/>
                <BR></BR>                
              </TD>			  
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Gender</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="personEntity/gender/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="personEntity/gender/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="personEntity/gender/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Entity Address</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Effective Date Specified: 
                </B>
                <xsl:value-of select="entityAddress/effectiveDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Address Line 1: 
                </B>
                <xsl:value-of select="entityAddress/addressLine1"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Address Line 2:
                </B>
                <xsl:value-of select="entityAddress/addressLine2"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD >
                <B>
                  Address Line 3: 
                </B>
                <xsl:value-of select="entityAddress/addressLine3"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  City: 
                </B>
                <xsl:value-of select="entityAddress/city"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Country Name: 
                </B>
                <xsl:value-of select="entityAddress/countryName"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD colspan="3">
                <B>
                  Postal Code: 
                </B>
                <xsl:value-of select="entityAddress/postalCode"/>
                <BR></BR>
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Address Type</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="entityAddress/addressType/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="entityAddress/addressType/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="entityAddress/addressType/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">State</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="entityAddress/state/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="entityAddress/state/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="entityAddress/state/description"/>
                <BR></BR>                
              </TD>
            </tr>			
			</xsl:for-each>
			<tr><td colspan="3" align="left"><h5 id="DivHeader" class="header ng-scope">            
					Coverages					
    </h5><br/></td></tr> 	
			<xsl:for-each select="root/coverage">
			<TR class="policySubChild policyFont">                
                 <td  colspan="3" align="left">   
                    <h5 class="fundsHead"><xsl:number level="any"/>. Coverage - <xsl:value-of select="//coverage/planCode"/> </h5>                                 
                </td>  
            </TR>	
			<tr class="policyFont">
              <TD >
                <B>
                  Base Benefit Flag: 
                </B>
                <xsl:value-of select="//coverage/baseBenefitFlag"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Coverage Option: 
                </B>
                <xsl:value-of select="//coverage/coverageOption"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Plan Code:
                </B>
                <xsl:value-of select="//coverage/planCode"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD >
                <B>
                  Health Limit Code Specified: 
                </B>
                <xsl:value-of select="//coverage/healthLimitCodeSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Accident Elimination Period:
                </B>
                <xsl:value-of select="//coverage/accidentEliminationPeriod"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Sickness Elimination Period:
                </B>
                <xsl:value-of select="//coverage/sicknessEliminationPeriod"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD >
                <B>
                  Sickness Limit: 
                </B>
                <xsl:value-of select="//coverage/sicknessLimit"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Health Option: 
                </B>
                <xsl:value-of select="//coverage/healthOption"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Entity Refs: 
                </B>
                <xsl:value-of select="//coverage/entityRefs"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD >
                <B>
                  Cease Date: 
                </B>
                <xsl:value-of select="//coverage/ceaseDate"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Cease Date Specified: 
                </B>
                <xsl:value-of select="//coverage/ceaseDateSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Effective Date: 
                </B>
                <xsl:value-of select="//coverage/effectiveDate"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD >
                <B>
                  Effective Date Specified: 
                </B>
                <xsl:value-of select="//coverage/effectiveDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Issue Age:
                </B>
                <xsl:value-of select="//coverage/issueAge"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Issue Age Specified: 
                </B>
                <xsl:value-of select="//coverage/issueAgeSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Benefit Value</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Total Paid Up Adds:
                </B>
                <xsl:value-of select="//benefitValue/totalPaidUpAdds"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Total Paid Up Adds Specified: 
                </B>
                <xsl:value-of select="//benefitValue/totalPaidUpAddsSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Dividend Last Type: 
                </B>
                <xsl:value-of select="//benefitValue/dividendLastType"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Dividend Due Date Specified: 
                </B>
                <xsl:value-of select="//benefitValue/dividendDueDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Dividend Purchased Amount Specified: 
                </B>
                <xsl:value-of select="//benefitValue/dividendPurchasedAmountSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Dividend Last Amount Received Specified:
                </B>
                <xsl:value-of select="//benefitValue/dividendLastAmountReceivedSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Dividend Max Withdrawal Amount Specified: 
                </B>
                <xsl:value-of select="//benefitValue/dividendMaxWithdrawalAmountSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Dividend Interest Rate Specified:
                </B>
                <xsl:value-of select="//benefitValue/dividendInterestRateSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Last Dividend Credit Date Specified: 
                </B>
                <xsl:value-of select="//benefitValue/lastDividendCreditDateSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Accum Dividends: 
                </B>
                <xsl:value-of select="//benefitValue/accumDividends"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Accum Dividends Specified: 
                </B>
                <xsl:value-of select="//benefitValue/accumDividendsSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Number Of Units: 
                </B>
                <xsl:value-of select="//benefitValue/numberOfUnits"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Number Of Units Specified: 
                </B>
                <xsl:value-of select="//benefitValue/numberOfUnitsSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Specified Amount: 
                </B>
                <xsl:value-of select="//benefitValue/specifiedAmount"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Specified Amount Specified: 
                </B>
                <xsl:value-of select="//benefitValue/specifiedAmountSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Value Per Unit: 
                </B>
                <xsl:value-of select="//benefitValue/valuePerUnit"/>
                <BR></BR>
              </TD>              
              <TD colspan="3">
                <B>
                  Value Per Unit Specified: 
                </B>
                <xsl:value-of select="//benefitValue/valuePerUnitSpecified"/>
                <BR></BR>                
              </TD>			  
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Dividend Option</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//dividendOption/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//dividendOption/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//dividendOption/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Coverage Product</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//coverageProduct/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//coverageProduct/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//coverageProduct/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Coverage Status</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//coverageStatus/status/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//coverageStatus/status/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//coverageStatus/status/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Underwriting</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Flat Premium Amount: 
                </B>
                <xsl:value-of select="//underwriting/flatPremiumAmount"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Flat Premium Amount Specified: 
                </B>
                <xsl:value-of select="//underwriting/flatPremiumAmountSpecified"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Flat Premium Cease Date Specified: 
                </B>
                <xsl:value-of select="//underwriting/flatPremiumCeaseDateSpecified"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Table Rating</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//tableRating/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//tableRating/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//tableRating/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Underwriting Class Issued</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//underwritingClassIssued/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value:
                </B>
                <xsl:value-of select="//underwritingClassIssued/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//underwritingClassIssued/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Accident Limit</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//accidentLimit/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//accidentLimit/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//accidentLimit/description"/>
                <BR></BR>                
              </TD>
            </tr>
			</xsl:for-each>
			<tr><td colspan="3" align="left"><h5 id="DivHeader" class="header ng-scope">            
					Policy Agents					
    </h5><br/></td></tr>
	
			<xsl:for-each select="root/policyAgent">
			<TR class="policySubChild policyFont">                
                 <td  colspan="3" align="left">    
                    <h5 class="fundsHead"><xsl:number level="any"/>. Policy Agent - <xsl:value-of select="//policyAgent/agentNumber"/> </h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Agent Number: 
                </B>
                <xsl:value-of select="//policyAgent/agentNumber"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Agent Details: 
                </B>
                <xsl:value-of select="//policyAgent/agentDetails"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Commission Percentage: 
                </B>
                <xsl:value-of select="//policyAgent/commissionPercentage"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Commission Percentage Specified: 
                </B>
                <xsl:value-of select="//policyAgent/commissionPercentageSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Level Number: 
                </B>
                <xsl:value-of select="//policyAgent/levelNumber"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Legacy Id: 
                </B>
                <xsl:value-of select="//policyAgent/legacyId"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Elite Status:
                </B>
                <xsl:value-of select="//policyAgent/eliteStatus"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Agent Profile: 
                </B>
                <xsl:value-of select="//policyAgent/agentProfile"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Trail Commission: 
                </B>
                <xsl:value-of select="//policyAgent/trailCommission"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Region</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value:
                </B>
                <xsl:value-of select="//region/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//region/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//region/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Company</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//company/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//company/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description:
                </B>
                <xsl:value-of select="//company/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Agent Status</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">	
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//agentStatus/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//agentStatus/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//agentStatus/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Agency Details</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">		
              <TD >
                <B>
                  Tax Id: 
                </B>
                <xsl:value-of select="//agencyDetails/taxId"/>
                <BR></BR>
              </TD>              
              <TD colspan="3">
                <B>
                  Organization Name: 
                </B>
                <xsl:value-of select="//agencyDetails/organizationName"/>
                <BR></BR>                
              </TD>			  
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Policy Flags</h5>                                 
                </td>  
              </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Primary Producer Flag: 
                </B>
                <xsl:value-of select="//policyFlags/primaryProducerFlag"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Primary Servicing Agent Flag: 
                </B>
                <xsl:value-of select="//policyFlags/primaryServicingAgentFlag"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Servicing Agent Flag: 
                </B>
                <xsl:value-of select="//policyFlags/servicingAgentFlag"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">	
              <TD >
                <B>
                  Top Producer Flag: 
                </B>
                <xsl:value-of select="//policyFlags/topProducerFlag"/>
                <BR></BR>
              </TD>              
              <TD colspan="3">
                <B>
                  Writing Agent Flag: 
                </B>
                <xsl:value-of select="//policyFlags/writingAgentFlag"/>
                <BR></BR>                
              </TD>			 
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Agent Address</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Effective Date Specified: 
                </B>
                <xsl:value-of select="//agentAddress/effectiveDateSpecified"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Address Line 1: 
                </B>
                <xsl:value-of select="//agentAddress/addressLine1"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Address Line 2: 
                </B>
                <xsl:value-of select="//agentAddress/addressLine2"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD >
                <B>
                  Address Line 3: 
                </B>
                <xsl:value-of select="//agentAddress/addressLine3"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  City: 
                </B>
                <xsl:value-of select="//agentAddress/city"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Country Name: 
                </B>
                <xsl:value-of select="//agentAddress/countryName"/>
                <BR></BR>                
              </TD>
            </tr>
			<tr class="policyFont">
              <TD colspan="3">
                <B>
                  Postal Code: 
                </B>
                <xsl:value-of select="//agentAddress/postalCode"/>
                <BR></BR>
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">State</h5>                                 
                </td>  
            </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//state/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//state/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//state/description"/>
                <BR></BR>                
              </TD>
            </tr>
			<TR class="policySubChild">                
                 <td  colspan="3" align="left">                   
                       <i class="material-icons material-icons-right">casino</i>
                    <h5 class="fundsHead">Address Type</h5>                                 
                </td>  
              </TR>
			<tr class="policyFont">
              <TD >
                <B>
                  Internal Value: 
                </B>
                <xsl:value-of select="//addressType/internalValue"/>
                <BR></BR>
              </TD>              
              <TD >
                <B>
                  Host Value: 
                </B>
                <xsl:value-of select="//addressType/hostValue"/>
                <BR></BR>                
              </TD>
			  <TD >
                <B>
                  Description: 
                </B>
                <xsl:value-of select="//addressType/description"/>
                <BR></BR>                
              </TD>
            </tr>
			</xsl:for-each>			
          </TABLE>
        
     
  </xsl:template>
</xsl:stylesheet>
