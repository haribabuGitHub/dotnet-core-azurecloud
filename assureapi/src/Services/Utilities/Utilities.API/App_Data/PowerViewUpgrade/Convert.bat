xsltc.exe  /settings:document+,script+ controls.xsl
ildasm controls.dll /out:controls.il
ilasm controls.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:controls.dll

xsltc.exe  /settings:document+,script+ controlsreadonly.xsl
ildasm controlsreadonly.dll /out:controlsreadonly.il
ilasm controlsreadonly.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:controlsreadonly.dll

xsltc.exe  /settings:document+,script+ form2.xslt
ildasm form2.dll /out:form2.il
ilasm form2.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:form2.dll

xsltc.exe  /settings:document+,script+ form2Tab.xslt
ildasm form2Tab.dll /out:form2Tab.il
ilasm form2Tab.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:form2Tab.dll

xsltc.exe  /settings:document+,script+ form2Tabreadonly.xslt
ildasm form2Tabreadonly.dll /out:form2Tabreadonly.il
ilasm form2Tabreadonly.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:form2Tabreadonly.dll

xsltc.exe  /settings:document+,script+ form2readonly.xslt
ildasm form2readonly.dll /out:form2readonly.il
ilasm form2readonly.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:form2readonly.dll

xsltc.exe  /settings:document+,script+ xmlTransform.xslt
ildasm xmlTransform.dll /out:xmlTransform.il
ilasm xmlTransform.il /dll /key:"..\..\..\..\Riskmaster.snk" /out:xmlTransform.dll

