@echo off

dotnet clean
dotnet build SQLiteLib/SQLiteLib.csproj -p:UseProjectReferences=false