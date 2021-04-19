<?xml version='1.0'?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:fn="http://www.w3.org/2005/xpath-functions">
  <xsl:template match="/">
    <FONT face="Ariel" size="2">
      <xsl:choose>
        <xsl:when test="normalize-space(/ACORD/ClaimsSvcRs/com.csc_PolicyUnitFetchRs/Policy/com.csc_IssueCd) = 'M'">
          <TABLE cellspacing="4" cellpadding="4" width="100%" >
            <TR bgcolor="#6fb3e7">
              <TD colspan="2">
                <B>Unit Information</B>
              </TD>
            </TR>
            <xsl:for-each select="//com.csc_InsuredNameIdInfo/ItemIdInfo/OtherIdentifier">
              <TR bgcolor="">
                <TD>
                  <B>
                    <xsl:value-of select="OtherIdTypeCd"/>
                  </B>
                </TD>
                <td>
                  <xsl:value-of select="OtherId"/>
                </td>
              </TR>
            </xsl:for-each>
            <TR bgcolor="">
              <TD >
                <B>Unit Premium....:</B>
              </TD>
              <TD >
                <xsl:value-of select="ACORD/ClaimsSvcRs/com.csc_PolicyUnitFetchRs/InsuredOrPrincipal/PremiumInfo/PremiumAmt"/>
              </TD>
            </TR>
          </TABLE>
        </xsl:when>
        <xsl:otherwise>
          <xsl:if test="//Unit/@code ='APV'">
            
            <TABLE cellspacing="4" cellpadding="4"  width="100%">

              <TR bgcolor="#6fb3e7">


                <td  colspan="2">

                  <B>
                    Vehicle Entry

                  </B>


                </td>

              </TR>
              <tr>
                <td>

                  <B>
                    <u>  Policy Status :  </u>
                  </B>
                  <xsl:value-of select="//com.csc_UnitStatus"/>

                </td>


              </tr>
              <TR >
                <TD >
                  <B>
                    <u> Insurance Line:   </u>
                  </B>
                  <xsl:value-of select="//VehInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_InsLineCd']/OtherId"/>

                </TD>

                <TD >
                  <B>
                    <u> Product:   </u>
                  </B>
                  <xsl:value-of select="//VehInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_Product']/OtherId"/>

                </TD>

              </TR>
              <tr>

                <TD >
                  <B>
                    <u> Unit:   </u>
                  </B>
                  <xsl:value-of select="//VehInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_UnitNumber']/OtherId"/>


                </TD>
                <TD >
                  <B>
                    <u> Unit Premium:   </u>
                  </B>
                  <xsl:value-of select="//PremiumInfo/PremiumAmt"/>

                </TD>

              </tr>
              <tr>
                <td>
                  <B>
                    <u> Rate State:   </u>
                  </B>
                  <xsl:value-of select="//VehInfo/ItemIdInfo/OtherIdentifier[OtherIdTypeCd='com.csc_RateState']/OtherId"/>
 
                </td>
                <TD >
                  <B>
                    <u> Territory :   </u>
                  </B>
                  <xsl:value-of select="//com.csc_Territory"/>
 
                </TD>

              </tr>
              <tr>


                <td>
                  <B>
                    <u> Vehicle Year :    </u>
                  </B>
                  <xsl:value-of select="//ModelYear"/>

                </td>
                <TD >
                  <B>
                    <u>Purchase Date :   </u>
                  </B>
                  <xsl:value-of select="//com.csc_PurchaseDt"/>

                </TD>
              </tr>
              <tr>
                <td>

                  <B>
                    <u> Serial/VIN:   </u>
                  </B>
                  <xsl:value-of select="//com.csc_VehicleIdentificationNumber"/>

                </td>

                <td>
                  <B>
                    <u>Make/Model:   </u>
                  </B>
                  <xsl:value-of select="//Model"/>

                </td>
              </tr>
              <tr>

                <td>
                  <B>
                    <u>Type Vehicle:   </u>
                  </B>
                  <xsl:value-of select="//com.csc_VehicleTypeCd"/>

                </td>

                <td>
                  <B>
                    <u> Cost New:    </u>
                  </B>
                  <xsl:value-of select="//com.csc_CostNewAmt"/>

                </td>
              </tr>
              <tr>


                <td>
                  <B>
                    <u> Vehicle Symbol :   </u>
                  </B>
                  <xsl:value-of select="//com.csc_VehicleSymbol"/>



                </td>


              </tr>

              <tr>

                <td>
                  <B>
                    <u>  Airbag Discount :     </u>
                  </B>
                  <xsl:value-of select="//com.csc_AirbagDiscount"/>

                </td>

                <td>
                  <B>
                    <u>  Anti-Lock Brakes:    </u>
                  </B>
                  <xsl:value-of select="//com.csc_AntiLockBrakes"/>

                </td>

              </tr>
              <tr>

                <td>
                  <B>
                    <u> Anti-Theft Indicator:    </u>
                  </B>
                  <xsl:value-of select="//com.csc_AntiTheftInd"/>

                </td>


              </tr>

              <tr>

                <td>
                  <B>
                    <u> Body Type :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_BodyType"/>

                </td>
                <td>
                  <B>
                    <u>  Daytime Running Lights:    </u>
                  </B>
                  <xsl:value-of select="//NumEmployees"/>

                </td>


              </tr>
              <tr>

                <td>
                  <B>
                    <u> Performance :    </u>
                  </B>
                  <xsl:value-of select="//TaxCodeInfo/TaxIdentity[TaxIdTypeCd='FEIN']/TaxId"/>


                </td>


              </tr>
              <tr>

                <td>
                  <B>
                    <u> Use Of Vehicle :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_VehicleUse/ActionCd"/>

                </td>

              </tr>
              <tr>

                <td>
                  <B>
                    <u> Miles To Work :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_MilesToWork"/>

                </td>

                <td>
                  <B>
                    <u> Days Per Week :   </u>
                  </B>
                  <xsl:value-of select="//com.csc_DaysPerWeek"/>

                </td>

              </tr>
              <tr>

                <td>
                  <B>
                    <u> Annual Miles :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_AnnualMiles"/>
                </td>
                <td>
                  <B>
                    <u>Driver Assigned :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_DriverAssigned"/>
                </td>
              </tr>
              <tr>

                <td>
                  <B>
                    <u> Primary Class :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_PrimaryClassCd"/>
                </td>
                <td>
                  <B>
                    <u> Secondary Class  :    </u>
                  </B>
                  <xsl:value-of select="//com.csc_SecondaryClassCd"/>
                </td>
              </tr>
            </TABLE>
            
          </xsl:if>

          <xsl:if test="//Unit/@code ='FIR'">
            
            <TABLE cellspacing="4" cellpadding="4"  width="100%">

              <TR bgcolor="#6fb3e7">


                <td  colspan="2">

                  <B>
                    Property Entry

                  </B>


                </td>

              </TR>
              
              <tr>
                <td>

                  <B>
                    <u>  Policy Status :  </u>
                  </B>
                
                  <xsl:value-of select="//com.csc_UnitStatus"/>

                </td>


              </tr>
              <TR >
                <TD >
                  <B>
                    <u> EffectiveDate:   </u>
                  </B>
                  <xsl:value-of select="//EffectiveDate"/>

                </TD>

                <TD >
                  <B>
                    <u> ExpiryDate:   </u>
                  </B>
                  <xsl:value-of select="//ExpiryDate"/>

                </TD>

              </TR>
			  <tr>

                <TD >
                  <B>
                    <u> Unit:   </u>
                  </B>
                   <xsl:value-of select="//Unit/@code"/> - 
					<xsl:value-of select="//Unit/@description"/>


                </TD>
                <TD >
                  <B>
                    <u> RiskAccumulationState:   </u>
                  </B>
                    <xsl:value-of select="//Unit/RiskAccumulationState/@code"/> - 
					<xsl:value-of select="//Unit/RiskAccumulationState/@description"/> 

                </TD>

              </tr>
              <tr>
                <td>
                  <B>
                    <u> RiskAccumulationLocality:   </u>
                  </B>
                  <xsl:value-of select="//Unit/RiskAccumulationLocality/@code"/> - 
					<xsl:value-of select="//Unit/RiskAccumulationLocality/@description"/> 


                </td>
                <TD >
                  <B>
                    <u> Register :   </u>
                  </B>
                  <xsl:value-of select="//Unit/Register/@code"/> - 
					<xsl:value-of select="//Unit/Register/@description"/> 

                </TD>

              </tr>
              <tr>


                <td>
                  <B>
                    <u> ProtectedBy :    </u>
                  </B>
                  <xsl:value-of select="//Unit/ProtectedBy/@code"/> - 
					<xsl:value-of select="//Unit/ProtectedBy/@description"/> 

                </td>
                <TD >
                  <B>
                    <u>OccupiedAs :   </u>
                  </B>
                  <xsl:value-of select="//Unit/OccupiedAs/@code"/> - 
					<xsl:value-of select="//Unit/OccupiedAs/@description"/> 

                </TD>
              </tr>
              <tr>
                <td>

                  <B>
                    <u> ConstructionType :   </u>
                  </B>
                  <xsl:value-of select="//Unit/ConstructionType/@code"/> - 
					<xsl:value-of select="//Unit/ConstructionType/@description"/> 

                </td>

                <td>
                  <B>
                    <u>GrossPremium :   </u>
                  </B>
                  <xsl:value-of select="//Unit/Coverages/Coverage/Premiums/Premium/GrossPremium"/>

                </td>
              </tr>
              <tr>

                <td>
                  <B>
                    <u>NetPremium :   </u>
                  </B>
                 <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/NetPremium"/>

                </td>

                <td>
                  <B>
                    <u> CalculationMethod:    </u>
                  </B>
                  <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/CalculationMethod"/>

                </td>
              </tr>
              <tr>


                <td>
                  <B>
                    <u> ExchangeRate :   </u>
                  </B>
                  <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/ExchangeRate"/>

                </td>


              </tr>

              <tr>

                <td>
                  <B>
                    <u>  GrossRetentionOrNetRetention :     </u>
                  </B>
                 <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/GrossRetentionOrNetRetention"/>

                </td>

                <td>
                  <B>
                    <u>  PremiumClass:    </u>
                  </B>
                  <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/PremiumClass"/>

                </td>

              </tr>
              

              <tr>

                <td>
                  <B>
                    <u>  OriginalCurrency :    </u>
                  </B>
                 <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/OriginalCurrency"/>

                </td>
                <td>
                  <B>
                    <u>  SubAccountCode :    </u>
                  </B>
                  <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/SubAccountCode"/>

                </td>


              </tr>
              <tr>

                <td>
                  <B>
                    <u> TotalCommissionAnnual :    </u>
                  </B>
                 <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/TotalCommissionAnnual"/>

                </td>
				<td>
                  <B>
                    <u> TemporaryOrPermanentChange :    </u>
                  </B>
                  <xsl:value-of select="//Coverages/Coverage/Premiums/Premium/TemporaryOrPermanentChange"/>

                </td>

              </tr>
              
              
             
            </TABLE>
            
          </xsl:if>

  
        </xsl:otherwise>
      </xsl:choose>




    </FONT>

  </xsl:template>
  
</xsl:stylesheet>
