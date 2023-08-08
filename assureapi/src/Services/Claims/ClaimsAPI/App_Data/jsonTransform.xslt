<xsl:stylesheet version="2.0" xmlns:xhtml="http://www.w3.org/1999/xhtml"
	xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:xs="http://www.w3.org/2001/XMLSchema"
	 xmlns:UX="urn:UXImpl">
  <xsl:output method="text"/>
  <xsl:include href="jsonTransformCustom.xsl"/>
  <xsl:variable name="smallcase" select="'abcdefghijklmnopqrstuvwxyz'" />
  <xsl:variable name="uppercase" select="'ABCDEFGHIJKLMNOPQRSTUVWXYZ'" />
  <xsl:variable name="claimprogressRightChild" select="'claimprogress'" />
  <xsl:variable name="formName" select="./form/@name" />
  <xsl:variable name="rightchildnvg" select="./form/@rightchildnvg" />
  <xsl:variable name="viewid" select="./form/@viewid" />
  <xsl:param name="controllimitsetting"></xsl:param>
  <xsl:param name="controloverlimitsetting"></xsl:param>
  <xsl:template match="form">
    <xsl:text>{"form":</xsl:text>
    <xsl:variable name="formtitle" select="@title"/>
    <xsl:variable name="fieldhelpmsg" select="@helpmsg"/>
    {
    "name": "<xsl:value-of select="@name" />",
    "title": "<xsl:value-of select="UX:RemoveSpecialCharacters($formtitle)" />",
    "sid": "<xsl:value-of select="@sid" />",
    "topbuttons": "<xsl:value-of select="@topbuttons" />",
    "supp": "<xsl:value-of select="@supp" />",
    "isTabView": "<xsl:value-of select="@isTabView" />",    
    "showFinancialSummary": "<xsl:value-of select="UX:ShowFinancialSummaryChart($formName)" />",
    "showtemporaryAccess": "<xsl:value-of select="UX:ShowTemporaryAccess($formName)" />",
    "showMaximize": "<xsl:value-of select="UX:GetShowMaximize()" />",
    "readonly": "<xsl:value-of select="@readonly" />",
    "helpmsg": "<xsl:value-of select="UX:RemoveSpecialCharacters($fieldhelpmsg)" />",
    "subtitle": {
    <xsl:apply-templates select="subtitle"/>
    },
    "child": [
    <xsl:if test="button">
      <xsl:apply-templates select="button" />
    </xsl:if>
    <xsl:if test="buttonscript">
      <xsl:text>,</xsl:text>
      <xsl:apply-templates select="buttonscript" />
    </xsl:if>
    ],
    "isIconView":"<xsl:value-of select="UX:GetIsIconView()" />",
    "isImportantClaim":"<xsl:value-of select="UX:GetImportantClaim()" />",
    "isImportantEvent":"<xsl:value-of select="UX:GetImportantEvent()" />",
    "isClaimProgressExpanded":"<xsl:value-of select="UX:GetExpandedChildAttribute($claimprogressRightChild)" />",
    <xsl:if test="siblinglookup">
      "siblinglookup":<xsl:apply-templates select="siblinglookup" />,
    </xsl:if>
    "suppgrid":[
    <xsl:for-each select="suppgrid/displaycolumn">
      <xsl:apply-templates select="control">
      </xsl:apply-templates>
      <xsl:if test="position() &lt; last()">,</xsl:if>
    </xsl:for-each>
    <xsl:if test="suppgrid and supphistgrid">,</xsl:if>
    <xsl:for-each select="supphistgrid/displaycolumn">
      <xsl:apply-templates select="control">
      </xsl:apply-templates>
      <xsl:if test="position() &lt; last()">,</xsl:if>
    </xsl:for-each>
    ],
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
      <xsl:if test="count(displaycolumn/control[@type != 'id' and @type != 'hidden']) &gt; $controloverlimitsetting">
        "controllimit": <xsl:value-of select="$controllimitsetting"/>,
        "disablescroll": false,
      </xsl:if>
      <xsl:if test="count(displaycolumn/control[@type != 'id' and @type != 'hidden']) &lt;= $controloverlimitsetting">
        "controllimit": "<xsl:value-of select="count(displaycolumn/control[@type != 'id' and @type != 'hidden'])"/>",
        "disablescroll": true,
      </xsl:if>
        <xsl:if test="not(@accessibility)">
            "accessibility": ["<xsl:value-of select="UX:RemoveSpecialCharacters(@title)" />"],
        </xsl:if>
        <xsl:if test="(@accessibility)">
          "accessibility": ["<xsl:value-of select="@accessibility" />"],
        </xsl:if>
      "actuallimit": "<xsl:value-of select="count(displaycolumn)"/>",
      "displaycolumn":[
      <xsl:for-each select="displaycolumn">
        <xsl:if test="count(control[@type != 'id' and @type != 'hidden']) &gt; 0">
        {
        "row":[
        <xsl:apply-templates select="control">
        </xsl:apply-templates>
        ],
        "colrowspan":"<xsl:value-of select="@colrowspan" />"
        
        }<xsl:if test="position() &lt; last()">,</xsl:if>
        </xsl:if>
      </xsl:for-each>
      ]
      }<xsl:if test="position() &lt; last()">,</xsl:if>
    </xsl:for-each>
    ],
    "internalControls":[
    <xsl:apply-templates select="internal" />
    ]
    }
    ]
    },
    <xsl:choose>
      <xsl:when test="$formName='claimgc' or $formName='claimwc' or $formName='claimpc'">
        "displaysummary": false
      </xsl:when>
      <xsl:otherwise>
        "displaysummary": false
      </xsl:otherwise>
    </xsl:choose>
    }
    <xsl:text>}</xsl:text>
  </xsl:template>

  <xsl:template match="subtitle">
    <xsl:variable name="subtitle" select="@title"/>
    "title": "<xsl:value-of select="UX:RemoveSpecialCharacters($subtitle)"  />"
  </xsl:template>

  <xsl:template match="toolbar/button">
    <xsl:call-template name="toolbarbtnProperties"/>
  </xsl:template>

  <xsl:template match="toolbar/button[@iscustom = 'yes']">
    <xsl:call-template name="customtoolbarbtnProperties"/>
  </xsl:template>

  <xsl:template match="displaycolumn/control">
    <xsl:call-template name="displaycolumnctrlProperties"/>
  </xsl:template>

  <xsl:template match="button">
    <xsl:call-template name="rightchild"/>
  </xsl:template>
  <xsl:template match="buttonscript">
    <xsl:call-template name="rightchild"/>
  </xsl:template>

  <xsl:template match="internal">
    <xsl:variable name="value" select="UX:MakeControlNonMandatory($formName)"/>
    <xsl:call-template name="internalProperties"/>
  </xsl:template>

  <xsl:template match="control">
    {<xsl:call-template name="displaycolumnctrlProperties"/>}
  </xsl:template>

  <!-- Array Element -->
  <xsl:template match="*" mode="ArrayElement">
    {<xsl:call-template name="displaycolumnctrlattributes"/>}
    <xsl:if test="position() &lt; last()">,</xsl:if>
  </xsl:template>

  <!-- Object Properties -->
  <xsl:template name="Properties">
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
        <xsl:apply-templates select="@*"/>
        }
      </xsl:otherwise>
    </xsl:choose>
    <xsl:if test="following-sibling::*">,</xsl:if>
  </xsl:template>

  <!-- Attribute Property -->
  <xsl:template match="@*">
    <xsl:choose>
      <xsl:when test=".='code'">
        "type" : "text",
      </xsl:when>
      <xsl:otherwise>
        <!--<xsl:if test="name()!='param' and name()!='pagetomove' and name()!='countref'">-->
        "<xsl:value-of select="name()"/>" : "<xsl:value-of select="."/>"
        <xsl:if test="position() &lt; last()">,</xsl:if>
        <!--</xsl:if>-->
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <xsl:template name="displaycolumnctrlattributes">
    <xsl:variable name="title" select="@title"/>
    <xsl:variable name="pvtitle" select="@pvtitle"/>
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
        <!--<xsl:apply-templates select="@*"/>-->
        <xsl:call-template name="displaycolumnctrlattributes"/>
        <!-- ,
        "icon": "<xsl:call-template name="selectIcon"/>", -->
        } <xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:otherwise>
    </xsl:choose>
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
            "type": "texteditor",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />",
			"inlineToolbar": "true"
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
            "type": "texteditor",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />",
			"inlineToolbar": "true"
          </xsl:when>
          <xsl:otherwise>
            "type": "textml",
            "refhtml": "<xsl:value-of select="concat(UX:ToCamelCase(../@ref), '_HTMLComments')" />"
          </xsl:otherwise>
        </xsl:choose>
      </xsl:when>
      <xsl:when test=".='imagebutton'">
        "type": "<xsl:value-of select="." />",
        "icon": "<xsl:call-template name="selectIconTab">
          <xsl:with-param name="imagename" select="$name"/>
        </xsl:call-template>",
        "class": "<xsl:call-template name="selectIconTabClass">
          <xsl:with-param name="imagename" select="$name"/>
        </xsl:call-template>"
      </xsl:when>
      <xsl:when test=".='imagebuttonscript'">
        "type": "<xsl:value-of select="." />",
        "icon": "<xsl:call-template name="selectIconTab">
          <xsl:with-param name="imagename" select="$name"/>
        </xsl:call-template>",
        "class": "<xsl:call-template name="selectIconTabClass">
          <xsl:with-param name="imagename" select="$name"/>
        </xsl:call-template>"
      </xsl:when>
       <xsl:when test=".='buttonscript'">
        "type": "<xsl:value-of select="." />",
        "icon": "<xsl:call-template name="selectIconTab">
          <xsl:with-param name="imagename" select="$name"/>
        </xsl:call-template>",
        "class": "<xsl:call-template name="selectIconTabClass">
          <xsl:with-param name="imagename" select="$name"/>
        </xsl:call-template>"
      </xsl:when>
      <xsl:when test=".= 'orgh'">
        "type": "orgh",
        "selectionType": 0,
        "params": {
        "tableName": "orgh",
        "key": "orgh",
        "level": "<xsl:call-template name="OrgHierLevel"/>"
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
        "type": "codelookup",
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
        "key": "codes",
        "detailtype":"1"
        }
      </xsl:when>
      <xsl:when test=".= 'entitylookup'">
        "type": "search",
	    "selectionType": 0,
	    "mode": 1,
	    "viewMode": 1,
	    "params": {
	    "viewid": "4",
	    "formname": "<xsl:value-of select="$tableid" />",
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
		"type": "codelookup",
		"mode": 1,
        "viewMode": 1,
        "selectionType": 0,
        "params": {
        "tableName": "<xsl:value-of select="$codetable" />",
		  "key": "countyautocomplete"
		  }
	  </xsl:when>
	  
      <xsl:otherwise>
        "type": "<xsl:value-of select="." />"
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <!-- Attribute For Right Child Property -->
  <xsl:template name="childattributes">
    <xsl:for-each select="@*">
      <xsl:choose>
        <xsl:when test="name()='name'">
          <xsl:if test="contains(.,'btn')">
            "<xsl:value-of select="name()"/>": "<xsl:value-of select="translate(concat(substring-before(., 'btn'), substring-after(., 'btn')), $uppercase, $smallcase)" />"<xsl:if test="position()&lt;last()">,</xsl:if>
          </xsl:if>
          <xsl:if test="not(contains(.,'btn'))">
            "<xsl:value-of select="name()"/>": "<xsl:value-of select="translate(., $uppercase, $smallcase)"/>"<xsl:if test="position()&lt;last()">,</xsl:if>
          </xsl:if>
        </xsl:when>
        <xsl:when test="name()='param' or name() ='pagetomove' or name() ='countref' or name() = 'functionname'">
          $$^^$$<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:when>
        <xsl:otherwise>
          "<xsl:value-of select="name()"/>" : "<xsl:value-of select="."/>"<xsl:if test="position()&lt;last()">,</xsl:if>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:for-each>
  </xsl:template>

  <xsl:template name="toolbarbtnattributes">
    <xsl:for-each select="@*">
      "<xsl:value-of select="name()"/>" : "<xsl:value-of select="."/>"
      <xsl:if test="position() &lt; last()">,</xsl:if>
    </xsl:for-each>
  </xsl:template>

  <xsl:template name="toolbarbtnProperties">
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
        <xsl:call-template name="toolbarbtnattributes"/>,
        <xsl:if test="not(@accessibility)">
        "accessibility": ["<xsl:value-of select="UX:RemoveSpecialCharacters(@title)" />"],
        </xsl:if>
		    <xsl:if test="(@accessibility)">
		    "accessibility": ["<xsl:value-of select="@accessibility" />"],
		    </xsl:if>
        "iconName": "<xsl:call-template name="selectIcon"/>",
        "class": "<xsl:call-template name="selectIconClass"/>"
        }  <xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:otherwise>
    </xsl:choose>

  </xsl:template>

  <xsl:template name="rightchild">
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
        <xsl:call-template name="childattributes"/>,
        <xsl:if test="not(@accessibility)">
          "accessibility": ["<xsl:value-of select="UX:RemoveSpecialCharacters(@title)" />"],
        </xsl:if>
        <xsl:choose>
          <xsl:when test="@route">
            "rel": "associated-<xsl:value-of select="UX:UpdateRightList(@route, $viewid, $rightchildnvg)" />",
          </xsl:when>
          <xsl:otherwise>
            "rel": "associated-<xsl:value-of select="UX:UpdateRightList(translate(concat(substring-before(@name, 'btn'), substring-after(@name, 'btn')), $uppercase, $smallcase), $viewid, $rightchildnvg)" />",
          </xsl:otherwise>

        </xsl:choose>
        <!--"name": "<xsl:value-of select="translate(concat(substring-before(@name, 'btn'), substring-after(@name, 'btn')), $uppercase, $smallcase)" />",-->
        "icon": "<xsl:call-template name="selectIcon"/>",  <!--"<xsl:value-of select="@icon" />"-->
        "class": "<xsl:call-template name="selectIconClass"/>",
        "isExpanded": "<xsl:value-of select="UX:GetExpandedChildAttribute(translate(concat(substring-before(@name, 'btn'), substring-after(@name, 'btn')), $uppercase, $smallcase))" />"
        }  <xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>
  <xsl:template name="OrgHierLevel">
		<xsl:param name="orgLvl"/>
		<xsl:choose>
			<xsl:when test="../@orglevel='Client'">
				<xsl:text>C</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Company'">
				<xsl:text>CO</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Operation'">
				<xsl:text>O</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Region'">
				<xsl:text>R</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Division'">
				<xsl:text>D</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Location'">
				<xsl:text>L</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Facility'">
				<xsl:text>F</xsl:text>
			</xsl:when>
			<xsl:when test="../@orglevel='Department'">
				<xsl:text>DT</xsl:text>
			</xsl:when>
			<xsl:otherwise>
				<xsl:text>All</xsl:text>
			</xsl:otherwise>
			<!--Toolbar Buttons Start-->
		</xsl:choose>
	</xsl:template>
  <xsl:template name="selectIconTabClass">
    <xsl:param name="imagename"/>
    <!--<xsl:param name="name" select=""/>-->
    <!--Child Button Icons Start-->
    <xsl:choose>
      <xsl:when test="$imagename= 'treatmentplan'">
        <xsl:text>material-icons mdi mdi-medical-bag</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'medicalcertificate'">
        <xsl:text>material-icons mdi mdi-book-plus</xsl:text>
      </xsl:when>
       <xsl:when test="$imagename= 'btnClearMultDeposits'">
        <xsl:text>material-icons mdi  mdi-layers-off</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeclaimhistory'">
        <xsl:text>material-icons mdi mdi-account-card-details</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'altwaitperiod'">
        <xsl:text>material-icons mdi mdi-clock-fast</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'tabledrivenbenefit'">
        <xsl:text>material-icons mdi mdi-table-column-plus-before</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'btnMMSEAData'">
        <xsl:text>material-icons mdi mdi-television-guide</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'calcaww1'">
        <xsl:text>iconText iconTextGc</xsl:text>
      </xsl:when>
       <xsl:when test="$imagename= 'calcaww4'">
        <xsl:text>iconText iconTextGc</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'btnUpdate'">
        <xsl:text>material-icons mdi mdi-cached</xsl:text>
      </xsl:when>
       <xsl:when test="$imagename= 'calcaww'">
        <xsl:text>iconText iconTextGc</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'calcaww2'">
        <xsl:text>iconText iconTextGc</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'calcaww3'">
        <xsl:text>iconText iconTextGc</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeedependents'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'calcdurations'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'btnInterventions'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'propertyclaimhistory'">
        <xsl:text>material-icons mdi mdi-file-powerpoint</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'medicalmgmtsavings'">
        <xsl:text>material-icons mdi mdi-hospital</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeerestrictions'">
        <xsl:text>material-icons mdi mdi-alert</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeerestrictions_1'">
        <xsl:text>material-icons mdi mdi-alert</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeerestrictions3'">
        <xsl:text>material-icons mdi mdi-alert</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeerestrictions1'">
        <xsl:text>material-icons mdi mdi-alert</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeworkloss'">
        <xsl:text>material-icons mdi mdi-trending-down</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeworkloss3'">
        <xsl:text>material-icons mdi mdi-trending-down</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeworkloss1'">
        <xsl:text>material-icons mdi mdi-trending-down</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeworkloss_1'">
        <xsl:text>material-icons mdi mdi-trending-down</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'disguidelines'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'disguidelines1'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'initialreview'">
        <xsl:text>material-icons mdi mdi-checkbox-multiple-marked-circle</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'physicianadvisorreviewlight'">
        <xsl:text>material-icons mdi mdi-account-check</xsl:text>
      </xsl:when>
       <xsl:when test="$imagename= 'physicianadvisorreview'">
        <xsl:text>material-icons mdi mdi-account-check</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'committeedepartmentreviewlight'">
        <xsl:text>material-icons mdi mdi-account-switch</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'committeedepartmentreview'">
        <xsl:text>material-icons mdi mdi-account-switch</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'qualitymanagerreviewlight'">
        <xsl:text>material-icons mdi mdi-account-star</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'qualitymanagerreview'">
        <xsl:text>material-icons mdi mdi-account-star</xsl:text>
      </xsl:when>
	   <xsl:when test="$imagename= 'superfunds'">
        <xsl:text>material-icons mdi mdi-account-star</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'superfunds1'">
        <xsl:text>material-icons mdi mdi-account-star</xsl:text>
      </xsl:when>
      <xsl:otherwise>
        <xsl:text>material-icons mdi mdi-information-outline</xsl:text>
      </xsl:otherwise>
      <!--Toolbar Buttons Start-->
    </xsl:choose>
  </xsl:template>
  <xsl:template name="selectIconTab">
    <xsl:param name="imagename"/>
    <!--<xsl:param name="name" select=""/>-->
    <!--Child Button Icons Start-->
    <xsl:choose>
      <xsl:when test="$imagename= 'treatmentplan'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'medicalcertificate'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeclaimhistory'">
        <xsl:text></xsl:text>
      </xsl:when>
       <xsl:when test="$imagename= 'altwaitperiod'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'tabledrivenbenefit'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'btnClearMultDeposits'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'btnMMSEAData'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeedependents'">
        <xsl:text>group_add</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'calcdurations'">
        <xsl:text>trending_down</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'medicalmgmtsavings'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeeworkloss'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'employeerestrictions'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'disguidelines'">
        <xsl:text>accessible</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'disguidelines1'">
        <xsl:text>accessible</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'btnInterventions'">
        <xsl:text>stop_screen_share</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'propertyclaimhistory'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'initialreview'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'initialreviewlight'">
        <xsl:text>info</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'physicianadvisorreview'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'physicianadvisorreviewlight'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'committeedepartmentreview'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'committeedepartmentreviewlight'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'qualitymanagerreview'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'qualitymanagerreviewlight'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'calcdurations'">
        <xsl:text>trending_down</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'calcaww1'">
        <xsl:text>AW</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'calcaww4'">
        <xsl:text>AW</xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'btnUpdate'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="$imagename= 'calcaww'">
        <xsl:text>AW</xsl:text>
      </xsl:when>
	  <xsl:when test="$imagename= 'calcaww2'">
        <xsl:text>IC</xsl:text>
      </xsl:when>
       <xsl:when test="$imagename= 'calcaww3'">
        <xsl:text>BC</xsl:text>
      </xsl:when>
	   <xsl:when test="$imagename= 'superfunds'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:otherwise>
        <xsl:text></xsl:text>
      </xsl:otherwise>
      <!--Toolbar Buttons Start-->
    </xsl:choose>
  </xsl:template>
  <xsl:template name="selectIcon">
    <!--<xsl:variable name="iconvalue" select="."/>-->
    <!--<xsl:variable name="name" select="@name"/>-->
    <!--Child Button Icons Start-->
    <xsl:choose>
      <xsl:when test="@name='btnClaimant' or @name= 'btnPayee'">
        <xsl:text>assignment_ind</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnAdjuster'">
        <xsl:text></xsl:text>
      </xsl:when>
       <xsl:when test="@name='btnSyndicate'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnUMR'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnUmrBankAccount'">
        <xsl:text></xsl:text>
      </xsl:when>
       <xsl:when test="@name='btnVehicleQuotation'">
        <xsl:text></xsl:text>
      </xsl:when>

      <xsl:when test="@name='btnQuotation'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnJurisdictionLicenseCodes'">
        <xsl:text>J</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnBankingInformations' or @name= 'btnBankingInfo'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnPatientProcedure'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnViolation'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnDependent'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnmedicalmanagement'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnentityappointment'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnInspections'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnAccidents'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='accommodation'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnadjusterdatedtext'">
        <xsl:text>date_range</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnExposureInformation'">
        <xsl:text>exposure</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnEdit'">
        <xsl:text>mode_edit</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnRestr'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnWorkloss'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnProcedure'">
        <xsl:text></xsl:text>
      </xsl:when>
	    <xsl:when test="@name='btnComplete'">
        <xsl:text>done_all</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnRoute'">
        <xsl:text>call_split</xsl:text>
      </xsl:when>
	   <xsl:when test="@name='btnAssignToMe'">
        <xsl:text>assignment_turned_in</xsl:text>
      </xsl:when>
	   <xsl:when test="@name='btnRoll'">
        <xsl:text>timeline</xsl:text>
      </xsl:when>
	 <xsl:when test="@name='btnCancel'">
        <xsl:text>cancel</xsl:text>
      </xsl:when>
	  <xsl:when test="@type='saveandexit'">
        <xsl:text>assignment_return</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnClose'">
        <xsl:text>clear</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnPrint'">
        <xsl:text>print</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPI'">
        <xsl:text>group</xsl:text>
      </xsl:when>
       <xsl:when test="@name='btnOPI'">
        <xsl:text>group</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnLitigation'">
        <xsl:text>gavel</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnSubrogation'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnProviderContracts'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPhysicianCertification' or @name= 'btnCert' or @name= 'btnStaffCertification' or @name='btnphysiciancertification'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPhysicianEducation' or @name= 'btnphysicianeducation'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPhysicianPrevhospital' or @name= 'btnphysicianprevhospital'">
        <xsl:text>local_hospital</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPrivileges' or @name= 'btnPriv' or @name= 'btnStaffPrivilege' or @name= 'btnphysicianprivilege'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnVssAssignment'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnLiabilityloss'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnSiteloss'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnOtherunitloss'">
        <xsl:text>view_comfy</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnMedwatchTest'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnUnit'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnArbitration'">
        <xsl:text></xsl:text>
      </xsl:when>
       <xsl:when test="@name='btnMediation'">
        <xsl:text>settings_input_antenna</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnCMNotes'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnDefendant'">
        <xsl:text>pan_tool</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPlanClass'">
        <xsl:text>archive</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnExpert'">
        <xsl:text>school</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnbodyinjuryillness'">
        <xsl:text>local_offer</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnDemandOffer'">
        <xsl:text>local_offer</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnMmseaDataSubResp'">
        <xsl:text>receipt_long</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPolicy'">
        <xsl:text></xsl:text>
      </xsl:when>
            <xsl:when test="@name='btnClaimPolicy'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnDatedText'">
        <xsl:text>date_range</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnClaim'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnMedWatch'">
        <xsl:text>healing</xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnConcomProd'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name='btnPropertyloss'">
        <xsl:text>home</xsl:text>
      </xsl:when>
<xsl:when test="@name='btnCov'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnMCO'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnInsurer'">
        <xsl:text>beenhere</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnLimit'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnReinsurer'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnPolUnits'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnPolDrivers'">
        <xsl:text>drive_eta</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnPolIntList'">
        <xsl:text>group_work</xsl:text>
      </xsl:when>
      <xsl:when test="@name='casemanager1'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btninsuredloss'">
        <xsl:text>security</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnCheckStocks'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnBalance'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnAccountBalance'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnAccBankReports'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnDepositNew'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnSubAccountsNew'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type='move'">
        <xsl:text>shop</xsl:text>
      </xsl:when>
      <!--Child Button Icons End-->

      <!--Toolbar Buttons Start-->
	  <xsl:when test="@type='clonePolicy'">
        <xsl:text></xsl:text>
      </xsl:when>
<xsl:when test="@type='btnAdditionalDetails'">
        <xsl:text></xsl:text>
      </xsl:when>
<xsl:when test="@type='btnFormDataPolicy'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type='attach'">
        <xsl:text>attach_file</xsl:text>
      </xsl:when>
	  <xsl:when test="@type='payeeexp'">
        <xsl:text>lightbulb_outline</xsl:text>
      </xsl:when>
	  <xsl:when test="@type='Clone'">
        <xsl:text></xsl:text>
      </xsl:when>
        <xsl:when test="@type= 'esumm'">
         <xsl:text></xsl:text>
       </xsl:when>
       <xsl:when test="@type= 'verisk'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'requestforevidence'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'evidences'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'entityExpoRollUp'">
        <xsl:text></xsl:text>
      </xsl:when>
        <xsl:when test="@type= 'leaveHistory'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'collection'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimwcWCForms'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'claimdiDIForms'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'printedpaym'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'futurepaym'">
        <xsl:text>playlist_add</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'awdtransaction'">
        <xsl:text>person_add</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'calculatepaym'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnleave'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'orgHierarchyMMSEA' or @type='entityMMSEAData'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'selfInsured'">
        <xsl:text>local_pharmacy</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'withholding'">
        <xsl:text>folder_special</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports begin -->
	  <!-- <xsl:when test="@type= 'viewEvaluationPdf'"> -->
        <!-- <xsl:text>E</xsl:text> -->
      <!-- </xsl:when> -->
	  <!-- <xsl:when test="@type= 'viewSummaryPdf'"> -->
        <!-- <xsl:text>S</xsl:text> -->
      <!-- </xsl:when> -->
	  <xsl:when test="@type= 'viewEncFormPdf'">
        <xsl:text>EF</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'viewWdsFormPdf'">
        <xsl:text>WF</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'viewEvaluationPdf'">
        <xsl:text>EP</xsl:text>
      </xsl:when>
	   <xsl:when test="@type= 'viewSummaryPdf'">
        <xsl:text>SP</xsl:text>
      </xsl:when>
	   <xsl:when test="@type= 'ClonePPD'">
        <xsl:text>PI</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports end -->
        <xsl:when test="@type= 'superfunds'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'driver'">
        <xsl:text>drive_eta</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'employee'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'physician'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'medstaff'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'patient'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'entityPaymentHistory'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'injuryillnessaction'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'finreserve'">
        <xsl:text></xsl:text>
      </xsl:when>
		<xsl:when test="@type= 'fundspaymenthistory'">
			<xsl:text>history</xsl:text>
		</xsl:when>
		<xsl:when test="@type= 'Cancel'  or @type='cancel'">
			<xsl:text>cancel</xsl:text>
		</xsl:when>
      <xsl:when test="@type= 'mailmerge'">
        <xsl:text></xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'OldPolicyViewRedirect'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'filtereddiary'or @type= 'reporterview' ">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'reject' ">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'approve' ">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'diary'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'save' or @type='delete'">
        <xsl:value-of select="@type" />
      </xsl:when>
	  <xsl:when test="@type= 'designees'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'adjudicationlist'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'btnAnnuity'">
        <xsl:text></xsl:text>
      </xsl:when>	  
	  <xsl:when test="@type= 'btnCoveragesDetails'">
        <xsl:text></xsl:text>
      </xsl:when>	  
		<xsl:when test="@type= 'continue'">
        <xsl:text>done</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'commentsummary'">
        <xsl:text>comment</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'sendmail'">
        <xsl:text>send</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'deletealldiaries'">
        <xsl:text>event_busy</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'addresssearchlookup'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimActLog'">
        <xsl:text>dvr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimwcFROI'">
        <xsl:text>FR</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'claimdiFROI'">
        <xsl:text>FR</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'oshaPrint301'">
        <xsl:text>print</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'voidreissue'">
        <xsl:text>not_interested</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'oshaRecordabilityWizard2'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'unitClaimHistory'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'fnolReserve'">
        <xsl:text>FN</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'FinancialDetailHistory'">
        <xsl:text></xsl:text>
      </xsl:when>
    <xsl:when test="@type= 'premonition'">
        <xsl:text></xsl:text>
      </xsl:when>
      
         <xsl:when test="@type= 'annotate'">
        <xsl:text></xsl:text>
      </xsl:when>
	  
	  <xsl:when test="@type= 'adjusterTrackHistory'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'adjusterChangeHistory'">
        <xsl:text></xsl:text>
      </xsl:when>  
	  <xsl:when test="@type= 'iso'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimwcEDIHistory'">
        <xsl:text>ED</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimAcord'">
        <xsl:text>AC</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'psodata'">
        <xsl:text>PS</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'osha'">
        <xsl:text>OS</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'sentinel'">
        <xsl:text>SE</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'medwatch'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'printedimage'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'enhancednotes'">
        <xsl:text>library_books</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'casemanagementaction'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'approvereserve'">
        <xsl:text>thumb_up</xsl:text>
      </xsl:when>
	   <xsl:when test="@type= 'backtotande'">
        <xsl:text>access_time</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'rejectreserve'">
        <xsl:text>thumb_down</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'addmorereserve'">
        <xsl:text>library_add</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'btnGotoRecord'">
        <xsl:text>add</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'recordsummary'">
        <xsl:text></xsl:text>
      </xsl:when>
        <xsl:when test="@type= 'nonOccPayments'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'done'">
	<xsl:text>save</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports begin -->
	  <xsl:when test="@type= 'report'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'viewPDF'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports begin -->
      <xsl:when test="@type= 'ofac'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimHistory'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'sentinelReport'">
        <xsl:text>print</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'defendantClaimHistory'">
        <xsl:text>schedule</xsl:text>
      </xsl:when>

      <xsl:when test="@type= 'comments'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'printadjustertext'">
        <xsl:text>print</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'print'">
        <xsl:text>print</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'Salvage'">
        <xsl:text>SA</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'copart'">
        <xsl:text>CP</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimantMMSEAData'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'printpre'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'printsummary'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'printeob'">
        <xsl:text></xsl:text>
      </xsl:when>

	  <xsl:when test="@type= 'printcheck'">
        <xsl:text></xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'cmxvocrehabaction'">
        <xsl:text>VR</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'new'">
        <xsl:text>add</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'back'">
        <xsl:text>arrow_back</xsl:text>
      </xsl:when>
	   <xsl:when test="@type= 'deductiblehistory'">
        <xsl:text>arrow_back</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'jurisdictLicense'">
        <xsl:text></xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'medHistory'">
        <xsl:text>change_history</xsl:text>
      </xsl:when>
      <xsl:otherwise>
        <xsl:text>info</xsl:text>
      </xsl:otherwise>
      <!--Toolbar Buttons Start-->
    </xsl:choose>
  </xsl:template>
  <xsl:template name="selectIconClass">
    <!--<xsl:variable name="iconvalue" select="."/>-->
    <!--<xsl:variable name="name" select="@name"/>-->
    <!--Child Button Icons Start-->
    <xsl:choose>
      <xsl:when test="@type= 'attach' and @route= 'attachments'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'enhancednotes' and @route= 'notes'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'save' or @type='delete'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'designees'">
        <xsl:text>material-icons mdi mdi-account-card-details</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'adjudicationlist'">
        <xsl:text>material-icons mdi mdi-scale-balance</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'btnAnnuity'">
        <xsl:text>material-icons mdi mdi-cash-plus</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'btnCoveragesDetails'">
        <xsl:text>material-icons mdi mdi-security-network</xsl:text>
      </xsl:when>
		<xsl:when test="@name= 'continue'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'move'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  	  <xsl:when test="@type='clonePolicy'">
        <xsl:text>material-icons mdi mdi-book-multiple</xsl:text>
      </xsl:when>
	  <xsl:when test="@type='btnAdditionalDetails'">
        <xsl:text>material-icons mdi mdi-key-plus</xsl:text>
      </xsl:when>
	  <xsl:when test="@type='btnFormDataPolicy'">
        <xsl:text>commonIcomoon icomoon-endorsements icon-document-star</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnCov'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-security-network</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnMCO'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-file-powerpoint</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnInsurer'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnLimit'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-camera-front-variant</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnReinsurer'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-account-convert</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnPolUnits'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-book-variant</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnPolDrivers'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
<xsl:when test="@name= 'btnPolIntList'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'btnGotoRecord'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'sendmail'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'deletealldiaries'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'oshaPrint301'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'voidreissue'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'oshaRecordabilityWizard2'">
        <xsl:text>material-icons mdi mdi-video-switch</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'addresssearchlookup'">
        <xsl:text>material-icons mdi mdi-wan</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'unitClaimHistory'">
        <xsl:text>material-icons mdi mdi-alarm-multiple</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'fnolReserve'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimActLog'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'payeeexp'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'Clone'">
        <xsl:text>material-icons mdi mdi-content-duplicate</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimwcFROI'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'claimdiFROI'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'claimwcEDIHistory'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'claimwcEDIValidation'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimAcord'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'psodata'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'sentinel'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'osha'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>	  
	  <xsl:when test="@type= 'medwatch'">
        <xsl:text>material-icons mdi mdi-watch</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'printedimage'">
        <xsl:text>material-icons mdi mdi-vector-arrange-below</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'FinancialDetailHistory'">
        <xsl:text>material-icons mdi mdi-chart-pie</xsl:text>
      </xsl:when>
    <xsl:when test="@type= 'premonition'">
        <xsl:text>material-icons mdi mdi-table-eye</xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'annotate'">
        <xsl:text>material-icons mdi mdi-square-edit-outline</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'adjusterTrackHistory'">
        <xsl:text>material-icons mdi mdi-account-switch</xsl:text>
    </xsl:when>
	  <xsl:when test="@type= 'adjusterChangeHistory'">
        <xsl:text>material-icons mdi mdi-account-switch</xsl:text>
      </xsl:when> 
	  <xsl:when test="@type= 'iso'">
        <xsl:text>material-icons mdi mdi-playlist-check</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnEdit'">
      <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	    <xsl:when test="@name='btnComplete'">
      <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnRoute'">
       <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	   <xsl:when test="@name='btnAssignToMe'">
       <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	   <xsl:when test="@name='btnRoll'">
      <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	 <xsl:when test="@name='btnCancel'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnClose'">
     <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@name='btnPrint'">
	    <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnProviderContracts'">
        <xsl:text>commonIcomoon icon-certification icon-document-certificate material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnCMNotes'">
        <xsl:text>commonIcomoon material-icons-right icon-casenotes icon-clipboard-edit</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnPhysicianCertification' or @name= 'btnCert' or @name= 'btnStaffCertification' or @name= 'btnphysiciancertification'">
        <xsl:text>commonIcomoon icon-contract icon-clipboard material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'treatmentplan'">
        <xsl:text>material-icons mdi mdi-ungroup</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnPhysicianEducation' or @name= 'btnphysicianeducation'">
        <xsl:text>material-icons mdi mdi-school material-icons-right</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnProcedure'">
        <xsl:text>material-icons mdi mdi-file-check material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnPhysicianPrevhospital' or @name= 'btnphysicianprevhospital'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
     <xsl:when test="@name= 'injuryillnessaction'">
        <xsl:text>material-icons mdi mdi-hospital-building</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnRestr'">
        <xsl:text>material-icons mdi mdi-alert</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'printpre'">
        <xsl:text>material-icons mdi mdi-book-open</xsl:text>

      </xsl:when>
	  <xsl:when test="@type= 'claimHistory'">
        <xsl:text>material-icons mdi mdi-alarm-multiple</xsl:text>
      </xsl:when>
	  	  <xsl:when test="@type= 'printsummary'">
        <xsl:text>material-icons mdi mdi-cloud-print</xsl:text>
      </xsl:when>
	  	  <xsl:when test="@type= 'printeob'">
        <xsl:text>material-icons mdi mdi-printer</xsl:text>
      </xsl:when>

	  <xsl:when test="@type= 'printcheck'">
        <xsl:text>material-icons mdi mdi-printer-settings</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnWorkloss'">
        <xsl:text>material-icons mdi mdi-trending-down</xsl:text>
      </xsl:when>

      <xsl:when test="@name= 'btnPrivileges' or @name= 'btnPriv' or @name= 'btnStaffPrivilege' or @name= 'btnphysicianprivilege'">
        <xsl:text>material-icons mdi mdi-crown material-icons-right</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'verisk'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'esumm'">
        <xsl:text>commonIcomoon icon-brankic icon-coins</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'requestforevidence'">
        <xsl:text>material-icons mdi mdi-alpha-r-circle</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'evidences'">
        <xsl:text>material-icons mdi mdi-arrow-right-bold-hexagon-outline</xsl:text>
      </xsl:when>
        <xsl:when test="@type= 'leaveHistory'">
        <xsl:text>material-icons mdi mdi-calendar-clock</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'collection'">
        <xsl:text>material-icons mdi mdi-animation</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'claimwcWCForms'">
        <xsl:text>material-icons mdi mdi-file-pdf</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'claimdiDIForms'">
        <xsl:text>material-icons mdi mdi-file-pdf</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'printedpaym'">
        <xsl:text>material-icons mdi mdi-printer</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'futurepaym'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'awdtransaction'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'calculatepaym'">
        <xsl:text>material-icons mdi mdi-calculator</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnleave'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-calendar-multiple-check</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'orgHierarchyMMSEA' or @type='entityMMSEAData'">
        <xsl:text>material-icons mdi mdi-television-guide</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'employee'">
        <xsl:text>material-icons mdi mdi-account-location</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'entityExpoRollUp'">
        <xsl:text>material-icons mdi mdi-rotate-3d</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'physician'">
        <xsl:text>material-icons mdi mdi-stethoscope</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'medstaff'">
        <xsl:text>material-icons mdi mdi-medical-bag</xsl:text>
      </xsl:when>	
	  <xsl:when test="@type= 'patient'">
        <xsl:text>material-icons mdi mdi-comment-plus-outline</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'selfInsured'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'mailmerge'">
        <xsl:text>commonIcomoon icon-mailmerge icon-file-word-o</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'finreserve'">
        <xsl:text>commonIcomoon icomoon-safe icon-safe</xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'OldPolicyViewRedirect'">
        <xsl:text>material-icons mdi mdi-book-plus</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnLiabilityloss'">
        <xsl:text>commonIcomoon material-icons-right icon-liability icon-library</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnSiteloss'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-sitemap</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnVssAssignment'">
        <xsl:text>commonIcomoon material-icons-right icomoon-vss icon-paste</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'casemanager1'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-briefcase-check</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'casemanagementaction'">
        <xsl:text>material-icons mdi mdi-briefcase</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'withholding'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports begin -->
	  <!-- <xsl:when test="@type= 'viewEvaluationPdf'"> -->
        <!-- <xsl:text>iconText</xsl:text> -->
      <!-- </xsl:when> -->
	  <!-- <xsl:when test="@type= 'viewSummaryPdf'"> -->
        <!-- <xsl:text>iconText</xsl:text> -->
      <!-- </xsl:when> -->
	  <xsl:when test="@type= 'viewEncFormPdf'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'viewWdsFormPdf'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'viewEvaluationPdf'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'viewSummaryPdf'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'ClonePPD'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports end -->
      	  <xsl:when test="@type= 'superfunds'">
        <xsl:text>material-icons mdi mdi-account-star</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'driver'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'employee'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'entityPaymentHistory'">
        <xsl:text>material-icons mdi mdi-clock</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'accommodation'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-home-modern</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnConcomProd'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-package-variant</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnMedwatchTest'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-speedometer</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'recordsummary'">
        <xsl:text>commonIcomoon icon-brankic icon-profile</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'jurisdictLicense'">
        <xsl:text>commonIcomoon icon-document-certificate icon-juriccode</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports begin -->
	  <xsl:when test="@type= 'viewPDF'">
        <xsl:text>material-icons mdi mdi-file-pdf</xsl:text>
      </xsl:when>
	  <xsl:when test="@type= 'report'">
        <xsl:text>material-icons mdi mdi-file-chart</xsl:text>
      </xsl:when>
	  <!-- rgulati9 medicalmanagement reports end -->
      <xsl:when test="@type= 'ofac'">
        <xsl:text>material-icons mdi mdi-cash</xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'defendantClaimHistory'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'deductiblehistory'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'print'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'sentinelReport'">
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'done'">
	<xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'filtereddiary'or @type= 'reporterview'">
        <xsl:text>material-icons mdi mdi-file-find</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'reject'">
        <xsl:text>material-icons mdi mdi-thumb-down</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'approve'">
        <xsl:text>material-icons mdi mdi-thumb-up</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'comments'">
        <xsl:text>material-icons mdi mdi-comment-processing-outline</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'diary'">
        <xsl:text>material-icons mdi mdi-book-open-page-variant</xsl:text>
      </xsl:when>
       <xsl:when test="@type= 'nonOccPayments'">
        <xsl:text>material-icons mdi mdi-table-column-plus-after</xsl:text>
      </xsl:when>
       <xsl:when test="@name= 'btnPropertyloss'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnLitigation'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnDatedText'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnExpert'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnDemandOffer'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnMmseaDataSubResp'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnadjusterdatedtext'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
       <xsl:when test="@name='btnbodyinjuryillness'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnExposureInformation'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnPI'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
          <xsl:when test="@name= 'btnOPI'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnClaimant' or @name = 'btnPayee'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnJurisdictionLicenseCodes'">
        <xsl:text>iconText material-icons-right iconTextJl</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnBankingInformations' or @name= 'btnBankingInfo'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-bulletin-board</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnPatientProcedure'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-file-check</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnViolation'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-voice</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnDependent'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-library</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnmedicalmanagement'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-hospital</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnentityappointment'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-ticket</xsl:text>
      </xsl:when>      
      <xsl:when test="@name= 'btnInspections'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-format-list-bulleted-type</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnAccidents'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-alert</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnClaim'">
        <xsl:text>commonIcomoon material-icons-right icon-claimSize icomoon-claim icon-user-plus</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnMedWatch'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnDefendant'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnPlanClass'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnOtherunitloss'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnAdjuster'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-account-switch</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnSyndicate'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-account-switch</xsl:text>
      </xsl:when>
       <xsl:when test="@name= 'btnUMR'">
         <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-wallet</xsl:text>
      </xsl:when>
	   <xsl:when test="@name= 'btnUmrBankAccount'">
         <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-bulletin-board</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnQuotation'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-package-variant</xsl:text>
      </xsl:when>
       <xsl:when test="@name= 'btnVehicleQuotation'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-package-variant</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnSubrogation'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-swap-horizontal</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnUnit'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-vector-intersection</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnArbitration'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-scale-balance</xsl:text>
      </xsl:when>
       <xsl:when test="@name= 'btnMediation'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
      <xsl:when test="@name= 'btnPolicy'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-certificate</xsl:text>
      </xsl:when>
        <xsl:when test="@name= 'btnClaimPolicy'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-certificate</xsl:text>
      </xsl:when>
      <xsl:when test="@type= 'Salvage'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	   <xsl:when test="@type= 'copart'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	   <xsl:when test="@type= 'claimantMMSEAData'">
        <xsl:text>material-icons mdi mdi-television-guide</xsl:text>	
      </xsl:when>
      <xsl:when test="@type= 'cmxvocrehabaction'">
        <xsl:text>iconText</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btninsuredloss'">
        <xsl:text>material-icons material-icons-right</xsl:text>
      </xsl:when>
     <xsl:when test="@name= 'btnCheckStocks'">
        <xsl:text>material-icons mdi mdi-checkerboard</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnBalance'">
        <xsl:text>material-icons mdi mdi-wallet</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnAccountBalance'">
        <xsl:text>material-icons mdi mdi-wallet-membership </xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnAccBankReports'">
        <xsl:text>material-icons mdi mdi-file-chart </xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnDepositNew'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-briefcase-upload</xsl:text>
      </xsl:when>
	  <xsl:when test="@name= 'btnSubAccountsNew'">
        <xsl:text>material-icons material-icons-right mdiHeight mdi mdi-bank</xsl:text>
      </xsl:when>


      <xsl:otherwise>
        <xsl:text>material-icons material-icons-clr</xsl:text>
      </xsl:otherwise>
      <!--Toolbar Buttons Start-->
    </xsl:choose>
  </xsl:template>

  <xsl:template name="internalProperties">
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
        <xsl:call-template name="internalAttributes"/>
        }  <xsl:if test="position() &lt; last()">,</xsl:if>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!--Attributes for internal controls-->
  <xsl:template name="internalAttributes">
    <xsl:variable name="ref" select="@ref"/>
    <xsl:for-each select="@*">
      <!-- <xsl:if test="name()!='ref'"> -->
      <xsl:choose>
        <xsl:when test="name()='name'">
          <xsl:choose>
            <xsl:when test="$ref !=''">
              "<xsl:value-of select="name()"/>": "<xsl:value-of select="UX:ToCamelCase($ref)" />"
            </xsl:when>
            <xsl:otherwise>
              "<xsl:value-of select="name()"/>" : "<xsl:value-of select="."/>"
            </xsl:otherwise>
          </xsl:choose>
        </xsl:when>
        <xsl:otherwise>
          "<xsl:value-of select="name()"/>" : "<xsl:value-of select="."/>"
        </xsl:otherwise>
      </xsl:choose>
      <xsl:if test="position() &lt; last()">,</xsl:if>
      <!-- </xsl:if> -->
    </xsl:for-each>
  </xsl:template>
</xsl:stylesheet>