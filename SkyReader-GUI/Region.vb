Public Class frmRegion
    Private Sub frmRegion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
    Sub Clear()
        picA.BackColor = Color.Gray
        picB.BackColor = Color.Gray
    End Sub
    Sub Region0_1()
        Application.DoEvents()
        If Figures.UseRegion0() Then
            picA.BackColor = Color.Green
            picB.BackColor = Color.Gray
        Else
            picA.BackColor = Color.Gray
            picB.BackColor = Color.Green
        End If
    End Sub
    Private Sub frmRegion_Closing(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        picA.BackColor = Color.Gray
        picB.BackColor = Color.Gray
        'Hide Form
        Hide()
        'Don't actually close this Form.
        e.Cancel = True
    End Sub
End Class