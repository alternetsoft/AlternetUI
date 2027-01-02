SETLOCAL EnableDelayedExpansion
cls

setlocal

set SCRIPT_HOME=%~dp0.


pushd "..\Source\Tools\Alternet.UI.RunCmd\"
dotnet run -- -r=genSvgUnit SvgPath="..\..\..\..\AlternetUI\Media\Svg" UnitPath="%SCRIPT_HOME%\KnownSvgContent.cs"
popd