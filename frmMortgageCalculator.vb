Imports System.Speech.Synthesis
Imports System.Net
Imports System.Net.Mail

Public Class frmMortgageCalculator

    Dim mortgages As New List(Of String)

    Private Sub ComputeMonthlyPayment(myLoanAmount As Decimal, myYearlyInterestRate As Decimal,
                                      myLoanTerm As Integer)
        Dim monthlyInterestRate As Decimal = myYearlyInterestRate / 12 / 100
        Dim numberOfPayments As Integer = myLoanTerm * 12
        Dim monthlyPayment As Decimal
        Dim multiplier As Decimal = 1
        Dim numerator As Decimal
        Dim denominator As Decimal

        If monthlyInterestRate = 0 Then
            monthlyPayment = myLoanAmount / numberOfPayments
        Else
            For i As Integer = 1 To numberOfPayments
                multiplier = multiplier * (1 + monthlyInterestRate)
            Next

            numerator = monthlyInterestRate * multiplier
            denominator = multiplier - 1

            monthlyPayment = myLoanAmount * numerator / denominator
        End If

        If monthlyPayment >= 5000 Then
            Try
                Throw New System.Exception("The monthly payment exceeds the recommended limit.")
            Catch ex As System.Exception
                MessageBox.Show("According to general guidelines, your monthly mortgage payment " &
                                "should not exceed 28% of your monthly gross income." & vbNewLine &
         vbNewLine & ex.StackTrace, "System.Exception", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If

        txtMonthlyPayment.Text = monthlyPayment.ToString("C2")

        mortgages.Add("Loan amount: " & myLoanAmount.ToString("C2") & vbNewLine &
                      "Loan term: " & myLoanTerm.ToString() & "-year fixed" & vbNewLine &
                      "Yearly interest rate (%): " & myYearlyInterestRate.ToString() & vbNewLine &
                      "Monthly payment: " & monthlyPayment.ToString("C2"))

        Dim synthesizer As New SpeechSynthesizer()
        Dim speechText As String = "Loan amount: " & myLoanAmount.ToString("C2") & ", " &
                                   "Loan term: " & myLoanTerm.ToString() & "-year fixed, " &
                                   "Yearly interest rate: " & myYearlyInterestRate.ToString() & " percent, " &
                                   "Monthly payment: " & monthlyPayment.ToString("C2") & "."

        synthesizer.SpeakAsync(speechText)

    End Sub
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Try
            Dim loanAmount As Decimal = CDec(txtLoanAmount.Text)
            Dim loanTerm As Integer = 0
            Dim yearlyInterestRate As Decimal = CDec(txtYearlyInterestRate.Text)

            If cboLoanTerm.SelectedItem Is Nothing Then
                Throw New FormatException("Please select a loan term.")
            End If

            Select Case cboLoanTerm.SelectedItem.ToString()
                Case "30-yr fixed"
                    loanTerm = 30
                Case "20-yr fixed"
                    loanTerm = 20
                Case "15-yr fixed"
                    loanTerm = 15
            End Select

            Me.ComputeMonthlyPayment(loanAmount, yearlyInterestRate, loanTerm)

            If mortgages.Count > prgMortgageProgress.Maximum Then
                prgMortgageProgress.Maximum *= 2
            End If

            prgMortgageProgress.Value = mortgages.Count

            Try
            Catch ex As OutOfMemoryException
                MessageBox.Show("The application is using too much memory.", "Memory Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try


        Catch ex As InvalidCastException
            MessageBox.Show("Please ensure all fields contain valid numbers.",
                ex.GetType.ToString, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As FormatException
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show(ex.Message & vbNewLine & vbNewLine & ex.StackTrace,
                            ex.GetType.ToString, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            txtLoanAmount.Select()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        If mortgages.Count > 0 Then
            Dim message As String = ""
            For Each mortgage As String In mortgages
                message = message & mortgage & vbNewLine & vbNewLine
            Next
            MessageBox.Show(message, "Summary of Calculations")
        End If

        Me.Close()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtLoanAmount.Text = ""
        txtYearlyInterestRate.Text = ""
        txtMonthlyPayment.Text = ""

        cboLoanTerm.SelectedIndex = -1
        cboLoanTerm.Text = "Please select a loan term"
        mortgages = New List(Of String)
        txtEmail.Text = ""

        txtLoanAmount.Select()
    End Sub

    Private Sub ClearAllBoxes(sender As Object, e As EventArgs) Handles Me.DoubleClick, txtMonthlyPayment.MouseHover

        txtLoanAmount.Text = ""
        txtYearlyInterestRate.Text = ""
        txtMonthlyPayment.Text = ""

        cboLoanTerm.SelectedIndex = -1
        cboLoanTerm.Text = "Please select a loan term"

        txtLoanAmount.Select()
    End Sub

    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        Dim MyMailMessage As New MailMessage
        Try
            Dim SendingAddress As New MailAddress("email")
            MyMailMessage.From = SendingAddress
            MyMailMessage.To.Add(txtEmail.Text)
            MyMailMessage.Subject = "Your Mortgage Estimate"
            MyMailMessage.Body = "" & vbNewLine & vbNewLine & String.Join(vbNewLine & vbNewLine, mortgages)
            ' String.Join merges a list of strings into one, using the specified separator between each item.

            Dim MySMTP As New SmtpClient("smtp.gmail.com")
            MySMTP.Port = 587
            MySMTP.EnableSsl = True

            Dim MyCredential As NetworkCredential = New NetworkCredential("email", "password")
            MySMTP.Credentials = MyCredential
            MySMTP.Send(MyMailMessage)

            MessageBox.Show("Email has been sent.", "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Failed to send the email.", "Email Error")

        End Try
    End Sub
End Class
