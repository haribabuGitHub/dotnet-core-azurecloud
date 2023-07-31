<xsl:stylesheet version="2.0" xmlns:xhtml="http://www.w3.org/1999/xhtml"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:xs="http://www.w3.org/2001/XMLSchema"
	 xmlns:UX="urn:UXImpl">
  <xsl:output method="text"/>
  <xsl:template name="customtoolbarbtnProperties">
    <xsl:variable name="childName" select="name(*[1])"/>
    <xsl:choose>
      <xsl:when test="not(*|@*)">
        "<xsl:value-of select="."/>"
      </xsl:when>
      <xsl:when test="count(*[name()=$childName]) > 1">
        { "<xsl:value-of select="$childName"/>" :[<xsl:apply-templates select="*" mode="ArrayElement"/>

        ] }<xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:when>
      <xsl:otherwise>
        {
        <!--<xsl:apply-templates select="@*"/>-->
        <xsl:call-template name="customtoolbarbtnattributes"/>,
        "icon": "<xsl:call-template name="customselectIcon"/>",
        "class": "<xsl:call-template name="customselectIconClass"/>"
        }  <xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="customtoolbarbtnattributes">
    <xsl:for-each select="@*">
      "<xsl:value-of select="name()"/>" : "<xsl:value-of select="."/>"
      <xsl:if test="position() &lt; last()">,</xsl:if>
    </xsl:for-each>
  </xsl:template>
  
  <xsl:template name="customselectIcon">
    <xsl:choose>
      <xsl:when test="@type= 'save'">
        <xsl:value-of select="@type" />
      </xsl:when>
    </xsl:choose>
  </xsl:template>
  
  <xsl:template name="customselectIconClass">
    <xsl:choose>
      <xsl:when test="@type= 'save'">
        <xsl:text>material-icons material-icons-clr custom</xsl:text>
      </xsl:when>
      <xsl:otherwise>
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
</xsl:stylesheet>