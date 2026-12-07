Imports Terminal.Gui.App
Imports Terminal.Gui.Drawing
Imports Terminal.Gui.Input
Imports Terminal.Gui.ViewBase
Imports Terminal.Gui.Views

' A small Terminal.Gui application: a menu bar, a window with a few controls and a status bar.
Module Program

  Sub Main()

    ' Application.Create gives the application object; Init starts the terminal driver.
    Using app As IApplication = Application.Create().Init()

      Using window As New Window With {
        .Title = "Terminal.Gui from Visual Basic",
        .X = 0, .Y = 1,
        .Width = [Dim].Fill(), .Height = [Dim].Fill(1)}

        Dim nameLabel As New Label With {.Text = "Your name:", .X = 2, .Y = 1}
        Dim nameField As New TextField With {.X = Pos.Right(nameLabel) + 1, .Y = 1, .Width = 30}
        Dim shout As New CheckBox With {.Text = "Shout it", .X = 2, .Y = 3}
        Dim colors As New OptionSelector With {.X = 2, .Y = 5, .Labels = {"Red", "Green", "Blue"}, .Value = 0}
        Dim greet As New Button With {.Text = "Greet", .X = 2, .Y = 9, .IsDefault = True}

        ' A button raises Accepted when it is pressed with the mouse, Enter or Space.
        AddHandler greet.Accepted,
          Sub(sender, e)
            Dim text = $"Hello, {If(nameField.Text.Length = 0, "stranger", nameField.Text)}! Your color is {colors.Labels(colors.Value.GetValueOrDefault())}."
            MessageBox.Query(app, "Greeting", If(shout.Value = CheckState.Checked, text.ToUpperInvariant(), text), "Ok")
          End Sub

        window.Add(nameLabel, nameField, shout, colors, greet)

        ' The menu bar docks to the top, the status bar to the bottom.
        Dim menu As New MenuBar(New MenuItem() {})
        menu.Menus = {
          New MenuBarItem("_File", New View() {
            New MenuItem("_Quit", Key.Q.WithCtrl, Sub() app.RequestStop())}),
          New MenuBarItem("_Help", New View() {
            New MenuItem("_About", Key.F1, Sub() MessageBox.Query(app, "About", "A Terminal.Gui sample in Visual Basic.", "Ok"))})}

        Dim status As New StatusBar(New Shortcut() {
          New Shortcut(Key.F1, "Help", Sub() MessageBox.Query(app, "About", "A Terminal.Gui sample in Visual Basic.", "Ok")),
          New Shortcut(Key.Q.WithCtrl, "Quit", Sub() app.RequestStop())})

        Using top As New Window With {.Title = "", .BorderStyle = LineStyle.None}
          top.Add(menu, window, status)
          app.Run(top)
        End Using

      End Using

    End Using

  End Sub

End Module
