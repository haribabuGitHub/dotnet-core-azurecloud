<?xml version='1.0'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:template match="/">
          <FONT face="Ariel" size="2">

          <TABLE cellspacing="0"  width="100%">
            <colgroup>
              <col width ="40%" />
              <col width ="20%" />
              <col width ="40%" />
            </colgroup>
              <TR bgcolor="#6fb3e7" >

                
                <td bgcolor="#6fb3e7" colspan="3" align="center">
                   <FONT face="Ariel" size="4">
                     <B>
                       Policy Information

                     </B>
                   </FONT>
                 
                </td>
                
              
              </TR>
            <BR></BR>
              <TR >
                <TD >
                  <B>
                    <u>Number: </u>
                  </B>
                    <xsl:value-of select="Policy/@number"/>
                  <BR></BR>
                </TD>
           
                <TD >

                </TD>

                <td>

                  <B>
                    <u>  PolicyType :</u>
                  </B> 
					<xsl:value-of select="//PolicyType/@code"/> - 
					<xsl:value-of select="//PolicyType/@description"/>
                  <BR></BR>

                </td>
              </TR>
            <tr>

              <TD >
                <B>
                  <u>PolicyStatus: </u>
                </B>
				 <xsl:value-of select="//PolicyStatus/@code"/> - 
                <xsl:value-of select="//PolicyStatus/@description"/>

                <BR></BR>

              </TD>
              <td></td>
              <TD >
                <B>
                  <u>ServiceBranch: </u>
                </B>
				<xsl:value-of select="//ServiceBranch/@code"/> -
                <xsl:value-of select="//ServiceBranch/@description"/>

                <BR></BR>
                
              </TD>
            </tr>
            <tr>

              <TD >
                <B>
                  <u>EffectiveDate: </u>
                </B>
                  
				 <xsl:value-of select="//EffectiveDate"/>
                <BR></BR>
                

              </TD>
              <td></td>
              <TD >
                <B>
                  <u>ExpiryDate: </u>
                </B>
                <xsl:value-of select="//ExpiryDate"/>

                <BR></BR>

              </TD>
            </tr>
            <tr>
              <td>

                <B>
                  <u>Renewal   code: </u>
                </B>
                <xsl:value-of select="//Renewal/@code"/>
                <BR></BR>

              </td>
              <td></td>
              <td>
                <B>
                  <u>Renewal   description: </u>
                </B>
                <xsl:value-of select="//Renewal/@description"/>
                <BR></BR>

              </td>
            </tr>
            
            <tr>

              <td>
              <B>
                <u>Renewal   Number	: </u>
              </B>
              <xsl:value-of select="//Renewal/Number"/>
                <BR></BR>
              </td>
              <td></td>
              <td>
                <B>
                  <u>PaymentPlan :</u>
                </B>
				<xsl:value-of select="//PaymentPlan/@code"/> -
                <xsl:value-of select="//PaymentPlan/@description"/>


                <BR></BR>
                

              </td>

            </tr>
            <tr>

              <td>
                <B>
                  <u>NextBillDate: </u>
                </B>
                <xsl:value-of select="//NextBillDate"/>


                <BR></BR>
                

              </td>
              <td></td>
              <td>
                <B>
                  <u>Currency   code :</u>
                </B>
                <xsl:value-of select="//Currency//@code"/>


                <BR></BR>
                

              </td>

            </tr>
            <tr>

              <td>
                <B>
                  <u>Currency   description : </u>
                </B>
                <xsl:value-of select="//Currency/@description"/>


                <BR></BR>
                

              </td>
              <td></td>
              <td>
                <B>
                  <u>Currency   Rate :</u>
                </B>
                <xsl:value-of select="//Currency//Rate"/>


                <BR></BR>
               

              </td>

            </tr>
            <tr>
              <td>
                <B>
                  <u>MasterCompany :</u>
                </B>
                <xsl:value-of select="//MasterCompany//@code"/> -
				<xsl:value-of select="//MasterCompany//@description"/>

                <BR></BR>


              </td>
              <td></td>
              <td>
                <B>
                  <u>Location :</u>
                </B>
				<xsl:value-of select="//Location//@code"/> -
				<xsl:value-of select="//Location//@description"/>
                <BR></BR>


              </td>
            </tr>
            <tr>

              <td>
                <B>
                  <u>Endorsement   id : </u>
                </B>
                <xsl:value-of select="//Endorsements//Endorsement//@id"/>
                  
                <BR></BR>
                

              </td>
              <td></td>
              <td>
                <B>
                  <u>Endorsement   EffectiveDate :</u>
                </B>
                <xsl:value-of select="//Endorsements//Endorsement//EffectiveDate"/>
                <BR></BR>
                

              </td>

            </tr>
            <tr>

              <td>
                <B>
                  <u>Reason : </u>
                </B>
                <xsl:value-of select="//Endorsements//Endorsement//Reason//@code"/> - 
				<xsl:value-of select="//Endorsements//Endorsement//Reason//@description"/>

                <BR></BR>
                

              </td>
              <td></td>
              <td>
                <B>
                  <u>GrossPremium : </u>
                </B>
                <xsl:value-of select="//Premium//GrossPremium"/>


                <BR></BR>
                

              </td>
             

            </tr>
            <tr>
              <td>
                <B>
                  <u>NetPremium : </u>
                </B>
                <xsl:value-of select="//Premium//NetPremium"/>

                <BR></BR>


              </td>
              <td></td>
              <td>
                <B>
                  <u>OriginalCurrency : </u>
                </B>
                <xsl:value-of select="//Premium//OriginalCurrency"/>
                <BR></BR>
              </td>
            </tr>
            <tr>

              <td>
                <B>
                  <u>PTotalSumInsured : </u>
                </B>
                <xsl:value-of select="//Premium//TotalSumInsured"/>
                


                <BR></BR>
                

              </td>
              <td></td>
              <td>
                <B>
                  <u>TotalCommissionAnnual :</u>
                </B>
                <xsl:value-of select="//Premium//TotalCommissionAnnual"/>
                
                <BR></BR>
                

              </td>

            </tr>
            <tr>

              <td>
                <B>
                  <u>TotalCommissionExtra : </u>
                </B>
                <xsl:value-of select="//Premium//TotalCommissionExtra"/>


                <BR></BR>
                

              </td>
              <td></td>
              <td>
                <B>
                  <u>AgentCommission:</u>
                </B>
               <xsl:value-of select="//Premium//AgentCommission"/>

                <BR></BR>


              </td>

            </tr> 
		 		
               
             
          </TABLE>
        </FONT>
     
  </xsl:template>
</xsl:stylesheet>
