ECHO OFF
ECHO Утилита подготовки релизной сборки проекта

IF [%1] == []  GOTO EMPTYPARAMS1
ECHO %1

set options=/r /i /y /d /f

set dest=\\CRONUS\KDN\

xcopy %1\bin\Release\*.dll %dest% %options%
xcopy %1\bin\Release\*.exe %dest% %options%
xcopy %1\bin\Release\*.xml %dest% %options%


EXIT %ERRORLEVEL%

:EMPTYPARAMS1
ECHO Не указан параметр 1 - путь к папке решения
EXIT /B 1
