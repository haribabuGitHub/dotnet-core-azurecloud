<?xml version='1.0'?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:fn="http://www.w3.org/2005/xpath-functions">
  <xsl:template match="/">
    <FONT face="Ariel" size="2">
      <xsl:choose>
        <xsl:when test="normalize-space(//com.csc_IssueCd) = 'M'">
          <TABLE cellspacing="4" cellpadding="4" width="100%" >
            <TR bgcolor="#6fb3e7">
              <TD colspan="2">
                <B>Policy Coverage Detail</B>
              </TD>
            </TR>
            <TR >


              <TD >
                <B>
                  <u> Coverage Effective Date:   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/Coverage/EffectiveDt"/>
                <xsl:value-of select="'   '"/>

              </TD>
              <TD >
                <B>
                  <u> Coverage Expiry Date:   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/Coverage/ExpirationDt"/>


              </TD>
            </TR>
            <tr>


              <TD >
                <B>
                  <u> Transaction Date:   </u>
                </B>
                <xsl:value-of select="//com.csc_TrxnDt"/>

              </TD>
              <td>
                <B>
                  <u> Entry Date:   </u>
                </B>
                <xsl:value-of select="//com.csc_ManualEntryInd"/>


              </td>
            </tr>
            <tr>

              <TD >
                <B>
                  <u>Retro Date :   </u>
                </B>
                <xsl:value-of select="//com.csc_RetroDt"/>



              </TD>
              <TD >
                <B>
                  <u> Extend Date :   </u>
                </B>
                <xsl:value-of select="//com.csc_ExtendDt"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> Accounting Date :   </u>
                </B>
                <xsl:value-of select="//  com.csc_AcctDt"/>



              </TD>

              <TD >
                <B>
                  <u> Product Line :   </u>
                </B>
                <xsl:value-of select="//com.csc_ProductLine"/>



              </TD>


            </tr>
            <tr>
              <TD >
                <B>
                  <u> Audit Frequency :   </u>
                </B>
                <xsl:value-of select="//com.csc_AuditFrequency"/>



              </TD>
              <TD >
                <B>
                  <u> Annual Statement :   </u>
                </B>
                <xsl:value-of select="//com.csc_AnnualStatement"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> Audit Frequency :   </u>
                </B>
                <xsl:value-of select="//com.csc_AuditFrequency"/>



              </TD>
              <TD >
                <B>
                  <u> State :   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_RateState']/OtherId"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> Audit Frequency :   </u>
                </B>
                <xsl:value-of select="//com.csc_AuditFrequency"/>



              </TD>
              <TD >
                <B>
                  <u> State :   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_RateState']/OtherId"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> Territory :   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/Coverage/TerritoryCd"/>



              </TD>
              <TD >
                <B>
                  <u> Tax Location :   </u>
                </B>
                <xsl:value-of select="//com.csc_TaxLoc"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> SubLine :   </u>
                </B>
                <xsl:value-of select="//com.csc_Subline"/>



              </TD>
              <TD >
                <B>
                  <u> Class :   </u>
                </B>
                <xsl:value-of select="//com.csc_ClassCd"/>

                <xsl:value-of select="'  '"/>
                <xsl:value-of select="//com.csc_ClassDesc"/>


              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> Coverage :   </u>
                </B>
                <xsl:value-of select="//Coverage/CoverageCd"/>
                <xsl:value-of select="'  '"/>
                <xsl:value-of select="//CoverageDesc"/>


              </TD>
              <TD >
                <B>
                  <u> Commission :   </u>
                </B>
                <xsl:value-of select="//com.csc_Commission"/>


              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u> Exposure :   </u>
                </B>
                <xsl:value-of select="//com.csc_Exposure"/>

              </TD>
              <TD >
                <B>
                  <u> Occurence Limit :   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/Limit[LimitAppliesToCd='OccurenceLimit']/Amt"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u>Aggregate Limit :   </u>
                </B>
                <xsl:value-of select="//com.csc_CoverageLossInfo/Limit[LimitAppliesToCd='AggregateLimit']/Amt"/>

              </TD>
              <TD >
                <B>
                  <u> Deductible:   </u>
                </B>
                <xsl:value-of select="//Deductible/FormatCurrencyAmt/Amt"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u>Full Term Premium:   </u>
                </B>
                <xsl:value-of select="//CurrentTermAmt"/>

              </TD>
              <TD >
                <B>
                  <u> Original Premium:   </u>
                </B>
                <xsl:value-of select="//com.csc_OriginalPremium"/>



              </TD>

            </tr>
            <tr>
              <TD >
                <B>
                  <u>Written Premium:   </u>
                </B>
                <xsl:value-of select="//com.csc_WrittenPremium"/>

              </TD>
              <TD >
                <B>
                  <u>Total Premium:   </u>
                </B>
                <xsl:value-of select="//com.csc_TotalPremium"/>



              </TD>

            </tr>
            <tr>
              <td>
                <B>
                  <U> Annual Statement :  </U>
                </B>
                <xsl:value-of select="//com.csc_AnnualStatement"/>
              </td>
              <td>
                <B>
                  <U> Product Line : </U>
                </B>
                <xsl:value-of select="//com.csc_ProductLine"/>
              </td>
            </tr>
            <!--Ankit Start : Worked on MITS - 34333-->
            <TR>
              <TD>
                <B>
                  <u> Sub Line : </u>
                </B>
                <xsl:value-of select="//com.csc_Subline"/>
                <xsl:value-of select="'   '"/>
                <xsl:value-of select="//com.csc_SublineDesc"/>
              </TD>
	<!--Nitin Goel Start : Worked on MITS - Class Code for GC, MITS 36753,07/14/2014-->
	       <TD >
                  <B>
                    <u> Class Code:   </u>
                  </B>
                  <xsl:value-of select="//com.csc_ClassCd"/>
                  <xsl:value-of select="'   '"/>
                  <xsl:value-of select="//com.csc_ClassDesc"/>


                </TD>
		<!--Nitin End-->
            </TR>
            <!--Ankit End-->
          </TABLE>


        </xsl:when>
        <xsl:otherwise>
          
       
          <xsl:if test="contains(//CoverageType/CoverType/@code,'APV')">
            <TABLE cellspacing="4" cellpadding="4"  width="100%">
              <TR bgcolor="#6fb3e7">
                <TD colspan="2">
                  <B>Policy Coverage Detail</B>
                </TD>
              </TR>
              <tr>
                <td>

                  <B>
                    <u>  Policy Status :  </u>
                  </B>
                  <xsl:value-of select="//com.csc_RecordStatus"/>

                </td>

                <TD >
                  <B>
                    <u> Unit:   </u>
                  </B>
                  <xsl:value-of select="//com.csc_CoverageLossInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_UnitNum']/OtherId"/>

                </TD>
              </tr>
              <TR >


                <TD >
                  <B>
                    <u> Coverage:   </u>
                  </B>
                  <xsl:value-of select="//com.csc_CoverageLossInfo/Coverage/CoverageCd"/>
                  <xsl:value-of select="'   '"/>
                  <xsl:value-of select="//com.csc_CoverageLossInfo/Coverage/CoverageDesc"/>


                </TD>
                <TD >
                  <B>
                    <u> Limit:   </u>
                  </B>
                  <xsl:value-of select="//Coverage/Limit/FormatCurrencyAmt/Amt"/>


                </TD>
              </TR>
              <tr>


                <TD >
                  <B>
                    <u> Deductible:   </u>
                  </B>
                  <xsl:value-of select="//Coverage/Deductible/FormatCurrencyAmt/Amt"/>

                </TD>
                <td>
                  <B>
                    <u> Exposure:   </u>
                  </B>
                  <xsl:value-of select="//Coverage/com.csc_Exposure"/>


                </td>
              </tr>
              <tr>

                <TD >
                  <B>
                    <u> RateBook :   </u>
                  </B>
                  <xsl:value-of select="//com.csc_RateBook"/>



                </TD>
                <TD >
                  <B>
                    <u> Premium :   </u>
                  </B>
                  <xsl:value-of select="//CurrentTermAmt"/>
                </TD>

              </tr>
              <tr>
                <td>
                  <B>
                    <U> Annual Statement :  </U>
                  </B>
                  <xsl:value-of select="//com.csc_AnnualStatement"/>
                </td>
                <td>
                  <B>
                    <U> Product Line : </U>
                  </B>
                  <xsl:value-of select="//com.csc_ProductLine"/>
                </td>
              </tr>
              <!--Ankit Start : Worked on MITS - 34333-->
              <TR>
                <TD>
                  <B>
                    <u> Sub Line : </u>
                  </B>
                  <xsl:value-of select="//com.csc_Subline"/>
                  <xsl:value-of select="'   '"/>
                  <xsl:value-of select="//com.csc_SublineDesc"/>
                </TD>
		<!--Nitin Goel Start : Worked on MITS - Class Code for GC, MITS 36753,07/14/2014-->
	       <TD >
                  <B>
                    <u> Class Code:   </u>
                  </B>
                  <xsl:value-of select="//com.csc_ClassCd"/>
                  <xsl:value-of select="'   '"/>
                  <xsl:value-of select="//com.csc_ClassDesc"/>


                </TD>
		<!--Nitin End-->
              </TR>
              <!--Ankit End-->
            </TABLE>
          </xsl:if>


          <xsl:if test="contains(//CoverageType/CoverType/@code,'FIR')">
            <TABLE cellspacing="4" cellpadding="4"  width="100%">
              <TR bgcolor="#6fb3e7">
                <TD colspan="2">
                  <B>Policy Coverage Detail</B>
                </TD>
              </TR>
              <tr>
                <td>

                  <B>
                    <u>  Policy Status :  </u>
                  </B>
                  <xsl:value-of select="//com.csc_RecordStatus"/>

                </td>

                <TD >
                  <B>
                    <u> CoverType:   </u>
                  </B>
					<xsl:value-of select="//CoverageType/CoverType/@code"/> - 
					<xsl:value-of select="//CoverageType/CoverType/@description"/>

                </TD>
              </tr>
              <TR >


                <TD >
                  <B>
                    <u> Coverage:   </u>
                  </B>
                   


                </TD>

              </TR>
              <tr>

                <TD >
                  <B>
                    <u> SumInsured :   </u>
                  </B>
                  <xsl:value-of select="//LimitSumInsured/SumInsured"/>



                </TD>
                <TD >
                  <B>
                    <u> GrossPremium :   </u>
                  </B>
                  <xsl:value-of select="//Premiums/Premium/GrossPremium"/>



                </TD>

              </tr>
              <tr>

                <TD >
                  <B>
                    <u> NetPremium :   </u>
                  </B>
                  <xsl:value-of select="//Premiums/Premium/NetPremium"/>



                </TD>
                <TD >
                  <B>
                    <u> ExchangeRate :   </u>
                  </B>
                   <xsl:value-of select="//Premiums/Premium/ExchangeRate"/>


                </TD>

              </tr>
              <tr>

                <TD >
                  <B>
                    <u> GrossRetentionOrNetRetention :   </u>
                  </B>
                   <xsl:value-of select="//Premiums/Premium/GrossRetentionOrNetRetention"/>



                </TD>
                <TD >
                  <B>
                    <u> OriginalCurrency  :   </u>
                  </B>
                   <xsl:value-of select="//Premiums/Premium/OriginalCurrency"/>

                </TD>

              </tr>
              <tr>
                <td>
                  <B>
                    <U> SubAccountCode :  </U>
                  </B>
                  <xsl:value-of select="//Premiums/Premium/SubAccountCode"/>
                </td>
                <td>
                  <B>
                    <U> SubAccountType: </U>
                  </B>
                  <xsl:value-of select="//Premiums/Premium/SubAccountType"/>
                </td>
              </tr>
              <!--Ankit Start : Worked on MITS - 34333-->
              <TR>
                <TD>
                  <B>
                    <u> TotalCommissionAnnual : </u>
                  </B>
                   <xsl:value-of select="//Premiums/Premium/TotalCommissionAnnual"/>
                </TD>
		<!--Nitin Goel Start : Worked on MITS - Class Code for GC, MITS 36753,07/14/2014-->
	       <TD >
                  <B>
                    <u> TotalCommissionExtra:   </u>
                  </B>
                    <xsl:value-of select="//Premiums/Premium/TotalCommissionExtra"/>


                </TD>
		<!--Nitin End-->
              </TR>
              <!--Ankit End-->
            </TABLE>
          </xsl:if>
          
     
        </xsl:otherwise>
      </xsl:choose>




    </FONT>

  </xsl:template>

</xsl:stylesheet>
