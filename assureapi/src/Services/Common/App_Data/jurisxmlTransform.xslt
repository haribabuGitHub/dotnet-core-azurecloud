<xsl:stylesheet version="2.0" xmlns:xhtml="http://www.w3.org/1999/xhtml"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:xs="http://www.w3.org/2001/XMLSchema"
  xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl xs xsl xhtml">
	<xsl:output method="xml" indent="yes"/>
	<xsl:template match="form">
		<form>
			<xsl:attribute name="name">
				<xsl:value-of select="@name"/>
			</xsl:attribute>
			<xsl:attribute name="title">
				<xsl:value-of select="@title"/>
			</xsl:attribute>
			<xsl:attribute name="sid">
				<xsl:value-of select="@sid"/>
			</xsl:attribute>
			<xsl:attribute name="topbuttons">
				<xsl:value-of select="@topbuttons"/>
			</xsl:attribute>
			<xsl:attribute name="supp">
				<xsl:value-of select="@supp"/>
			</xsl:attribute>
            <xsl:attribute name="viewid">
				<xsl:value-of select="@viewid"/>
			</xsl:attribute>
			<subtitle>
				<xsl:attribute name="valuenodepath">
					<xsl:value-of select="subtitle/@valuenodepath"/>
				</xsl:attribute>
			</subtitle>

			<xsl:copy-of select="toolbar"/>

			<xsl:for-each select="group">
				<group>
					<xsl:variable name="uxSorting" select="@sortonuxtabindex"/>
					<xsl:for-each select="@*">
						<xsl:attribute name="{name()}">
							<xsl:value-of select="."/>
						</xsl:attribute>
					</xsl:for-each>

					<xsl:if test="$uxSorting = 'true'" >
						<xsl:attribute name="sortonuxtabindex">
							<xsl:value-of select="@sortonuxtabindex"/>
						</xsl:attribute>
					</xsl:if>

					<xsl:variable name="sortedcopy">
						<xsl:choose>
							<xsl:when test="$uxSorting = 'true'">
								<xsl:for-each select="displaycolumn/control[@type != 'id' and @type != 'hidden' and @type != 'controlgroup' and @type != 'imagebutton']">
									<xsl:sort select="@uxtabindex"  data-type="number"/>
									<xsl:copy-of select="current()"/>
								</xsl:for-each>
							</xsl:when>
							<xsl:otherwise>
								<xsl:for-each select="displaycolumn/control[@type != 'id' and @type != 'hidden' and @type != 'controlgroup' and @type != 'imagebutton']">
									<xsl:sort select="@tabindex"  data-type="number"/>
									<xsl:copy-of select="current()"/>
								</xsl:for-each>
							</xsl:otherwise>
						</xsl:choose>
					</xsl:variable>

					<xsl:if test="count(displaycolumn/control[@type = 'imagebutton']) > 0">
						<displaycolumn>
							<xsl:for-each select="displaycolumn/control[@type = 'imagebutton']">
								<xsl:copy-of select="."/>
							</xsl:for-each>
						</displaycolumn>
					</xsl:if>
					
					<xsl:if test="count(displaycolumn/control[@type = 'controlgroup']) > 0">
						<displaycolumn>
							<xsl:for-each select="displaycolumn/control[@type = 'controlgroup']">
								<xsl:copy-of select="."/>
							</xsl:for-each>
						</displaycolumn>
					</xsl:if>

					<xsl:variable name="relItems" select="msxsl:node-set($sortedcopy)" />

					<xsl:for-each select="$relItems/control">
						<xsl:call-template name="control">
							<xsl:with-param name="uxSorting" select = "$uxSorting" />
						</xsl:call-template>
					</xsl:for-each>
					
					<xsl:if test="count(displaycolumn/control[@type = 'id' or @type = 'hidden']) > 0">
						<displaycolumn>
							<xsl:for-each select="displaycolumn/control[@type = 'id' or @type = 'hidden']">
								<xsl:copy-of select="."/>
							</xsl:for-each>
						</displaycolumn>
					</xsl:if>
				</group>
			</xsl:for-each>

			<xsl:copy-of select="section"/>

			<xsl:copy-of select="button"/>

			<xsl:copy-of select="internal"/>
		</form>
	</xsl:template>

	<xsl:template match="control" name="control">
		<xsl:param name = "uxSorting" />
		<xsl:if test="position() mod 2 = 1">
			<displaycolumn colrowspan="6">
				<xsl:choose>
					<xsl:when test="$uxSorting = 'true'">
						<xsl:apply-templates select=".|following::control[@type != 'id' and @type != 'hidden' and @type != 'controlgroup' and position() &lt; 2]" mode="list">
							<xsl:sort select="@uxtabindex"  data-type="number"/>
						</xsl:apply-templates>
					</xsl:when>
					<xsl:otherwise>
						<xsl:apply-templates select=".|following::control[@type != 'id' and @type != 'hidden'and @type != 'controlgroup' and position() &lt; 2]" mode="list">
							<xsl:sort select="@tabindex"  data-type="number"/>
						</xsl:apply-templates>
					</xsl:otherwise>
				</xsl:choose>
			</displaycolumn>
		</xsl:if>
	</xsl:template>

	<xsl:template match="control" mode="list">
		<xsl:copy-of select="."/>
	</xsl:template>

</xsl:stylesheet>