'through out the script, objPolicyXCvgType is the datamodel object that is passed from policy download process and is considered as parent coverage object
'if the coverage is supposed to be split into further coverages then the child coverage objects are represented as objSplitCoverage
'if parent coverage (objPolicyXCvgType) is split into child cobverage then objPolicyXCvgType.SaveDefaultCoverage property will be set to false so that parent coverage is not saved

Sub CoverageAfterSave(objPolicyXCvgType As PolicyXCvgType)

End Sub



