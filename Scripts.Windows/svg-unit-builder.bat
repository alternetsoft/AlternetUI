pushd "..\Source\Tools\Alternet.UI.RunCmd\"
dotnet run -- -r=genSvgUnit SvgPath="..\..\..\..\AlternetUI\Media\Svg" UnitPath=KnownSvgContent.cs
popd