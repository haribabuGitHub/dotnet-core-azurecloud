<?xml version='1.0'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:template match="/">
    <FONT face="Ariel" size="2">

      <TABLE cellspacing="4" cellpadding="4" width="100%" >

        <TR bgcolor="#6fb3e7">

        
          <td colspan="2">
            <FONT face="Ariel" size="4">
              <B>
             Additional Interest Detail
              </B>
            </FONT>
          
          </td>

        </TR>
        <tr></tr>
        <TR >
          <TD >
            <B>
              <u>Party: </u>
            </B>
            <xsl:value-of select="//Party/@code"/> - 
					<xsl:value-of select="//Party/@description"/>
            
          </TD>
          <TD >
            <B>
              <u>PartyRole: </u>
            </B>
            <xsl:value-of select="//Party/PartyRole"/>

          </TD>


        </TR>
        <tr>

          
          <TD >
            <B>
              <u>ClientNumber: </u>
            </B>
            <xsl:value-of select="//Party/PartyNumber/ClientNumber"/>

          </TD>
          <TD >
            <B>
              <u>BusinessName: </u>
            </B>
            <xsl:value-of select="//BusinessName"/>

          </TD>

        </tr>
        <tr>

          
          <TD >
            <B>
              <u>Address: </u>
            </B>
            <xsl:value-of select="//Addresses/Address/AddressLine1"/>

          </TD>
          <TD >
            <B>
              <u>Optional: </u>
            </B>
            <xsl:value-of select="//Addresses/Address/AddressLine2"/>

          </TD>
         
        </tr>
         
      </TABLE>
    </FONT>

  </xsl:template>
</xsl:stylesheet>
