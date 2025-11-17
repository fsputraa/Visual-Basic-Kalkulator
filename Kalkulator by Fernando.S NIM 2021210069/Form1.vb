Public Class Form1
    Dim THAKS As Integer
    Dim TEKS As String
    Friend hasil As String = 0
    Dim operasi As String = ""
    Dim operasihitung As Boolean = False
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        operasihitung = False
        operasi = ""
        hasil = 0
        txtlayar.Text = "0"
        TEKS = TERIMAKASIH.Text
    End Sub
    Private Sub btn1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn1.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "1"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "1"
        End If
    End Sub
    Private Sub btn2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn2.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "2"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "2"
        End If
    End Sub
    Private Sub btn3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn3.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "3"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "3"
        End If
    End Sub
    Private Sub btn4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn4.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "4"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "4"
        End If
    End Sub
    Private Sub btn5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn5.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "5"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "5"
        End If
    End Sub
    Private Sub btn6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn6.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "6"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "6"
        End If
    End Sub
    Private Sub btn7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn7.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "7"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "7"
        End If
    End Sub
    Private Sub btn8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn8.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "8"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "8"
        End If
    End Sub
    Private Sub btn9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn9.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "9"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "9"
        End If
    End Sub
    Private Sub btn0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn0.Click
        If operasihitung = True Or txtlayar.Text = "0" Then
            txtlayar.Text = "0"
            operasihitung = False
        Else
            txtlayar.Text = txtlayar.Text + "0"
        End If
    End Sub
    Private Sub btntambah_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btntambah.Click
        operasi = "tambah"
        hasil = Val(txtlayar.Text)
        operasihitung = True
    End Sub
    Private Sub btnkurang_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnkurang.Click
        operasi = "kurang"
        hasil = Val(txtlayar.Text)
        operasihitung = True
    End Sub
    Private Sub btnkali_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnkali.Click
        operasi = "kali"
        hasil = Val(txtlayar.Text)
        operasihitung = True
    End Sub
    Private Sub btnbagi_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnbagi.Click
        operasi = "bagi"
        hasil = Val(txtlayar.Text)
        operasihitung = True
    End Sub
    Private Sub btnsamadengan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsamadengan.Click
        Select Case operasi
            Case "tambah"
                hasil = hasil + Val(txtlayar.Text)
            Case "kurang"
                hasil = hasil - Val(txtlayar.Text)
            Case "kali"
                hasil = hasil * Val(txtlayar.Text)
            Case "bagi"
                hasil = hasil / Val(txtlayar.Text)
        End Select
        txtlayar.Text = hasil
        operasihitung = True
    End Sub
    Private Sub btnclear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclear.Click
        txtlayar.Text = "0"
        operasi = ""
    End Sub
    Private Sub btnKELUAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKELUAR.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Mau Keluar ?", MsgBoxStyle.Question + vbYesNo, "TERIMA KASIH YA >_<")
        If PESAN = vbYes Then
            End
        End If
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TERIMAKASIH.Text = THAKS
        TEKS = Microsoft.VisualBasic.Right(TEKS, Len(TEKS) - 1) & Microsoft.VisualBasic.Left(TEKS, 1)
        TERIMAKASIH.Text = TEKS
    End Sub
End Class
