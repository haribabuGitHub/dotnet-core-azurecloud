
Public Sub PolicyUpload_Start()

End Sub

Public Sub PolicyUpload_End()

End Sub

Public Sub Claimant_Start(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub Claimant_End(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub Coverage_Start(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub Coverage_End(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub DraftFile_Start(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub DraftFile_End(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub Indemnity_Start(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub Indemnity_End(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub CheckFile_Start(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub CheckFile_End(xmlLD As CCP.XmlComponents.XMLLossDetail)

End Sub

Public Sub ParseDocument_Start()

End Sub

Public Sub ParseDocument_End()

End Sub

Public Sub WCompParseUnitStat_Start(xmlUnitStats As CCP.XmlComponents.XMLUnitStats)

End Sub

Public Function WCompParseUnitStat_End(xmlUnitStats As CCP.XmlComponents.XMLUnitStats)

End Function

Public Sub ParseClaim_Start()

End Sub

Public Sub ParseClaim_End()

End Sub

Public Sub Transaction_Start(xmlLD As CCP.XmlComponents.XMLLossDetail, sValue As String)
    'sValue = Loss Detail, 'sValue = Reserve, 'sValue = Payment
    Select Case sValue
        Case "LossDetail"
            'Code here
        Case "Reserve"
            'Code here
        Case "Payment"
            'Code here
        Case Else
            'Incorrect input
    End Select
End Sub

Public Sub Transaction_End(xmlLD As CCP.XmlComponents.XMLLossDetail, sValue As String)
    'sValue = Loss Detail, 'sValue = Reserve, 'sValue = Payment
    Select sValue
        Case "LossDetail"
            'Code here
        Case "Reserve"
            'Code here
        Case "Payment"
            'Code here
        Case Else
            'Incorrect input
    End Select
End Sub

'Parse Vendor Entities
Public Sub Load_Entity()

End Sub


Public Sub Vendor_Start()

End Sub

Public Sub Vendor_End()

End Sub

Public Sub Load_Start()

End Sub

Public Sub Load_End()

End Sub