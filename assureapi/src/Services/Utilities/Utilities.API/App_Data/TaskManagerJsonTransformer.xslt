<xsl:stylesheet version="2.0" xmlns:xhtml="http://www.w3.org/1999/xhtml"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:xs="http://www.w3.org/2001/XMLSchema"
	 xmlns:UX="urn:UXImpl">
	 <xsl:output method="text"/>
	 <xsl:variable name="formName" select="./form/@name" />
	 <xsl:variable name="viewid" select="./form/@viewid" />
	 <xsl:template match="form">
		<xsl:text>{"form":</xsl:text>
		<xsl:variable name="formtitle" select="@title"/>
		<xsl:variable name="fieldhelpmsg" select="@helpmsg"/>
		{
		"name": "<xsl:value-of select="@name" />",
		"title": "<xsl:value-of select="UX:RemoveSpecialCharacters($formtitle)" />",
		"readonly": "<xsl:value-of select="@readonly" />",
		"helpmsg": "<xsl:value-of select="UX:RemoveSpecialCharacters($fieldhelpmsg)" />",
		"subtitle": {
		<xsl:apply-templates select="subtitle"/>
		},
		"toolbar": {
		"button": [
		<xsl:for-each select="toolbar/button">
		  <xsl:apply-templates select="."/>
		  <xsl:if test="position() &lt; last()">,</xsl:if>
		</xsl:for-each>
		]
		},
		"group": {
		"section": [
		{
		"name": "<xsl:value-of select="concat(@title,' Details')" />",
		"Controls": [
		<xsl:for-each select="group">
		  <xsl:variable name="grouptitle" select="@title"/>
		  <xsl:variable name="groupname" select="@name"/>
		  {
		  "name":"<xsl:value-of select="UX:RemoveSpecialCharacters($groupname)" />",
		  "title":"<xsl:value-of select="UX:RemoveSpecialCharacters($grouptitle)" />",
		  "selected":"<xsl:value-of select="@selected" />",
		  "type": "<xsl:value-of select="@type" />",
		  "display": true,
		  "displaycolumn":[
		  <xsl:for-each select="displaycolumn">
			<xsl:if test="count(control[@type != 'id' and @type != 'hidden']) &gt; 0">
			{
			"row":[
			<xsl:apply-templates select="control">
			</xsl:apply-templates>
			]
			}<xsl:if test="position() &lt; last()">,</xsl:if>
			</xsl:if>
		  </xsl:for-each>
		  ]
		  }<xsl:if test="position() &lt; last()">,</xsl:if>
		</xsl:for-each>
		]
		}
		]
		}
		}
		<xsl:text>}</xsl:text>
	</xsl:template>
	
	<!-- subtitle -->
	<xsl:template match="subtitle">
		<xsl:variable name="subtitle" select="@title"/>
		"title": "<xsl:value-of select="UX:RemoveSpecialCharacters($subtitle)"  />"
	</xsl:template>
	
	<!-- control -->
	<xsl:template match="control">
		<xsl:call-template name="displaycolumnctrlProperties"/>
	</xsl:template>
  
	<!-- displaycolumnctrlProperties -->
	<xsl:template name="displaycolumnctrlProperties">
    <xsl:variable name="childName" select="name(*[1])"/>
    <xsl:choose>
      <xsl:when test="not(*|@*)">
        "<xsl:value-of select="."/>"
      </xsl:when>
      <xsl:when test="count(*[name()=$childName]) > 0">
        {
          <xsl:call-template name="displaycolumnctrlattributes"/>,
          "controls" :[<xsl:apply-templates select="*" mode="ArrayElement"/>
        ] }<xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:when>
      <xsl:otherwise>
        {
        <xsl:call-template name="displaycolumnctrlattributes"/>
        } <xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  
	<!-- displaycolumnctrlattributes -->
	<xsl:template name="displaycolumnctrlattributes">
    <xsl:variable name="title" select="@title"/>
    <xsl:variable name="ref" select="@ref"/>
    <xsl:variable name="codetable" select="@codetable"/>
    <xsl:variable name="tableid" select="@tableid"></xsl:variable>
    <xsl:variable name="fieldmark" select="@fieldmark"></xsl:variable>
    <xsl:variable name="name" select="@name"></xsl:variable>
    <xsl:variable name="lookupbutton" select="@lookupbutton"></xsl:variable>
    <xsl:if test="count(@*) &gt; 0">
      <xsl:if test="not(@accessibility)">
        <xsl:choose>
          <xsl:when test="@title">
            "accessibility": ["<xsl:value-of select="UX:RemoveSpecialCharacters(@title)" />"]
          </xsl:when>
          <xsl:otherwise>
            "accessibility": ["<xsl:value-of select="UX:RemoveSpecialCharacters(@pvtitle)" />"]
          </xsl:otherwise>
        </xsl:choose>
      </xsl:if>
      <xsl:if test="(@accessibility)">
          "accessibility": [
            <xsl:for-each select="@*[starts-with(name(),'accessibility')]">
                    "<xsl:value-of select="."/>"
                    <xsl:if test="position() &lt; last()">
                      <xsl:text>,</xsl:text> 
                    </xsl:if>
            </xsl:for-each>
          ]
      </xsl:if>
    </xsl:if>
    <xsl:if test="count(@*) &gt; 0 and (not(@accessibility) or count(@*[starts-with(name(),'accessibility')]) &gt; 0 )">
      ,
    </xsl:if>
    <xsl:if test="count(@*) &gt; 0 and  count(@readonly) = 0">
      <xsl:choose>
        <xsl:when test="UX:IsReadOnlyField($name,'false','false','false')='true'">
          "readonly" : "true",
        </xsl:when>
        <xsl:otherwise>
          "readonly" : "false",
        </xsl:otherwise>
      </xsl:choose>
    </xsl:if>

    <xsl:for-each select="@*[not(starts-with(name(),'accessibility'))]">
      <xsl:choose>
        <xsl:when test="name()='name'">
          <xsl:choose>
            <xsl:when test="$ref !=''">
              "id": "<xsl:value-of select="UX:ToCamelCase(.)" />"<xsl:text>,</xsl:text>
              "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:ToCamelCase($ref)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
            </xsl:when>
            <xsl:otherwise>
              "id": "<xsl:value-of select="UX:ToCamelCase(.)" />"<xsl:text>,</xsl:text>
              "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:ToCamelCase(.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:when>
        <xsl:when test="name()='title'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:RemoveSpecialCharacters($title)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='ref'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:GenerateRef(., $formName,name())" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='itemsetref'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:GenerateItemRef(.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='textref'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:GenerateItemRef(.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='timeref'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:GenerateItemRef(.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='readonly'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:IsReadOnlyField($name,.,.,.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <!--Form name : claimant and control name: clmntlastname-->
         <xsl:when test="name()='lookupButtonReadonly'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:IsReadOnlyField($name,.,.,.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='lookupInputFieldReadonly'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:IsReadOnlyField($name,.,.,.)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='hide'">
          "<xsl:value-of select="name()"/>": <xsl:value-of select="." /><xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='required'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:MakeControlMandatory($ref,$name,$formName,.)" />" <xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:when test="name()='parentControl'">
          "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:GenerateRef(.,$formName,name())" />" <xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
          <xsl:when test="name()='id'">
        </xsl:when>
         <xsl:when test="name()='gridXML'">
        </xsl:when>
        <!--<xsl:when test="name()='param' or name() ='pagetomove' or name() ='countref' or name() = 'functionname'">
          $$^^$$<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>-->
        <xsl:when test="name()='type'">
          <xsl:call-template name="selectParamByType">
            <xsl:with-param name="codetable" select="$codetable"/>
            <xsl:with-param name="tableid" select="$tableid"/>
            <xsl:with-param name="fieldmark" select="$fieldmark"/>
            <xsl:with-param name="name" select="$name"/>
            <xsl:with-param name="lookupbutton" select="$lookupbutton"/>
          </xsl:call-template>
          <xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:otherwise>
            <!--<xsl:if test="not(starts-with(name(),'accessibility'))">-->
            "<xsl:value-of select="name()"/>" : "<xsl:value-of select="UX:RemoveSpecialCharacters(.)"/>"
            <xsl:if test="position()&lt;last()">,</xsl:if>
            <!--</xsl:if>-->
        </xsl:otherwise>
      </xsl:choose>
    </xsl:for-each>

    <xsl:if test="count(@*) &gt; 0 and count(@lookupButtonReadonly) = 0">
      <xsl:choose>
        <xsl:when test="UX:IsReadOnlyField($name,'false','true','false')='true'">
			,"lookupButtonReadonly" : true
			,"lookupInputFieldReadonly" : false
		</xsl:when>		  
	  </xsl:choose>
    </xsl:if>
    <xsl:if test="count(@*) &gt; 0 and count(@lookupInputFieldReadonly) = 0">
      <xsl:choose>
        <xsl:when test="UX:IsReadOnlyField($name,'false','false','true')='true'">
			,"lookupButtonReadonly" : false
			,"lookupInputFieldReadonly" : true
		</xsl:when>		  
	 </xsl:choose>
    </xsl:if>
    <xsl:if test="count(@*) &gt; 0 and  count(@readonly) = 0">
      <xsl:choose>
        <xsl:when test="UX:IsReadOnlyField($name,'false','false','false')='true'">
          ,"readonly" : "true"
        </xsl:when>
        <xsl:otherwise>
          ,"readonly" : "false"
        </xsl:otherwise>
      </xsl:choose>
    </xsl:if>
  </xsl:template>

	<!-- Array Element -->
	<xsl:template match="*" mode="ArrayElement">
		{<xsl:call-template name="displaycolumnctrlattributes"/>}
		<xsl:if test="position() &lt; last()">,</xsl:if>
	</xsl:template>

  <xsl:template name="selectParamByType">
    <xsl:param name="codetable"/>
    <xsl:param name="tableid"/>
    <xsl:param name="fieldmark"/>
    <xsl:param name="name"/>
    <xsl:param name="lookupbutton"/>
    <xsl:choose>
      <xsl:when test=".='readonly' and $lookupbutton='1'">
        "type":"mmidatelookuptext"
      </xsl:when>
      <xsl:when test="$name='icd9primarydiagnosis' ">
        "type": "icdlookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "icd9"
        }
      </xsl:when>
      <xsl:when test="$name='parentoperation' ">
        "type": "parentorghlookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "icd9"
        }
      </xsl:when>
      <xsl:when test="$name='mdatopic' ">
        "type": "mdalookuptext"
      </xsl:when>
      <xsl:when test="$name='icd10primarydiagnosis'">
        "type": "icdlookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "icd10"
        }
      </xsl:when>
      <xsl:when test="$name='vcodesprimarydiagnosis'">
        "type": "icdlookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "vcodes"
        }
      </xsl:when>
      <xsl:when test=".='code' or .='codewithdes'">
        "type": "codelookup",
        "mode": 1,
        "viewMode": 1,
        "selectionType": 0,
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "codes"
        }
      </xsl:when>
      <xsl:when test=".='textml'">
        <xsl:choose>
          <xsl:when test="../@AllowFormatText='true'">
            "type": "memo",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />"
          </xsl:when>
          <xsl:otherwise>
            "type": "textml",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />"
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test=".='memo'">
        <xsl:choose>
          <xsl:when test="../@AllowFormatText='true'">
            "type": "memo",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />"
          </xsl:when>
          <xsl:otherwise>
            "type": "textml",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />"
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test=".='imagebutton'">
        "type": "<xsl:value-of select="." />"
      </xsl:when>
      <xsl:when test=".='imagebuttonscript'">
        "type": "<xsl:value-of select="." />"
      </xsl:when>
      <xsl:when test=".='buttonscript'">
        "type": "<xsl:value-of select="." />"
      </xsl:when>
      <xsl:when test=".= 'orgh'">
        "type": "orgh",
        "selectionType": 1,
        "params": {
        "tableName": "orgh",
        "key": "orgh",
        "level": "<xsl:value-of select="../@orglevel"/>"
        }
      </xsl:when>
      <xsl:when test=".= 'customhierarchy'">
        "type": "customhierarchylookuptext",
        "params": {
        "tableName": "customhierarchy",
        "key": "customhierarchy",
        "orghlevel": "<xsl:value-of select="../@orglevel"/>"
        }
      </xsl:when>
      <xsl:when test=".= 'entitylist' and ((number($tableid) &gt; 1004 and number($tableid) &lt; 1013) or ../@orglevel='All')">
        "type": "orghlookupmultitext",
        "params": {
        "tableName": "orgh",
        "key": "orgh",
        "orghlevel": "<xsl:value-of select="../@orglevel"/>"
        }
      </xsl:when>
      <xsl:when test=".= 'codelist' or .='codedeslist'">
        "type": "codelookup",
        "mode": 1,
        "viewMode": 1,
        "selectionType": 1,
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "codes"
        }
      </xsl:when>
      <xsl:when test=".= 'codewithdetail'">
        "type": "codelookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "codes",
        "detailtype":"1"
        }
      </xsl:when>
      <xsl:when test=".= 'entitylookup'">
        "type": "entitylookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$tableid" />",
        "key": "entity",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "1",
        "viewid": "4"
        }
      </xsl:when>
      <xsl:when test=".='patiententitylookup'">
        "type": "entitylookuptext",
        "params": {
        "tableName": "PATIENTS",
        "key": "entity",
        "viewid": "4",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "1"
        }
      </xsl:when>
      <xsl:when test=".='pientitylookup'">
        "type": "pientitylookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$tableid" />",
        "key": "entity",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "1"
        }
      </xsl:when>
      <xsl:when test=".= 'eidlookup' and (not($tableid) or ($tableid and $tableid != 'ORGANIZATIONS'))">
        "type": "eidlookuptext",
        "params": {
        "tableName": "<xsl:value-of select="$tableid" />",
        "key": "entity",
        "viewid": "4",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>
      <xsl:when test=".= 'eidlookup' and ($tableid = 'ORGANIZATIONS')">
        "type": "orghlookuptext",
        "params": {
        "tableName": "orgh",
        "key": "orgh",
        "orghlevel": "All"
        }
      </xsl:when>
      <xsl:when test=".='banklookup'">
        "type": "entitylookuptext",
        "params": {
        "tableName": "BANKS",
        "key": "entity",
        "viewid": "4",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "1"
        }
      </xsl:when>
      <xsl:when test=".= 'employeelastnamelookup'">
        "type": "employeelastnamelookup",
        "params": {
        "tableName": "<xsl:value-of select="$tableid" />",
        "key": "entity",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "4"
        }
      </xsl:when>
      <xsl:when test=".= 'propertylookup'">
        "type": "propertylookuptext",
        "params": {
        "tableName": "propertyunit",
        "key": "entity",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "25"
        }
      </xsl:when>
      <xsl:when test=".= 'claimadjusterlookup'">
        "type": "claimadjusterlookuptext",
        "params": {
        "tableName": "ADJUSTERS",
        "key": "adjusterentity",
        "viewid": "7",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>
      <xsl:when test=".= 'claimantlookupforclaim'">
        "type": "claimantlookupforclaimtext",
        "params": {
        "tableName": "claimantforclaim",
        "key": "claimantentity",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>
      <xsl:when test=".= 'litigationclaimantlookup'">
        "type": "litigationclaimantlookup",
        "params": {
        "tableName": "claimantforclaim",
        "key": "litigationclaimantentity",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>
      <xsl:when test=".= 'claimantentitylookup'">
        "type": "claimantentitylookup",
        "params": {
        "tableName": "<xsl:value-of select="$tableid" />",
        "key": "claimantentitylookup",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>

      <xsl:when test=".= 'claimnumberlookup'">
        "type": "claimnumberlookup",
        "params": {
        "tableName": "claim",
        "key": "claimnumberlookup",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>

      <!--umahajan2 RMA-79989 Start-->
      <xsl:when test=".= 'cpidlookup'">
        "type": "cpidlookup",
        "params": {
        "tableName": "clientprog",
        "key": "cpidlookup",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>
      <!--umahajan2 RMA-79989 End-->

      <!--umahajan2 RMA-86027 Start-->
      <xsl:when test=".= 'umrlookupbysyn'">
        "type": "umrlookupbysyn",
        "params": {
        "tableName": "synxumr",
        "key": "umrlookupbysyn",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>
      <!--umahajan2 RMA-86027 End-->

      <!--umahajan2 RMA-84525 Start-->
      <xsl:when test=".= 'bankaccidlookup'">
        "type": "bankaccidlookup",
        "params": {
        "tableName": "bankaccount",
        "key": "bankaccidlookup",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>
      <!--umahajan2 RMA-84525 End-->

      <xsl:when test=".= 'transTypelookup'">
        "type": "transTypelookup",
        "params": {
        "tableName": "<xsl:value-of select="$tableid" />",
        "key": "transTypelookup",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "2"
        }
      </xsl:when>

      <xsl:when test=".= 'payeeaddresslookup' or .= 'addresslookup'">
        "type": "payeeaddresslookuptext",
        "params": {
        "tableName": "ENTITY_X_ADDRESSES",
        "key": "payeeaddress",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>

      <xsl:when test=".= 'address1lookup'">
        "type": "address1lookuptext",
        "params": {
        "tableName": "ADDRESS",
        "key": "address1key",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>
      <xsl:when test=".= 'picontactinfolookup'">
        "type": "picontactinfo",
        "params": {
        "tableName": "ENTITY_X_ADDRESSES",
        "key": "payeeaddress",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>

      <xsl:when test=".= 'countyautocomplete'">
        "type": "countyautocomplete",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "countyautocomplete",
        "viewid": "-1",
        "fieldmark": "<xsl:value-of select="$fieldmark" />",
        "lookupType": "30"
        }
      </xsl:when>

      <xsl:otherwise>
        "type": "<xsl:value-of select="." />"
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>


</xsl:stylesheet>
