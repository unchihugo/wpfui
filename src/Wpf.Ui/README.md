# unchihugo.WPF-UI

## List of changes compared to upstream
* Fixed a bug where the button's foreground colors are wrong in dark mode
* Updated AutoSuggestBox:
  * Include drop shadows around the suggestions list and match the rounded corners to WinUI
  * Clicking away from the AutoSuggestBox will now unfocus the text box
  * Refocusing the text box will bring up the suggestions list instead of having to add/remove a letter for it to show up
* Removed samples from solution to decrease repository download size *(these are helpful, please retrieve them from upstream if you require them)*
* Removed all supported .NET versions except for .NET 10 for improved building speed *(add them back in the .csproj files if you would like to use for an older version)*

```powershell
nuget install 'unchihugo.WPF-UI`
```

Used in [FluentFlyout](https://github.com/unchihugo/FluentFlyout).  
Original repository: https://github.com/lepoco/wpfui
