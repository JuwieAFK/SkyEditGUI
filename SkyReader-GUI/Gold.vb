Imports SkyReader_GUI.FigureIO
Public Class Gold
    'Remember all values are offset 1C0
    Shared Sub GetGold()
        Dim GoldRegion0(1) As Byte
        Dim GoldValueRegion0 As UShort
        Dim GoldRegion1(1) As Byte
        Dim GoldValueRegion1 As UShort

        GoldRegion0(0) = WholeFile(&H83)
        GoldRegion0(1) = WholeFile(&H84)

        GoldRegion1(0) = WholeFile(&H243)
        GoldRegion1(1) = WholeFile(&H244)

        GoldValueRegion0 = BitConverter.ToUInt16(GoldRegion0, 0)
        GoldValueRegion1 = BitConverter.ToUInt16(GoldRegion1, 0)

        If GoldValueRegion0 > 65000 Then
            GoldValueRegion0 = 65000
        End If
        If GoldValueRegion1 > 65000 Then
            GoldValueRegion1 = 65000
        End If

        If Figures.UseRegion0() Then
            frmMain.numGold.Value = GoldValueRegion0
        Else
            frmMain.numGold.Value = GoldValueRegion1
        End If


    End Sub
    Shared Sub WriteGold()
        Dim intGold As UShort = frmMain.numGold.Value
        Dim Gold As Byte() = BitConverter.GetBytes(intGold)
        'MessageBox.Show("G0: " & Gold(0))
        'MessageBox.Show("G1: " & Gold(1))
        'If Region0 > Region1 Then
        'Region 0 Gold
        WholeFile(&H83) = Gold(0)
        WholeFile(&H84) = Gold(1)
        'ElseIf Region1 > Region0 Then
        'Region 1 Gold
        WholeFile(&H243) = Gold(0)
        WholeFile(&H244) = Gold(1)
        'ElseIf Region0 = Region1 Then
        'Region 0 Gold
        'WholeFile(&H83) = Gold(0)
        'WholeFile(&H84) = Gold(1)
        'End If
    End Sub
End Class
