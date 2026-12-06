@echo off

dotnet clean
dotnet build HttpLib/HttpLib.csproj -p:UseProjectReferences=false