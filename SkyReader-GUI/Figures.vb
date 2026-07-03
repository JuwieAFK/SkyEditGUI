Imports SkyReader_GUI.FigureIO
Public Class Figures
    'This handles all the Figure data
    Public Shared Var As String
    Public Shared Fig As String
    Public Shared MyAddress As Short
    Public Shared CharacterID(1) As Byte
    Public Shared CharacterVariant(1) As Byte
    Public Shared Region0 As Byte
    Public Shared Region1 As Byte

    Shared Sub Region0orRegion1()
        Dim Region0Counter As Byte = WholeFile(&H89)
        Dim Region1Counter As Byte = WholeFile(&H249)

        If Region0Counter = Region1Counter Then
            Region0 = 0
            Region1 = 0
        End If

        Dim diff As Integer = (CInt(Region0Counter) - CInt(Region1Counter) + 256) Mod 256

        If diff > 0 AndAlso diff < 128 Then
            Region0 = 1
            Region1 = 0
        End If

        If diff > 128 Then
            Region0 = 0
            Region1 = 1
        End If
    End Sub

    Public Shared Function UseRegion0() As Boolean
        Return Region0 >= Region1
    End Function

    Shared Sub DisableWrite()
        frmMain.SaldeStatus.Text = "Error.  Character ID and Variant ID Unavailable."
        frmMain.Save_Enc_ToolStripMenuItem.Enabled = False
        frmMain.Save_Dec_ToolStripMenuItem.Enabled = False
        frmMain.WriteSkylanderToolStripMenuItem.Enabled = False
        frmMain.WriteSecondFigureToolStripMenuItem.Enabled = False
    End Sub

    Shared Sub EnableWrite()
        frmMain.SaldeStatus.Text = "Ready"
        frmMain.Save_Enc_ToolStripMenuItem.Enabled = True
        frmMain.Save_Dec_ToolStripMenuItem.Enabled = True
        If Portal.blnPortal = True Then
            frmMain.WriteSkylanderToolStripMenuItem.Enabled = True
            frmMain.WriteSecondFigureToolStripMenuItem.Enabled = True
        End If
    End Sub

#Region " Write Methods "
    Shared Sub EditCharacterIDVariant()

        'Character ID
        WholeFile(&H10) = CharacterID(0)
        WholeFile(&H11) = CharacterID(1)

        'Variant ID
        WholeFile(&H1C) = CharacterVariant(0)
        WholeFile(&H1D) = CharacterVariant(1)
    End Sub

    Shared Sub SelectFigure()
        Dim selectedFigure = FindByGroupAndIndex(frmMain.cmbGame.SelectedIndex, frmMain.lstCharacters.SelectedIndex)

        If selectedFigure Is Nothing Then
            DisableWrite()
            Exit Sub
        End If

        CharacterVariant(0) = Convert.ToByte(selectedFigure.VariantID.Substring(0, 2), 16)
        CharacterVariant(1) = Convert.ToByte(selectedFigure.VariantID.Substring(2, 2), 16)

        CharacterID(0) = Convert.ToByte(selectedFigure.CharacterID.Substring(0, 2), 16)
        CharacterID(1) = Convert.ToByte(selectedFigure.CharacterID.Substring(2, 2), 16)

        EnableWrite()
    End Sub

    Shared Sub SetFigureAndVariant()
        Fig = WholeFile(&H10).ToString("X2") + WholeFile(&H11).ToString("X2")
        Var = WholeFile(&H1C).ToString("X2") + WholeFile(&H1D).ToString("X2")
        Dim LoadedData = FindByVarFig(Var, Fig)
        frmMain.cmbGame.SelectedIndex = LoadedData.GroupIndex
        frmMain.lstCharacters.SelectedIndex = LoadedData.ListIndex
    End Sub
#End Region

#Region " List Fill Methods "
    Shared Sub FillGroupList()
        frmMain.cmbGame.Items.Add("Spyro's Adventure")
        frmMain.cmbGame.Items.Add("Giants")
        frmMain.cmbGame.Items.Add("Swap Force")
        frmMain.cmbGame.Items.Add("Trap Team")
        frmMain.cmbGame.Items.Add("SuperChargers")
        frmMain.cmbGame.Items.Add("Imaginators")
        frmMain.cmbGame.Items.Add("Traps")
        frmMain.cmbGame.Items.Add("Vehicles")
        frmMain.cmbGame.Items.Add("Imaginators Crystals")
        frmMain.cmbGame.Items.Add("Items")
        frmMain.cmbGame.Items.Add("Adventure Packs")
    End Sub

    Shared Sub SpyroAdventure()
        ListByGroup(0).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub Giants()
        ListByGroup(1).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub SwapForce()
        ListByGroup(2).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub TrapTeam()
        ListByGroup(3).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub SuperChargers()
        ListByGroup(4).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub Imaginators()
        ListByGroup(5).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub Traps()
        ListByGroup(6).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub Vehicles()
        ListByGroup(7).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub Crystals()
        ListByGroup(8).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub Items()
        ListByGroup(9).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
    Shared Sub AdventurePacks()
        ListByGroup(10).ForEach(Sub(f) frmMain.lstCharacters.Items.Add(f.FigureName))
    End Sub
#End Region
End Class
