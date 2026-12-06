@echo off
setlocal enabledelayedexpansion

for /d %%D in ("..\..\*") do (
    set "dir=%%~fD"
    for %%N in ("%%D") do set "modname=%%~nxN"

    if /i not "!modname!"=="config" if /i not "!modname!"=="base" (
        if not exist "!modname!.dsc" (
            copy /y "YYLoadNewMod.ds_" "!modname!.dsc" >nul
            copy /y "YYLoadNewMod.mi_" "!modname!.mis" >nul
        )
    )
)

endlocal
