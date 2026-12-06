@echo off

dotnet clean
dotnet build AppLib/AppLib.csproj -p:UseProjectReferences=false