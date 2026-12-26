. ./_chk/ui.ps1
$p=Start-App (gi Calculiator/bin/Release/*/Calculiator.exe).FullName; $w=Win $p; Shot start
function B($t){ foreach($k in $t){ $c=New-Object System.Windows.Automation.AndCondition((New-Object System.Windows.Automation.PropertyCondition($AE::NameProperty,$k)),(New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty,[System.Windows.Automation.ControlType]::Button))); Press ($w.FindFirst($TS::Descendants,$c)) } }
function D(){ (Find $w 'DisplayText' 'id').Current.Name }
B @('C','1',',','5','+','2','='); Check ((D) -eq '3,5') "1,5+2= -> $(D)"
B @('C','7','×','8','='); Check ((D) -eq '56') "7x8 -> $(D)"; B @('MS','C','9','√','+','MR','='); Check ((D) -eq '59') "sqrt9+MR -> $(D)"
B @('C','8','÷','0','='); Check ((D) -like 'Cannot*') "8/0 -> $(D)"; Shot div0
B @('C'); [M]::SetForegroundWindow($p.MainWindowHandle)|Out-Null; Keys '12*3{ENTER}'; Check ((D) -eq '36') "keyboard 12*3 -> $(D)"; Keys '{BACKSPACE}{ESC}45{BACKSPACE}'; Check ((D) -eq '4') "backspace -> $(D)"; Shot end
$c=New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty,[System.Windows.Automation.ControlType]::Button); "buttons: "+$w.FindAll($TS::Descendants,$c).Count
Check (!$p.HasExited) 'still running'; Done
