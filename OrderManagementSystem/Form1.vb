Imports System.Linq.Expressions

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim name As String = txtName.Text
            If name = "" Then
                Throw New Exception("Name must be entered")
            End If
            Dim menu As String = cmbMenu.Text
            Dim quantity As Integer = Convert.ToInt32(txtQuantity.Text)
            Dim discount As Double
            If quantity < 0 Then
                Throw New Exception("Quantity cannot be negative")
            End If
            Dim Subtotal As Double
            Select Case menu
                Case "Expresso"
                    Subtotal = 120 * quantity
                Case "Latte"
                    Subtotal = 150 * quantity
                Case "Capuccino"
                    Subtotal = 160 * quantity
                Case "Americano"
                    Subtotal = 130 * quantity
                Case "Mocha"
                    Subtotal = 170 * quantity
            End Select
            If menu = "" Then
                Throw New Exception("Beverage must be selected")
            End If
            If chkDiscount.Checked Then
                discount = Subtotal * 0.1
            Else
                discount = 0
            End If
            Dim final As Double = Subtotal - discount

            lblSubtotal.Text = "Amount: " & Subtotal
            lblDiscount.Text = "Disocunt: " & discount
            lblFinal.Text = "Final Amount: " & final

            MessageBox.Show("Order for " & name & " submitted. Total: " & final)
        Catch ex As FormatException
            MessageBox.Show("Invalid Input")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class
